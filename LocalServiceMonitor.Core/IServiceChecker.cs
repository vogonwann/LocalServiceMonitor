namespace LocalServiceMonitor.Core;

public interface IServiceChecker
{
    Task<ServiceStatus> GetStatusAsync(
        MonitoredService service,
        CancellationToken cancellationToken
    );
}
