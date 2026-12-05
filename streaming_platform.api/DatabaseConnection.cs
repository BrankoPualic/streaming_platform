using Microsoft.Data.SqlClient;

namespace streaming_platform.api;

public class DatabaseConnection(IConfiguration config)
{
	private readonly string? _connectionString = config.GetConnectionString("Database");

	public SqlConnection CreateConnection()
	{
		if (string.IsNullOrWhiteSpace(_connectionString))
			throw new InvalidOperationException("Connection string is invalid");

		return new SqlConnection(_connectionString);
	}
}