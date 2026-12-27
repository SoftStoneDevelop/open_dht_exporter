namespace Exporter.OpenDHT.Model;

public sealed class NodeInfoDto
{
    public string? Node_id { get; set; }

    public int Ops { get; set; }

    public int Port_ipv4 { get; set; }

    public int Port_ipv6 { get; set; }

    public long Storage_size { get; set; }

    public int Storage_values { get; set; }

    public long Local_storage_size { get; set; }

    public int Local_Storage_values { get; set; }

    public NodeIpInfoDto? Ipv4 { get; set; }

    public NodeIpInfoDto? Ipv6 { get; set; }
}