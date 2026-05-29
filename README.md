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
