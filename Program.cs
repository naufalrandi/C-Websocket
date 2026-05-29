using System.Net.WebSockets;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseWebSockets();

app.MapGet("/", () => Results.Redirect("/health"));

app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    service = "C-Websocket",
    websocket = "/ws",
    timestamp = DateTimeOffset.UtcNow
}));

app.Map("/ws", async context =>
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsync("Expected a WebSocket request.");
        return;
    }

    using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
    var buffer = new byte[4096];

    while (webSocket.State == WebSocketState.Open)
    {
        var result = await webSocket.ReceiveAsync(buffer, context.RequestAborted);

        if (result.MessageType == WebSocketMessageType.Close)
        {
            await webSocket.CloseAsync(
                WebSocketCloseStatus.NormalClosure,
                "Closing",
                context.RequestAborted);
            break;
        }

        var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
        var response = Encoding.UTF8.GetBytes($"echo: {message}");

        await webSocket.SendAsync(
            response,
            WebSocketMessageType.Text,
            true,
            context.RequestAborted);
    }
});

app.Run();
