namespace module7cw;

public interface ICommand
{
    void Execute();
    void Undo();
}

public class Light
{
    public void On()
    {
        Console.WriteLine("Light is ON");
    }

    public void Off()
    {
        Console.WriteLine("Light is OFF");
    }
}

public class TV
{
    public void On()
    {
        Console.WriteLine("TV is ON");
    }

    public void Off()
    {
        Console.WriteLine("TV is OFF");
    }
}

public class AirConditioner
{
    public void On()
    {
        Console.WriteLine("Air Conditioner is ON");
    }

    public void Off()
    {
        Console.WriteLine("Air Conditioner is OFF");
    }
}

public class LightOnCommand(Light light) : ICommand
{
    public Light Light { get; set; } = light;

    public void Execute()
    {
        Light.On();
    }

    public void Undo()
    {
        Light.Off();
    }
}

public class LightOffCommand(Light light) : ICommand
{
    public Light Light { get; set; } = light;

    public void Execute()
    {
        Light.Off();
    }

    public void Undo()
    {
        Light.On();
    }
}

public class TVOnCommand(TV tv) : ICommand
{
    public TV Tv { get; set; } = tv;

    public void Execute()
    {
        Tv.On();
    }

    public void Undo()
    {
        Tv.Off();
    }
}

public class TVOffCommand(TV tv) : ICommand
{
    public TV Tv { get; set; } = tv;

    public void Execute()
    {
        Tv.Off();
    }

    public void Undo()
    {
        Tv.On();
    }
}

public class ACOnCommand(AirConditioner ac) : ICommand
{
    public AirConditioner Ac { get; set; } = ac;

    public void Execute()
    {
        Ac.On();
    }

    public void Undo()
    {
        Ac.Off();
    }
}

public class ACOffCommand(AirConditioner ac) : ICommand
{
    public AirConditioner Ac { get; set; } = ac;

    public void Execute()
    {
        Ac.Off();
    }

    public void Undo()
    {
        Ac.On();
    }
}

public class MacroCommand(List<ICommand> commands) : ICommand
{
    public List<ICommand> Commands { get; private set; } = commands;

    public void Execute()
    {
        Commands.ForEach(c => c.Execute());
    }

    public void Undo()
    {
        Commands.ForEach(c => c.Undo());
    }
}

public class RemoteControl
{
    public Stack<ICommand> History { get; private set; } = [];

    public void Execute(ICommand command)
    {
        command.Execute();
        History.Push(command);
    }

    public void Undo()
    {
        ICommand command = History.Pop();
        command.Undo();
    }
}
