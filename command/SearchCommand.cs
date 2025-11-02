using lab1.collection;
using lab1.communication;

namespace lab1.command;

public class SearchCommand : Command
{
    public SearchCommand() : base("search", new string[]{"word"}, "search for recipes by any word")
    {
    }

    public override Response Execute(Request request)
    {
        if (request.Arguments.Length < 1)
        {
            return Response.Error("Not enough arguments. Usage: search <word>");
        }

        var searchWord = request.Arguments[0];
        var manager = CollectionManager.GetInstance();
        var results = manager.Search(searchWord);
        
        if (results.Count == 0)
        {
            return Response.Success($"No recipes found containing '{searchWord}'");
        }

        var resultText = $"Found {results.Count} recipe(s):\n";
        resultText += string.Join("\n---\n", results.Select(r => 
            $"Title: {r.Title}\nDescription: {r.Description}\nSteps: {r.Steps}"
        ));
        
        return Response.Success(resultText);
    }
}