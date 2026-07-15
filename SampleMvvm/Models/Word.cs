namespace SampleMvvm.Models;

/// <summary>
/// A single row in the <c>Words</c> table.
/// </summary>
public class Word
{
    public long Id { get; set; }

    public string Text { get; set; } = string.Empty;
}
