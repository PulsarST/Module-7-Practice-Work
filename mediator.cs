namespace module7cw;

public interface IMediator
{
    void SendMessage(string message, string channel, IUser user);
    void AddUserToChannel(string channel, IUser user);
}

public interface IUser
{
    string Name { get; }
    void Send(string message, string channel);
    void Receive(string message, string channel);
}

public class User(IMediator mediator, string name) : IUser
{
    public IMediator Mediator { get; private set; } = mediator;
    public string Name { get; } = name;

    public void Send(string message, string channel)
    {
        Console.WriteLine($"[ОТПРАВКА] {Name} в канал #{channel}: {message}");
        Mediator.SendMessage(message, channel, this);
    }

    public void Receive(string message, string channel)
    {
        Console.WriteLine($"[ПОЛУЧЕНО] {Name} в канале #{channel} видит: {message}");
    }
}

public class ChannelMediator : IMediator
{
    public Dictionary<string, List<IUser>> Channels { get; private set; } = [];

    public void AddUserToChannel(string channel, IUser user)
    {
        if (!Channels.TryGetValue(channel, out List<IUser>? value))
        {
            value = [];
            Channels[channel] = value;
        }

        value.Add(user);
    }

    public void SendMessage(string message, string channel, IUser sender)
    {
        if (Channels.TryGetValue(channel, out List<IUser>? value))
        {
            foreach (var user in value)
            {
                if (user != sender)
                {
                    user.Receive($"{sender.Name}: {message}", channel);
                }
            }
        }
    }
}
