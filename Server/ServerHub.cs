using Microsoft.AspNetCore.SignalR;
using Server.Shared;

namespace Server;

public class ServerHub : Hub
{
    public async Task SendMessage(string msg)
    {
        // Notify all clients
        await Clients.All.SendAsync(Constants.ReceiveMessage, $"Server answers: {msg}");
    }

    public async Task GetUser()
    {
        // Notify only the sender
        await Clients.Caller.SendAsync(Constants.SendUserMessage, new UserMessage(42, "Hubert"));
    }
}