namespace LocalServiceMonitor.Core;

public class ServiceLog
{
    public long Id { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string SystemName { get; set; } = string.Empty;
    public ServiceStatus Status { get; set; }
    public DateTimeOffset Timestamp { get; set; }
}
