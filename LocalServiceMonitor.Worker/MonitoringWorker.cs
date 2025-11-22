namespace LocalServiceMonitor.Worker;

using LocalServiceMonitor.Core;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public class MonitoringWorker : BackgroundService
{
    private readonly ILogger<MonitoringWorker> _logger;
    private readonly IServiceChecker _serviceChecker;
    private readonly IOptions<MonitorOptions> _options;

    public MonitoringWorker(
        ILogger<MonitoringWorker> logger,
        IServiceChecker serviceChecker,
        IOptions<MonitorOptions> options
    )
    {
        _logger = logger;
        _serviceChecker = serviceChecker;
        _options = options;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Local Service Monitor started at: {time}", DateTimeOffset.Now);
        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTimeOffset.Now;
            foreach (var service in _options.Value.Services)
            {
                await CheckServiceAsync(service, stoppingToken);
            }
            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
        }
    }

    private async Task CheckServiceAsync(
        MonitoredService service,
        CancellationToken cancellationToken
    )
    {
        var status = await _serviceChecker.GetStatusAsync(service, cancellationToken);
        _logger.LogInformation(
            "Service '{Name} ({systemName})' is {status} at {time}",
            service.Name,
            service.SystemName,
            status,
            DateTimeOffset.Now
        );
    }
}
