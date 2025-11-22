using LocalServiceMonitor.Core;
using LocalServiceMonitor.Worker;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(
        (hostContext, services) =>
        {
            // Configure MonitorOptions from appsettings.json
            services.Configure<MonitorOptions>(hostContext.Configuration.GetSection("Monitor"));

#if WINDOWS
            services.AddSingleton<IServiceChecker, WindowsServiceChecker>();
#else
            services.AddSingleton<IServiceChecker, SystemdServiceChecker>();
#endif
            services.AddHostedService<MonitoringWorker>();
        }
    )
    .Build();

await host.RunAsync();
