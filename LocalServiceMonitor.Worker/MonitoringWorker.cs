using LocalServiceMonitor.Core;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LocalServiceMonitor.Worker;

public class MonitoringWorker : BackgroundService
{
    private readonly ILogger<MonitoringWorker> _logger;
    private readonly IServiceChecker _serviceChecker;
    private readonly IServiceLogRepository _logRepository;
    private readonly MonitorOptions _options;

    // Cache of last known statuses per service (key = SystemName)
    private readonly Dictionary<string, ServiceStatus> _lastStatuses =
        new(StringComparer.OrdinalIgnoreCase);

    private bool _initialized;

    public MonitoringWorker(
        ILogger<MonitoringWorker> logger,
        IServiceChecker serviceChecker,
        IServiceLogRepository logRepository,
        IOptions<MonitorOptions> options)
    {
        _logger = logger;
        _serviceChecker = serviceChecker;
        _logRepository = logRepository;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Local Service Monitor started at: {time}", DateTimeOffset.Now);

        if (!_initialized)
        {
            await _logRepository.InitializeAsync(stoppingToken);
            _initialized = true;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            foreach (var service in _options.Services)
            {
                await CheckServiceAsync(service, stoppingToken);
            }

            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
        }
    }
    
    public IReadOnlyDictionary<string, ServiceStatus> GetLatestStatuses()
    {
        return _lastStatuses;
    }

    private async Task CheckServiceAsync(MonitoredService service, CancellationToken cancellationToken)
    {
        var status = await _serviceChecker.GetStatusAsync(service, cancellationToken);

        var key = service.SystemName;

        // Read last status from in-memory cache
        _lastStatuses.TryGetValue(key, out var lastStatus);

        _logger.LogInformation(
            "Probe for {Name} ({SystemName}): current={CurrentStatus}, last={LastStatus}",
            service.Name,
            service.SystemName,
            status,
            lastStatus);

        if (lastStatus == status)
        {
            // No status change → do not log to database
            _logger.LogDebug(
                "No status change for {Name} ({SystemName}), still {Status}",
                service.Name,
                service.SystemName,
                status);

            return;
        }

        // Update cache with new status
        _lastStatuses[key] = status;

        // Log to database only when status actually changes
        var log = new ServiceLog
        {
            ServiceName = service.Name,
            SystemName = service.SystemName,
            Status = status,
            Timestamp = DateTimeOffset.UtcNow
        };

        await _logRepository.AddAsync(log, cancellationToken);

        _logger.LogInformation(
            "Status change logged for {Name} ({SystemName}): {OldStatus} -> {NewStatus}",
            service.Name,
            service.SystemName,
            lastStatus,
            status);
    }
}
