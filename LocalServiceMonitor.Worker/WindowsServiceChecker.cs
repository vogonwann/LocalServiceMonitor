#if WINDOWS

namespace LocalServiceMonitor.Worker;

using System.ServiceProcess;
using LocalServiceMonitor.Core;

public class WindowsServiceChecker : IServiceChecker
{
    public async Task<ServiceStatus> GetStatusAsync(
        MonitoredService service,
        CancellationToken cancellationToken
    )
    {
        try
        {
            using var sc = new ServiceController(service.SystemName);
            // Simulate async operation
            await Task.Delay(10, cancellationToken);

            return sc.Status switch
            {
                ServiceControllerStatus.Running => ServiceStatus.Running,
                ServiceControllerStatus.Stopped => ServiceStatus.Stopped,
                _ => ServiceStatus.Unknown,
            };
        }
        catch
        {
            return ServiceStatus.Unknown;
        }
    }
}
#endif
