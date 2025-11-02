using lab1.communication;

namespace lab1.ui;

public class MenuHandler
{
    private readonly Router _router;

    public MenuHandler(Router router)
    {
        _router = router;
    }

    public void Run()
    {
        Console.WriteLine("=== Cookbook Management System ===");
        Console.Out.Flush();
        
        _ = DatabaseManager.GetInstance();
        Console.Out.Flush();
        
        while (true)
        {
            DisplayMenu();
            Console.Out.Flush();
            Console.Write("\nSelect an option: ");
            Console.Out.Flush();
            var choice = Console.ReadLine()?.Trim();
            
            if (string.IsNullOrEmpty(choice))
            {
                continue;
            }
            
            Response response;
            
            switch (choice.ToLower())
            {
                case "1":
                case "add":
                    response = HandleAdd();
                    break;
                case "2":
                case "delete":
                    response = HandleDelete();
                    break;
                case "3":
                case "search":
                    response = HandleSearch();
                    break;
                case "4":
                case "exit":
                case "quit":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("\nInvalid choice. Please try again.");
                    continue;
            }
            
            Console.WriteLine(response.IsSuccess ? response.Message : $"Error: {response.Message}");
        }
    }
    
    private void DisplayMenu()
    {
        Console.WriteLine();
        Console.WriteLine("Menu:");
        Console.WriteLine("1. Add new recipe");
        Console.WriteLine("2. Delete recipe by name");
        Console.WriteLine("3. Search for recipe");
        Console.WriteLine("4. Exit");
    }
    
    private Response HandleAdd()
    {
        Console.Write("Enter recipe title: ");
        var title = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(title))
        {
            return Response.Error("Title cannot be empty");
        }
        
        Console.Write("Enter recipe description: ");
        var description = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(description))
        {
            return Response.Error("Description cannot be empty");
        }
        
        Console.Write("Enter number of steps: ");
        var stepsStr = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(stepsStr))
        {
            return Response.Error("Steps cannot be empty");
        }
        
        var request = new Request("add", new[] { title, description, stepsStr });
        return _router.Route(request);
    }
    
    private Response HandleDelete()
    {
        Console.Write("Enter recipe title to delete: ");
        var title = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(title))
        {
            return Response.Error("Title cannot be empty");
        }
        
        var request = new Request("delete", new[] { title });
        return _router.Route(request);
    }
    
    private Response HandleSearch()
    {
        Console.Write("Enter search word: ");
        var searchWord = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(searchWord))
        {
            return Response.Error("Search word cannot be empty");
        }
        
        var request = new Request("search", new[] { searchWord });
        return _router.Route(request);
    }
}

