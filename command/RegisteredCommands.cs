namespace lab1.command;

public class RegisteredCommands
{
    public static readonly Dictionary<string, Command> MAP = new Dictionary<string, Command>();

    static RegisteredCommands()
    {
        RegisterCommand(new AddCommand());
        RegisterCommand(new DeleteCommand());
        RegisterCommand(new SearchCommand());
    }
    
    
    private static void RegisterCommand(Command command)
    {
        MAP.Add(command.CommandName, command);
    }
}