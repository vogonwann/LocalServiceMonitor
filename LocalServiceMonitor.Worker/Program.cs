using LocalServiceMonitor.Core;
using LocalServiceMonitor.Worker;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Load config
builder.Services.Configure<MonitorOptions>(
    builder.Configuration.GetSection("Monitor"));

// Platform-specific service checker
#if WINDOWS
builder.Services.AddSingleton<IServiceChecker, WindowsServiceChecker>();
#else
builder.Services.AddSingleton<IServiceChecker, SystemdServiceChecker>();
#endif

// SQLite repo
builder.Services.AddSingleton<IServiceLogRepository, ServiceLogRepository>();

// Register MonitoringWorker as a singleton service
builder.Services.AddSingleton<MonitoringWorker>();

// Use the same instance as the hosted service
builder.Services.AddHostedService(sp => sp.GetRequiredService<MonitoringWorker>());

var app = builder.Build();

app.MapGet("/", () => "LocalServiceMonitor API is running!");

app.MapGet("/services", (IOptions<MonitorOptions> options) =>
{
    return Results.Ok(options.Value.Services);
});

app.MapGet("/status", (MonitoringWorker worker) =>
{
    return Results.Ok(worker.GetLatestStatuses());
});

app.MapGet("/history/{systemName}", async (
    string systemName,
    int limit,
    IServiceLogRepository repo) =>
{
    var logs = await repo.GetLogsAsync(systemName, limit);
    return Results.Ok(logs);
});

app.MapGet("/history", async (
    int limit,
    IServiceLogRepository repo) =>
{
    var logs = await repo.GetLogsAsync(null, limit);
    return Results.Ok(logs);
});

await app.RunAsync();