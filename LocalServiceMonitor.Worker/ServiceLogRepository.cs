namespace LocalServiceMonitor.Worker;

using LocalServiceMonitor.Core;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

public class ServiceLogRepository : IServiceLogRepository
{
	private readonly string _connectionString;

	public ServiceLogRepository(IConfiguration configuration)
	{
		_connectionString = configuration.GetConnectionString("ServiceLogs")
		                    ?? "Data Source=servicelogs.db";
	}

	public async Task InitializeAsync(CancellationToken cancellationToken = default)
	{
		using var connection = new SqliteConnection(_connectionString);
		await connection.OpenAsync(cancellationToken);

		var command = connection.CreateCommand();
		command.CommandText =
			"""
				    CREATE TABLE IF NOT EXISTS ServiceLogs (
					Id INTEGER PRIMARY KEY AUTOINCREMENT,
					ServiceName TEXT NOT NULL,
					SystemName TEXT NOT NULL,
					Status INTEGER NOT NULL,
					Timestamp TEXT NOT NULL
				    );
			""";
		await command.ExecuteNonQueryAsync(cancellationToken);
	}

	public async Task AddAsync(ServiceLog log, CancellationToken cancellationToken = default)
	{
		await using var connection = new SqliteConnection(_connectionString);
		await connection.OpenAsync(cancellationToken);

		var command = connection.CreateCommand();
		command.CommandText =
			"""
				    INSERT INTO ServiceLogs (ServiceName, SystemName, Status, Timestamp)
				    VALUES ($serviceName, $systemName, $status, $timestamp);
			""";
		command.Parameters.AddWithValue("$serviceName", log.ServiceName);
		command.Parameters.AddWithValue("$systemName", log.SystemName);
		command.Parameters.AddWithValue("$status", (int)log.Status);
		command.Parameters.AddWithValue("$timestamp", log.Timestamp.ToString("o"));

		await command.ExecuteNonQueryAsync(cancellationToken);
	}

	public async Task<IReadOnlyList<ServiceLog>> GetLogsAsync(string? systemName, int limit,
		CancellationToken cancellationToken = default)
	{
		var result = new List<ServiceLog>();
		
		await using var connection = new SqliteConnection(_connectionString);
		await connection.OpenAsync(cancellationToken);
		
		var command = connection.CreateCommand();
		
		if (string.IsNullOrEmpty(systemName))
		{
			command.CommandText =
				"""
					    SELECT Id, ServiceName, SystemName, Status, Timestamp
					    FROM ServiceLogs
					    ORDER BY Timestamp DESC
					    LIMIT $limit;
				""";
			command.Parameters.AddWithValue("$limit", limit);
		}
		else
		{
			command.CommandText =
				"""
					    SELECT Id, ServiceName, SystemName, Status, Timestamp
					    FROM ServiceLogs
					    WHERE SystemName = $systemName
					    ORDER BY Timestamp DESC
					    LIMIT $limit;
				""";
			command.Parameters.AddWithValue("$systemName", systemName);
			command.Parameters.AddWithValue("$limit", limit);
		}
		
		await using var reader = await command.ExecuteReaderAsync(cancellationToken);
		
		while (await reader.ReadAsync(cancellationToken))
		{
			var log = new ServiceLog
			{
				Id = reader.GetInt64(0),
				ServiceName = reader.GetString(1),
				SystemName = reader.GetString(2),
				Status = (ServiceStatus)reader.GetInt32(3),
				Timestamp = DateTimeOffset.Parse(reader.GetString(4))
			};
			result.Add(log);
		}
		
		return result;
	}
}
