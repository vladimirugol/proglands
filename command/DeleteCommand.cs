using lab1.collection;
using lab1.communication;

namespace lab1.command;

public class DeleteCommand : Command
{
    public DeleteCommand() : base("delete", new string[]{"title"}, "delete recipe by name")
    {
    }

    public override Response Execute(Request request)
    {
        if (request.Arguments.Length < 1)
        {
            return Response.Error("Not enough arguments. Usage: delete <title>");
        }

        var title = request.Arguments[0];
        var manager = CollectionManager.GetInstance();
        
        if (manager.Delete(title))
        {
            return Response.Success($"Recipe '{title}' deleted successfully");
        }
        
        return Response.Error($"Recipe '{title}' not found");
    }
}