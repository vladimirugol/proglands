
using lab1.command;
namespace lab1.communication
{
    public class Router
    {
        private static Router _instance;

        private Router() { }

        public static Router GetInstance()
        {
            return _instance ??= new Router();
        }
        
        public Response Route(Request request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.CommandName))
            {
                return Response.Error("Request must have a command name.");
            }

            try
            {
                
                string commandName = request.CommandName;
                
                if (RegisteredCommands.MAP.TryGetValue(commandName, out Command command))
                {
                    try
                    {
                        return command.Execute(request);
                    }
                    catch (IndexOutOfRangeException) 
                    {
                        return Response.Error($"Wrong count og args (min count of args {command.Arguments.Length}).");
                    }
                    
                    catch (ArgumentException e) 
                    {
                        return Response.Error($"Wrong args: {e.Message}");
                    }
                    catch (Exception e)
                    {
                        return Response.Error($"'{commandName}' error: {e.Message}");
                    }
                }
                else
                {
                    return Response.Error("Command not found.");
                }
            }
            catch (Exception e)
            {
                return Response.Error("Internal server error.");
            }
        }
    }
}