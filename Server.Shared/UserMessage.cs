namespace Server.Shared;

public class UserMessage(int id, string username)
{
    public string Username { get; set; } = username;
    public int Id { get; set; } = id;
}