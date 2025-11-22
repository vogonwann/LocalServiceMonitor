namespace LocalServiceMonitor.Core
{
    public class MonitorOptions
    {
        public List<MonitoredService> Services { get; set; } = new();
    }
}
