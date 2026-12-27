namespace Exporter.OpenDHT.Model;

public sealed class NodeIpInfoDto
{
    public int Dubious { get; set; }

    public int Good { get; set; }

    public int Incoming { get; set; }

    public long Network_size_estimation { get; set; }

    public int Table_depth { get; set; }
}