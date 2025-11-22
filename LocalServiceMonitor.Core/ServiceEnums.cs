namespace LocalServiceMonitor.Core
{
    public enum ServiceStatus
    {
        Unknown,
        Running,
        Stopped,
        Failed,
    }

    public enum ServiceType
    {
        SystemdService,
        WindowsService,
    }
}
