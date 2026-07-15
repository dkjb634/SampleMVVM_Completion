using System.IO;
using Microsoft.Data.Sqlite;

namespace SampleMvvm.Services;

/// <summary>
/// Owns the SQLite connection string and is responsible for creating the
/// database file and schema on first run. A single instance is shared across
/// the application (see the composition root in <c>App.xaml.cs</c>).
/// </summary>
public class DatabaseService
{
    private readonly string _connectionString;

    /// <summary>
    /// Creates a database service backed by <paramref name="databasePath"/>.
    /// When no path is supplied, a <c>words.db</c> file next to the executable is used.
    /// </summary>
    public DatabaseService(string? databasePath = null)
    {
        databasePath ??= Path.Combine(AppContext.BaseDirectory, "words.db");

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
        }.ToString();
    }

    /// <summary>Opens a new connection to the database. Callers own disposal.</summary>
    public SqliteConnection CreateConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    /// <summary>
    /// Ensures the database file and <c>Words</c> table exist, and seeds a few
    /// sample words the very first time the table is created.
    /// </summary>
    public void Initialize()
    {
        using var connection = CreateConnection();

        using (var command = connection.CreateCommand())
        {
            command.CommandText =
                """
                CREATE TABLE IF NOT EXISTS Words (
                    Id   INTEGER PRIMARY KEY AUTOINCREMENT,
                    Text TEXT NOT NULL UNIQUE COLLATE NOCASE
                );
                """;
            command.ExecuteNonQuery();
        }

        SeedIfEmpty(connection);
    }

    private static void SeedIfEmpty(SqliteConnection connection)
    {
        using var countCommand = connection.CreateCommand();
        countCommand.CommandText = "SELECT COUNT(*) FROM Words;";
        var count = Convert.ToInt64(countCommand.ExecuteScalar());
        if (count > 0)
            return;

        string[] seed =
        [
            "apple", "apricot", "banana", "blueberry", "cherry",
            "grape", "lemon", "mango", "orange", "peach",
        ];

        using var transaction = connection.BeginTransaction();
        using var insert = connection.CreateCommand();
        insert.CommandText = "INSERT INTO Words (Text) VALUES ($text);";
        var parameter = insert.CreateParameter();
        parameter.ParameterName = "$text";
        insert.Parameters.Add(parameter);

        foreach (var word in seed)
        {
            parameter.Value = word;
            insert.ExecuteNonQuery();
        }

        transaction.Commit();
    }
}
