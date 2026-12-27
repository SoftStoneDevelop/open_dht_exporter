using Exporter.OpenDHT.Model;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Runtime.CompilerServices;

namespace Exporter.Metrics;

public sealed class ExporterMetrics
{
    public const string MeterName = "open_dht_exporter";

    private const string _osTypeLabel = "os_type";
    private readonly KeyValuePair<string, object?> _iosOsLabelTag;
    private readonly KeyValuePair<string, object?> _unifiedOsLabelTag;
    private readonly KeyValuePair<string, object?> _huaweiOsLabelTag;
    private readonly KeyValuePair<string, object?> _androidOsLabelTag;

    private const string _ipTypeLabel = "ip_type";
    private readonly KeyValuePair<string, object?> _ipv4LabelTag;
    private readonly KeyValuePair<string, object?> _ipv6LabelTag;

    private readonly Meter _meter;
    private readonly Gauge<int> _listenCount;
    private readonly Gauge<int> _pushListenersCount;
    private readonly Gauge<int> _putCount;
    private readonly Gauge<int> _totalPermanentPuts;
    private readonly Gauge<long> _serverStartTime;
    private readonly Gauge<long> _lastUpdated;
    private readonly Gauge<double> _requestRate;

    private readonly Gauge<long> _localStorageSize;
    private readonly Gauge<int> _localStorageValues;

    private readonly Gauge<long> _storageSize;
    private readonly Gauge<int> _storageValues;

    private readonly Gauge<int> _ops;
    private readonly Gauge<int> _port;

    private readonly Gauge<int> _dubious;
    private readonly Gauge<int> _good;
    private readonly Gauge<int> _incoming;
    private readonly Gauge<long> _networkSizeEstimation;
    private readonly Gauge<int> _tableDepth;

    private readonly Gauge<int> _highPriorityCount;
    private readonly Gauge<int> _normalPriorityCount;

    public ExporterMetrics(IMeterFactory meterFactory)
    {
        _meter = meterFactory.Create(MeterName);
        _iosOsLabelTag = new KeyValuePair<string, object?>(_osTypeLabel, "ios");
        _unifiedOsLabelTag = new KeyValuePair<string, object?>(_osTypeLabel, "unified");
        _huaweiOsLabelTag = new KeyValuePair<string, object?>(_osTypeLabel, "huawei");
        _androidOsLabelTag = new KeyValuePair<string, object?>(_osTypeLabel, "android");

        _ipv4LabelTag = new KeyValuePair<string, object?>(_ipTypeLabel, "IPv4");
        _ipv6LabelTag = new KeyValuePair<string, object?>(_ipTypeLabel, "IPv6");

        _listenCount = _meter.CreateGauge<int>("listen_count");
        _pushListenersCount = _meter.CreateGauge<int>("push_listeners_count");
        _putCount = _meter.CreateGauge<int>("put_count");
        _totalPermanentPuts = _meter.CreateGauge<int>("total_permanent_puts");
        _serverStartTime = _meter.CreateGauge<long>("server_start_time");
        _lastUpdated = _meter.CreateGauge<long>("last_updated_time");
        _requestRate = _meter.CreateGauge<double>("request_rate");

        _localStorageSize = _meter.CreateGauge<long>("local_storage_size");
        _localStorageValues = _meter.CreateGauge<int>("local_storage_values");

        _storageSize = _meter.CreateGauge<long>("storage_size");
        _storageValues = _meter.CreateGauge<int>("storage_values");

        _ops = _meter.CreateGauge<int>("ops");
        _port = _meter.CreateGauge<int>("port");

        _dubious = _meter.CreateGauge<int>("dubious");
        _good = _meter.CreateGauge<int>("good");
        _incoming = _meter.CreateGauge<int>("incoming");
        _networkSizeEstimation = _meter.CreateGauge<long>("network_size_estimation");
        _tableDepth = _meter.CreateGauge<int>("table_depth");

        _highPriorityCount = _meter.CreateGauge<int>("high_priority_count");
        _normalPriorityCount = _meter.CreateGauge<int>("normal_priority_count");
    }

    public void SetStats(NodeStatsDto? stats)
    {
        if (stats == null)
        {
            return;
        }

        _listenCount.Record(stats.ListenCount);
        _pushListenersCount.Record(stats.PushListenersCount);
        _putCount.Record(stats.PutCount);
        _totalPermanentPuts.Record(stats.TotalPermanentPuts);
        _serverStartTime.Record(stats.ServerStartTime);
        _lastUpdated.Record(stats.LastUpdated);
        _requestRate.Record(stats.RequestRate);

        if (stats.NodeInfo != null)
        {
            _localStorageSize.Record(stats.NodeInfo.Local_storage_size);
            _localStorageValues.Record(stats.NodeInfo.Local_Storage_values);

            _storageSize.Record(stats.NodeInfo.Storage_size);
            _storageValues.Record(stats.NodeInfo.Storage_values);

            _ops.Record(stats.NodeInfo.Ops);

            _port.Record(stats.NodeInfo.Port_ipv4, _ipv4LabelTag);
            SetIpStats(stats.NodeInfo.Ipv4, _ipv4LabelTag);

            _port.Record(stats.NodeInfo.Port_ipv6, _ipv6LabelTag);
            SetIpStats(stats.NodeInfo.Ipv6, _ipv6LabelTag);
        }

        SetPushStats(stats.IosPush, _iosOsLabelTag);
        SetPushStats(stats.UnifiedPush, _unifiedOsLabelTag);
        SetPushStats(stats.HuaweiPush, _huaweiOsLabelTag);
        SetPushStats(stats.AndroidPush, _androidOsLabelTag);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SetIpStats(NodeIpInfoDto? nodeIpInfo, KeyValuePair<string, object?> tag)
    {
        if (nodeIpInfo == null)
        {
            return;
        }

        _dubious.Record(nodeIpInfo.Dubious, tag);
        _good.Record(nodeIpInfo.Good, tag);
        _incoming.Record(nodeIpInfo.Incoming, tag);
        _networkSizeEstimation.Record(nodeIpInfo.Network_size_estimation, tag);
        _tableDepth.Record(nodeIpInfo.Table_depth, tag);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SetPushStats(PushInfoDto? pushInfo, KeyValuePair<string, object?> tag)
    {
        if (pushInfo == null)
        {
            return;
        }

        _highPriorityCount.Record(pushInfo.HighPriorityCount, tag);
        _normalPriorityCount.Record(pushInfo.NormalPriorityCount, tag);
    }
}