#if !WINDOWS
namespace LocalServiceMonitor.Worker;

using System.Diagnostics;
using LocalServiceMonitor.Core;

public class SystemdServiceChecker : IServiceChecker
{
    public async Task<ServiceStatus> GetStatusAsync(
        MonitoredService service,
        CancellationToken cancellationToken
    )
    {
        // This checker assumes Linux environment with systemd
        var psi = new ProcessStartInfo
        {
            FileName = "systemctl",
            ArgumentList = { "is-active", service.SystemName },
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        try
        {
            using var process = new Process();
            process.StartInfo = psi;
            process.Start();

            var output = await process.StandardOutput.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken);

            var status = output.Trim().ToLowerInvariant();

            return status switch
            {
                "active" => ServiceStatus.Running,
                "inactive" => ServiceStatus.Stopped,
                "failed" => ServiceStatus.Failed,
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
