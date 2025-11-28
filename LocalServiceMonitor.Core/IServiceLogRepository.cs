namespace LocalServiceMonitor.Core
{
    public interface IServiceLogRepository
    {
        // Initializes the repository, creating necessary structures.
        Task InitializeAsync(CancellationToken cancellationToken = default);

        // Adds a new service log entry to the repository.
        Task AddAsync(ServiceLog log, CancellationToken cancellationToken = default);

        // Retrieves a list of service logs, optionally filtered by system name and limited in number.
        Task<IReadOnlyList<ServiceLog>> GetLogsAsync(
            string? systemName,
            int limit,
            CancellationToken cancellationToken = default
        );
    }
}
