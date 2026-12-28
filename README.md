<h1 align="center">
  <a>OpenDHT Exporter</a>
</h1>

```yaml
services:
  exporter:
    image: ghcr.io/softstonedevelop/open_dht_exporter:latest
    container_name: dhtnode-exporter
    restart: unless-stopped
    network_mode: host
    environment:
      ASPNETCORE_URLS: http://127.0.0.1:9105
      DHTNode__Url: http://127.0.0.1:8000
      # Forcefully disable Server GC
      DOTNET_gcServer: 0
      # Aggressive memory conservation
      DOTNET_GCConserveMemory: 9
      # Hard limit for GC heap: ~35 MB (in hex)
      DOTNET_GCHeapHardLimit: 0x2300000
    logging:
      driver: "json-file"
      options:
        max-size: "10m"
        max-file: "3"
    deploy:
      resources:
        limits:
          memory: 50M
    memswap_limit: 50m
```

See the detailed instructions for deploying the exporter and the OpenDHT node on [Guide](https://blog.vibr.info/en/guides/open_dht/exporter/)

![Описание картинки](Dashboard/OpenDHT-v1.png)
