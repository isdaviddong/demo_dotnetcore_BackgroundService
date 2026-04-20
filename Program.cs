using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<SimpleWorker>();

var host = builder.Build();
host.Run();

public sealed class SimpleWorker(ILogger<SimpleWorker> logger) : BackgroundService
{
	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		while (!stoppingToken.IsCancellationRequested)
		{
			DoWork();

			await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
		}
	}

	private void DoWork()
	{
		logger.LogInformation("Background job executed at: {Now}", DateTimeOffset.Now);
	}
}
