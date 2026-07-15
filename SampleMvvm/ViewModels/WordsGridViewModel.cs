using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using SampleMvvm.Models;
using SampleMvvm.Mvvm;
using SampleMvvm.Services;

namespace SampleMvvm.ViewModels;

/// <summary>
/// Drives the DataGrid view. Loads all rows of the <c>Words</c> table and lets
/// the user add new words (and delete existing ones). Any change is persisted
/// via the shared repository, whose <c>WordsChanged</c> event keeps the
/// completion list in the other view in sync.
/// </summary>
public class WordsGridViewModel : ViewModelBase
{
    private readonly WordsRepository _repository;

    private string _newWord = string.Empty;
    private string? _statusMessage;
    private Word? _selectedWord;

    public WordsGridViewModel(WordsRepository repository)
    {
        _repository = repository;
        _repository.WordsChanged += OnWordsChanged;

        AddCommand = new RelayCommand(_ => AddWord(), _ => CanAddWord());
        DeleteCommand = new RelayCommand(_ => DeleteSelected(), _ => SelectedWord is not null);

        Reload();
    }

    /// <summary>Rows shown in the grid.</summary>
    public ObservableCollection<Word> Words { get; } = [];

    /// <summary>Text of the word to be added.</summary>
    public string NewWord
    {
        get => _newWord;
        set
        {
            if (SetProperty(ref _newWord, value))
                RelayCommand.RaiseCanExecuteChanged();
        }
    }

    /// <summary>The row currently selected in the grid.</summary>
    public Word? SelectedWord
    {
        get => _selectedWord;
        set => SetProperty(ref _selectedWord, value);
    }

    /// <summary>Feedback shown to the user after an add/delete attempt.</summary>
    public string? StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public ICommand AddCommand { get; }

    public ICommand DeleteCommand { get; }

    private bool CanAddWord() => !string.IsNullOrWhiteSpace(NewWord);

    private void AddWord()
    {
        var text = NewWord.Trim();
        var added = _repository.Add(text);

        if (added is null)
        {
            StatusMessage = $"'{text}' is empty or already exists.";
            return;
        }

        StatusMessage = $"Added '{added.Text}'.";
        NewWord = string.Empty;
        // The list is refreshed through the WordsChanged event handler.
    }

    private void DeleteSelected()
    {
        if (SelectedWord is null)
            return;

        var text = SelectedWord.Text;
        if (_repository.Delete(SelectedWord.Id))
            StatusMessage = $"Deleted '{text}'.";
    }

    private void OnWordsChanged(object? sender, EventArgs e)
    {
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher is not null && !dispatcher.CheckAccess())
            dispatcher.Invoke(Reload);
        else
            Reload();
    }

    private void Reload()
    {
        Words.Clear();
        foreach (var word in _repository.GetAll())
            Words.Add(word);
    }
}
