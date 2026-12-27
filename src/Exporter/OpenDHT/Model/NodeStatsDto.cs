namespace Exporter.OpenDHT.Model;

public sealed class NodeStatsDto
{
    public int ListenCount { get; set; }

    public int PushListenersCount { get; set; }

    public int PutCount { get; set; }

    public double RequestRate { get; set; }

    public int TotalPermanentPuts { get; set; }

    public long ServerStartTime { get; set; }

    public long LastUpdated { get; set; }

    public PushInfoDto? UnifiedPush { get; set; }

    public PushInfoDto? IosPush { get; set; }

    public PushInfoDto? HuaweiPush { get; set; }

    public PushInfoDto? AndroidPush { get; set; }

    public NodeInfoDto? NodeInfo { get; set; }
}