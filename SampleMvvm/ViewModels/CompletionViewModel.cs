using System.Collections.ObjectModel;
using System.Windows;
using SampleMvvm.Mvvm;
using SampleMvvm.Services;

namespace SampleMvvm.ViewModels;

/// <summary>
/// Drives the auto-completion text box. Holds the full word list (loaded from the
/// repository) and exposes a filtered <see cref="Suggestions"/> collection that the
/// popup binds to. Reloads automatically when words change elsewhere in the app.
/// </summary>
public class CompletionViewModel : ViewModelBase
{
    private readonly WordsRepository _repository;
    private List<string> _allWords = [];

    private string _searchText = string.Empty;
    private bool _isPopupOpen;
    private string? _selectedSuggestion;

    public CompletionViewModel(WordsRepository repository)
    {
        _repository = repository;
        _repository.WordsChanged += OnWordsChanged;
        Reload();
    }

    /// <summary>Suggestions currently shown in the popup.</summary>
    public ObservableCollection<string> Suggestions { get; } = [];

    /// <summary>Text bound to the completion text box.</summary>
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                UpdateSuggestions();
        }
    }

    /// <summary>Whether the completion popup is visible.</summary>
    public bool IsPopupOpen
    {
        get => _isPopupOpen;
        set => SetProperty(ref _isPopupOpen, value);
    }

    /// <summary>The suggestion highlighted in the popup list.</summary>
    public string? SelectedSuggestion
    {
        get => _selectedSuggestion;
        set => SetProperty(ref _selectedSuggestion, value);
    }

    /// <summary>Number of words known to the completion source (handy for the UI header).</summary>
    public int WordCount => _allWords.Count;

    /// <summary>Accepts <paramref name="suggestion"/> as the current text and closes the popup.</summary>
    public void CommitSuggestion(string suggestion)
    {
        // Set the backing field directly so we don't re-open the popup while committing.
        _searchText = suggestion;
        OnPropertyChanged(nameof(SearchText));
        IsPopupOpen = false;
    }

    private void OnWordsChanged(object? sender, EventArgs e)
    {
        // The repository may raise this from any thread; marshal to the UI thread
        // so collection updates and bindings are safe.
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher is not null && !dispatcher.CheckAccess())
            dispatcher.Invoke(Reload);
        else
            Reload();
    }

    private void Reload()
    {
        _allWords = _repository.GetAll().Select(w => w.Text).ToList();
        OnPropertyChanged(nameof(WordCount));
        UpdateSuggestions();
    }

    private void UpdateSuggestions()
    {
        Suggestions.Clear();

        var query = SearchText.Trim();
        if (query.Length == 0)
        {
            IsPopupOpen = false;
            return;
        }

        var matches = _allWords
            .Where(w => w.StartsWith(query, StringComparison.OrdinalIgnoreCase))
            .Where(w => !string.Equals(w, query, StringComparison.OrdinalIgnoreCase))
            .Take(10);

        foreach (var match in matches)
            Suggestions.Add(match);

        IsPopupOpen = Suggestions.Count > 0;
    }
}
