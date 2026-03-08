using module7cw;

Console.WriteLine("command pattern: ");
RemoteControl remote = new();

Light light = new();
TV tv = new();
AirConditioner ac = new();

ICommand lightOn = new LightOnCommand(light);
ICommand tvOn = new TVOnCommand(tv);
ICommand acOn = new ACOnCommand(ac);

ICommand lightOff = new LightOffCommand(light);
Console.WriteLine("\nMacro command:");
remote.Execute(lightOn);
remote.Execute(tvOn);
remote.Execute(acOn);
remote.Execute(lightOff);

ICommand[] partyCommands = { lightOn, tvOn, acOn };
MacroCommand partyMode = new([.. partyCommands]);
remote.Execute(partyMode);

Console.WriteLine("\nUndo macro:");
remote.Undo();

Console.WriteLine("template method");

ReportGenerator generator = new PDFReport();
generator.CreateReport();

generator = new ExcellReport();
generator.CreateReport();

generator = new HTMLReport();
generator.CreateReport();

Console.WriteLine("pattern mediator");

IMediator mediator = new ChannelMediator();

IUser alice = new User(mediator, "Алиса");
IUser bob = new User(mediator, "Боб");
IUser charlie = new User(mediator, "Чарли");

mediator.AddUserToChannel("general", alice);
mediator.AddUserToChannel("general", bob);
mediator.AddUserToChannel("general", charlie);

Console.WriteLine("--- Сообщение в общий канал ---");
bob.Send("Всем привет!", "general");
