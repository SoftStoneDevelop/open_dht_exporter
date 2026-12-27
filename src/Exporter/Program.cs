using Exporter.Metrics;
using Exporter.OpenDHT;
using Exporter.Settings;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OpenTelemetry.Metrics;
using System;
using System.Threading.Tasks;

namespace Exporter
{
    public class Program
    {
        public async static Task Main(string[] args)
        {
            var builder = WebApplication.CreateSlimBuilder(args);
            builder.Services.Configure<DHTNodeSettings>(builder.Configuration.GetSection(DHTNodeSettings.SectionName));
            builder.Services.AddHostedService<ExporterWorker>();
            builder.Services.AddHttpClient<OpenDHTClient>((sp, client) =>
            {
                var settings = sp.GetRequiredService<IOptions<DHTNodeSettings>>().Value;
                client.BaseAddress = new Uri(settings.Url);
            });

            builder.Services.AddOpenTelemetry()
            .WithMetrics(metrics =>
            {
                metrics.AddMeter(ExporterMetrics.MeterName);
                metrics.AddPrometheusExporter();
            });

            var app = builder.Build();
            app.MapPrometheusScrapingEndpoint();

            await app.RunAsync();
        }
    }
}