using Exporter.OpenDHT.Model;
using System.Text.Json.Serialization;

namespace Exporter.OpenDHT;

[JsonSerializable(typeof(NodeStatsDto))]
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
sealed internal partial class NodeJsonContext : JsonSerializerContext
{
}