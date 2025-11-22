namespace LocalServiceMonitor.Core
{
    public class MonitoredService
    {
        public string Name { get; set; } = string.Empty;
        public string SystemName { get; set; } = string.Empty;
        public ServiceType Type { get; set; }
        public int CheckIntervalSeconds { get; set; }
        public bool AlertOnDown { get; set; }
    }
}
