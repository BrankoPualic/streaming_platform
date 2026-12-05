using Microsoft.Data.SqlClient;

namespace streaming_platform.api;

public interface IMediaRepository
{
	Task<Guid> PrepareMediaUploadAsync(string name, CancellationToken ct = default);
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
}