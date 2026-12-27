<h1 align="center">
  <a>OpenDHT Exporter</a>
</h1>

```yaml
services:
  exporter:
    image: exporter:latest
    container_name: opendht_exporter
    restart: unless-stopped
    ports:
      - "5114:8080"
    environment:
      - DHTNode__Url=http://127.0.0.1:8000
```