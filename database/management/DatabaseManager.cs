using System.Data.Common;

public class DatabaseManager
{
    private static DatabaseManager? _instance;
    private readonly string _connectionString;

    private DatabaseManager()
    {
        var host = Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost";
        var port = Environment.GetEnvironmentVariable("DB_PORT") ?? "5432";
        var database = Environment.GetEnvironmentVariable("DB_NAME") ?? "cookbook";
        var username = Environment.GetEnvironmentVariable("DB_USER") ?? "postgres";
        var password = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "postgres";
        
        _connectionString = $"Host={host};Port={port};Database={database};Username={username};Password={password};Timeout=30;Command Timeout=30";
        
        WaitForDatabase();
    }
    
    private void WaitForDatabase()
    {
        var maxRetries = 30;
        var delayMs = 1000;
        
        Console.Write($"Connecting to PostgreSQL at {Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost"}:{Environment.GetEnvironmentVariable("DB_PORT") ?? "5432"}...");
        
        for (int i = 0; i < maxRetries; i++)
        {
            try
            {
                using var conn = new Npgsql.NpgsqlConnection(_connectionString);
                conn.Open();
                Console.WriteLine("Connected successfully!");
                return;
            }
            catch (Exception ex)
            {
                if (i < maxRetries - 1)
                {
                    Console.Write($"\rAttempt {i + 1}/{maxRetries}: Waiting for database... ({ex.Message})     ");
                    Thread.Sleep(delayMs);
                }
                else
                {
                    Console.WriteLine($"\nFailed to connect to database after {maxRetries} attempts: {ex.Message}");
                }
            }
        }
    }

    public static DatabaseManager GetInstance()
    {
        return _instance ??= new DatabaseManager();
    }
    
    public DbConnection GetConnection()
    {
        return new Npgsql.NpgsqlConnection(_connectionString);
    }
}