using lab1.collection;
using lab1.communication;

namespace lab1.command;

public class AddCommand : Command
{
    public AddCommand() : base("add", new string[]{"title", "description", "steps"}, "add new recipe")
    {
    }

    public override Response Execute(Request request)
    {
        if (request.Arguments.Length < 3)
        {
            return Response.Error("Not enough arguments. Usage: add <title> <description> <steps>");
        }

        var title = request.Arguments[0];
        var description = request.Arguments[1];
        
        if (!int.TryParse(request.Arguments[2], out var steps) || steps <= 0)
        {
            return Response.Error("Steps must be a positive integer");
        }

        var recipe = new Recipe(title, description, steps);
        var manager = CollectionManager.GetInstance();
        
        if (manager.Add(recipe))
        {
            return Response.Success($"Recipe '{title}' added successfully");
        }
        
        return Response.Error($"Failed to add recipe '{title}'");
    }
}