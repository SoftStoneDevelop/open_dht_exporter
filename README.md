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
```

See the detailed instructions for deploying the exporter and the OpenDHT node on [Guide](https://blog.vibr.info/en/guides/open_dht/exporter/)

![Описание картинки](Dashboard/OpenDHT-v1.png)
