using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
// ↓IHostedServiceとして登録（Singletonとして登録され、Hostが起動・終了を管理）
builder.Services.AddHostedService<MyService>();

IHost host = builder.Build();

await host.RunAsync();


public class MyService : BackgroundService
{
    private readonly ILogger<MyService> _logger;

    public MyService(ILogger<MyService> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("サービス開始");

        // 何らかの処理（ここでは3秒待機）
        await Task.Delay(3000, stoppingToken);

        _logger.LogInformation("サービス終了");
    }
}