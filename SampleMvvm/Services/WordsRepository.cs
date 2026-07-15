using Microsoft.Data.Sqlite;
using SampleMvvm.Models;

namespace SampleMvvm.Services;

/// <summary>
/// Provides read/write access to the <c>Words</c> table. A single instance is
/// shared between the two view models so that changes made in one view (adding
/// a word in the grid) are observable by the other (the completion list) via
/// the <see cref="WordsChanged"/> event.
/// </summary>
public class WordsRepository
{
    private readonly DatabaseService _database;

    public WordsRepository(DatabaseService database)
    {
        _database = database;
    }

    /// <summary>Raised whenever the set of words changes (e.g. after an add or delete).</summary>
    public event EventHandler? WordsChanged;

    /// <summary>Returns every word ordered alphabetically.</summary>
    public IReadOnlyList<Word> GetAll()
    {
        var results = new List<Word>();

        using var connection = _database.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Text FROM Words ORDER BY Text COLLATE NOCASE;";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(new Word
            {
                Id = reader.GetInt64(0),
                Text = reader.GetString(1),
            });
        }

        return results;
    }

    /// <summary>Returns <c>true</c> if a word with the given text already exists (case-insensitive).</summary>
    public bool Exists(string text)
    {
        using var connection = _database.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT EXISTS(SELECT 1 FROM Words WHERE Text = $text COLLATE NOCASE);";
        command.Parameters.AddWithValue("$text", text);
        return Convert.ToInt64(command.ExecuteScalar()) == 1;
    }

    /// <summary>
    /// Adds a new word. Returns the created <see cref="Word"/>, or <c>null</c> if the
    /// text was blank or already present. Raises <see cref="WordsChanged"/> on success.
    /// </summary>
    public Word? Add(string text)
    {
        text = text.Trim();
        if (text.Length == 0 || Exists(text))
            return null;

        using var connection = _database.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO Words (Text) VALUES ($text); SELECT last_insert_rowid();";
        command.Parameters.AddWithValue("$text", text);
        var id = Convert.ToInt64(command.ExecuteScalar());

        var word = new Word { Id = id, Text = text };
        WordsChanged?.Invoke(this, EventArgs.Empty);
        return word;
    }

    /// <summary>Deletes the word with the given id. Raises <see cref="WordsChanged"/> when a row was removed.</summary>
    public bool Delete(long id)
    {
        using var connection = _database.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Words WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        var affected = command.ExecuteNonQuery();

        if (affected > 0)
        {
            WordsChanged?.Invoke(this, EventArgs.Empty);
            return true;
        }

        return false;
    }
}
