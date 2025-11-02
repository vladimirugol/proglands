using System.Data.Common;
using lab1;

namespace lab1.database.query;

public class RecipeDirector
{
    public static Recipe ConstructAndGetRecipe(DbDataReader reader)
    {
        return new Recipe(
            reader.GetString(reader.GetOrdinal("title")),
            reader.GetString(reader.GetOrdinal("description")),
            reader.GetInt32(reader.GetOrdinal("steps"))
        )
        {
            Id = reader.GetInt64(reader.GetOrdinal("id"))
        };
    }
}

