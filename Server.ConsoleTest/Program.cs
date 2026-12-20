using Microsoft.AspNetCore.SignalR.Client;
using Server.Shared;

Console.WriteLine("Press a button to connect to the server...");
_ = Console.ReadKey();

// Connect to Hub...
const string HUB_URL = "https://localhost:5000";
HubConnection connection = new HubConnectionBuilder().WithUrl(HUB_URL).Build();

// Configuration -> Server send message to client -> "Event Handler"
connection.On<string>(Constants.ReceiveMessage, srvMsg => { Console.WriteLine($"Received: {srvMsg}"); });

connection.On<UserMessage>(Constants.SendUserMessage,
    msg => { Console.WriteLine($"Received: {msg.Id}: {msg.Username}"); });

// Try to connect to the server
Console.WriteLine("Connecting to server...");
await connection.StartAsync();
Console.WriteLine("... Connected");

await connection.SendAsync(Constants.GetUser); // Call get user

Console.WriteLine("What do you want to send to the server?");
string text = Console.ReadLine() ?? "";
await connection.SendAsync(Constants.SendMessage, text);

while (true)
{
}
