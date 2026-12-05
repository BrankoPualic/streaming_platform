using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlTypes;

namespace streaming_platform.api;

public interface IMediaRepository
{
	Task<Guid> PrepareMediaUploadAsync(string name, CancellationToken ct = default);

	Task UploadAsync(Guid id, Stream stream, CancellationToken ct = default);

	Task DownloadAsync(Guid id, Stream destination, CancellationToken ct = default);
}

public class MediaRepository(DatabaseConnection database) : IMediaRepository
{
	public async Task<Guid> PrepareMediaUploadAsync(string name, CancellationToken ct = default)
	{
		await using var connection = database.CreateConnection();

		await using var command = new SqlCommand(
			"dbo.sp_PrepareMediaUpload",
			connection)
		{
			CommandType = System.Data.CommandType.StoredProcedure
		};

		command.Parameters.Add("@Name", System.Data.SqlDbType.NVarChar, 255).Value = name;
		var idParameter = command.Parameters.Add("@Id", System.Data.SqlDbType.UniqueIdentifier);
		idParameter.Direction = System.Data.ParameterDirection.Output;

		await connection.OpenAsync(ct);

		await command.ExecuteNonQueryAsync(ct);

		return (Guid)idParameter.Value;
	}

	public async Task UploadAsync(Guid id, Stream stream, CancellationToken ct = default)
	{
		await using var connection = database.CreateConnection();

		await connection.OpenAsync(ct);

		using var transaction = connection.BeginTransaction();

		try
		{
			string? mediaPath;
			byte[] transactionContext;

			await using (var command = new SqlCommand(
				"""
				select [Body].PathName(), GET_FILESTREAM_TRANSACTION_CONTEXT()
				from dbo.Media
				where Id = @Id
				""",
				connection,
				transaction
			))
			{
				command.Parameters.Add("@Id", System.Data.SqlDbType.UniqueIdentifier).Value = id;

				await using var reader = await command.ExecuteReaderAsync(ct);

				if (!await reader.ReadAsync(ct))
					throw new FileNotFoundException("Media record not found.");

				mediaPath = reader.GetString(0);
				transactionContext = reader.GetSqlBinary(1).Value;
			}

			using (var sqlFileStream = new SqlFileStream(
				mediaPath,
				transactionContext,
				FileAccess.Write
			))
			{
				await stream.CopyToAsync(sqlFileStream, ct);
				await sqlFileStream.FlushAsync(ct);
			}

			await transaction.CommitAsync(ct);
		}
		catch
		{
			await transaction.RollbackAsync(ct);
			throw;
		}
	}

	public async Task DownloadAsync(Guid id, Stream destination, CancellationToken ct = default)
	{
		await using var connection = database.CreateConnection();

		await connection.OpenAsync(ct);

		using var transaction = connection.BeginTransaction();

		try
		{
			string? mediaPath;
			byte[] transactionContext;
			string mediaName;

			await using (var command = new SqlCommand(
				"""
				select [Name], [Body].PathName(), GET_FILESTREAM_TRANSACTION_CONTEXT()
				from dbo.Media
				where Id = @id
				""",
				connection,
				transaction
			))
			{
				command.Parameters.Add("@Id", System.Data.SqlDbType.UniqueIdentifier).Value = id;

				await using var reader = await command.ExecuteReaderAsync(ct);

				if (!await reader.ReadAsync(ct))
					throw new FileNotFoundException("Media record not found.");

				mediaName = reader.GetString(0);
				mediaPath = reader.GetString(1);
				transactionContext = reader.GetSqlBinary(2).Value;
			}

			using (var sqlFileStream = new SqlFileStream(
				mediaPath,
				transactionContext,
				FileAccess.Read
			))
			{
				await sqlFileStream.CopyToAsync(destination, ct);
			}

			await transaction.CommitAsync(ct);
		}
		catch
		{
			await transaction.RollbackAsync(ct);
			throw;
		}
	}
}