using System.Data.Common;
using System.Linq;
using lab1;
using Npgsql;

namespace lab1.database.query;

public class RecipeService
{
    private static RecipeService? _instance;
    
    private static readonly string FindAllRecipes = "SELECT * FROM recipes";
    private static readonly string DeleteByName = "DELETE FROM recipes WHERE title = @Title";
    private static readonly string AddRecipe = "INSERT INTO recipes (title, description, steps) VALUES (@Title, @Description, @Steps) RETURNING id";

    public static RecipeService GetInstance()
    {
        return _instance ??= new RecipeService();
    }

    public List<Recipe> Load()
    {
        try
        {
            using var connection = DatabaseManager.GetInstance().GetConnection();
            connection.Open();
            using var command = new NpgsqlCommand(FindAllRecipes, (NpgsqlConnection)connection);
            using var reader = command.ExecuteReader();
            
            return EnumerateReader(reader)
                .Select(RecipeDirector.ConstructAndGetRecipe)
                .ToList();
        }
        catch (Exception)
        {
            return new List<Recipe>();
        }
    }
    
    private static IEnumerable<DbDataReader> EnumerateReader(DbDataReader reader)
    {
        while (reader.Read())
        {
            yield return reader;
        }
    }

    public long Add(Recipe recipe)
    {
        try
        {
            using var connection = DatabaseManager.GetInstance().GetConnection();
            connection.Open();
            using var command = new NpgsqlCommand(AddRecipe, (NpgsqlConnection)connection);
            command.Parameters.AddWithValue("@Title", recipe.Title);
            command.Parameters.AddWithValue("@Description", recipe.Description);
            command.Parameters.AddWithValue("@Steps", recipe.Steps);
            
            var result = command.ExecuteScalar();
            return result != null ? Convert.ToInt64(result) : -1;
        }
        catch (Exception)
        {
            return -1;
        }
    }

    public bool Delete(string title)
    {
        try
        {
            using var connection = DatabaseManager.GetInstance().GetConnection();
            connection.Open();
            using var command = new NpgsqlCommand(DeleteByName, (NpgsqlConnection)connection);
            command.Parameters.AddWithValue("@Title", title);
            
            return command.ExecuteNonQuery() > 0;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public List<Recipe> Search(string searchWord)
    {
        var allRecipes = Load();
        return allRecipes
            .Where(r => 
                r.Title.Contains(searchWord, StringComparison.OrdinalIgnoreCase) ||
                r.Description.Contains(searchWord, StringComparison.OrdinalIgnoreCase) ||
                r.Steps.ToString().Contains(searchWord, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }


    public void Save()
    {
    }
}