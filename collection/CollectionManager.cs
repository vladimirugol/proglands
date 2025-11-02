using lab1.database.query;

namespace lab1.collection;

public class CollectionManager
{
    private static CollectionManager? _instance;
    
    public List<Recipe> Collection { get; } = new List<Recipe>();
    
    public static CollectionManager GetInstance()
    {
        return _instance ??= new CollectionManager();
    }
    
    private CollectionManager()
    {
        Load();
    }
    
    public bool Add(Recipe recipe)
    {
        long recipeId = RecipeService.GetInstance().Add(recipe);
        if (recipeId != -1)
        {
            recipe.Id = recipeId;
            Collection.Add(recipe);
            RecipeService.GetInstance().Save();
            return true;
        }
        return false;
    }
    
    public void Load()
    {
        Collection.Clear();
        var allRecipes = RecipeService.GetInstance().Load();
        Collection.AddRange(allRecipes);
    }
    
    public bool Delete(string title)
    {
        var recipe = Collection.FirstOrDefault(r => r.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        if (recipe != null && RecipeService.GetInstance().Delete(title))
        {
            Collection.Remove(recipe);
            RecipeService.GetInstance().Save();
            return true;
        }
        return false;
    }
    
    public List<Recipe> Search(string searchWord)
    {
        return RecipeService.GetInstance().Search(searchWord);
    }
}