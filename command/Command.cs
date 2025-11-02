using lab1.communication;

namespace lab1.command
{
    public abstract class Command
    {

        public string CommandName { get; } 
        public string[] Arguments { get; } 
        public string Description { get; } 

        protected Command(string commandName, string[] arguments, string description)
        {
            CommandName = commandName;
            Arguments = arguments;
            Description = description;
        }
        public abstract Response Execute(Request request);
    }
}