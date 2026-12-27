using Exporter.Metrics;
using Exporter.OpenDHT;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics.Metrics;
using System.Threading;
using System.Threading.Tasks;

namespace Exporter;

public class ExporterWorker : BackgroundService
{
    private readonly ILogger<ExporterWorker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ExporterMetrics _metrics;

    public ExporterWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<ExporterWorker> logger,
        IMeterFactory meterFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _metrics = new ExporterMetrics(meterFactory);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(15));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var dhtNode = scope.ServiceProvider.GetRequiredService<OpenDHTClient>();

                var nodeStats = await dhtNode.GetNodeStatsAsync(stoppingToken);
                _metrics.SetStats(nodeStats);
            }
            catch (OperationCanceledException)
            {
                // ignore
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving statistics from the node");
            }
        }
    }
}