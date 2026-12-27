using Exporter.OpenDHT.Model;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Exporter.OpenDHT;

public class OpenDHTClient
{
    private readonly HttpClient _httpClient;

    public OpenDHTClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<NodeStatsDto?> GetNodeStatsAsync(CancellationToken ct = default)
    {
        return await _httpClient.GetFromJsonAsync("/node/stats", NodeJsonContext.Default.NodeStatsDto, ct);
    }

    public async Task<string?> GetStringAsync(string uri, CancellationToken ct = default)
    {
        return await _httpClient.GetStringAsync(uri, ct);
    }
}