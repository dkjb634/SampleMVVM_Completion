using System.Windows.Input;
using SampleMvvm.Mvvm;

namespace SampleMvvm.ViewModels;

/// <summary>
/// The shell view model. Owns the child view models and exposes navigation
/// commands. The active view model is surfaced through <see cref="CurrentViewModel"/>,
/// which the main window renders using type-based <c>DataTemplate</c>s.
/// </summary>
public class MainViewModel : ViewModelBase
{
    private ViewModelBase _currentViewModel;

    public MainViewModel(CompletionViewModel completionViewModel, WordsGridViewModel wordsGridViewModel)
    {
        CompletionViewModel = completionViewModel;
        WordsGridViewModel = wordsGridViewModel;

        _currentViewModel = completionViewModel;

        ShowCompletionCommand = new RelayCommand(_ => CurrentViewModel = CompletionViewModel);
        ShowWordsGridCommand = new RelayCommand(_ => CurrentViewModel = WordsGridViewModel);
    }

    public CompletionViewModel CompletionViewModel { get; }

    public WordsGridViewModel WordsGridViewModel { get; }

    /// <summary>The view model currently displayed in the content area.</summary>
    public ViewModelBase CurrentViewModel
    {
        get => _currentViewModel;
        set
        {
            if (SetProperty(ref _currentViewModel, value))
            {
                OnPropertyChanged(nameof(IsCompletionActive));
                OnPropertyChanged(nameof(IsWordsGridActive));
            }
        }
    }

    public bool IsCompletionActive => ReferenceEquals(CurrentViewModel, CompletionViewModel);

    public bool IsWordsGridActive => ReferenceEquals(CurrentViewModel, WordsGridViewModel);

    public ICommand ShowCompletionCommand { get; }

    public ICommand ShowWordsGridCommand { get; }
}
