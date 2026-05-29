# C-Websocket

Simple ASP.NET Core WebSocket API with a health check endpoint and echo socket.

## Run

```bash
/usr/local/share/dotnet/dotnet run --urls http://localhost:5081
```

## Check Health

```bash
curl http://localhost:5081/health
```

## Test WebSocket

Connect to:

```text
ws://localhost:5081/ws
```

Messages are echoed back with an `echo: ` prefix.

## Deploy With Docker Compose

From this project folder:

```bash
cd /Users/star/Documents/visiongroup/C-Websocket
docker compose up -d
```

The compose service publishes this API on port `5081`.
