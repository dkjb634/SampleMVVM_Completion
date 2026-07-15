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
    private bool _isReverseNavigation;
    
    public CompletionViewModel CompletionViewModel { get; }
    public WordsGridViewModel WordsGridViewModel { get; }
    
    public ICommand ShowCompletionCommand { get; }
    public ICommand ShowWordsGridCommand { get; }

    public MainViewModel(CompletionViewModel completionViewModel, WordsGridViewModel wordsGridViewModel)
    {
        CompletionViewModel = completionViewModel;
        WordsGridViewModel = wordsGridViewModel;

        _currentViewModel = completionViewModel;

        ShowCompletionCommand = new RelayCommand(_ => NavigateTo(CompletionViewModel));
        ShowWordsGridCommand = new RelayCommand(_ => NavigateTo(WordsGridViewModel));
    }

    /// <summary>
    /// The ordered list of navigable view models. Position in this list determines
    /// the slide direction: moving to a later entry slides forward, earlier slides back.
    /// </summary>
    private ViewModelBase[] NavigationOrder => [CompletionViewModel, WordsGridViewModel];

    /// <summary>
    /// <c>true</c> when the last navigation moved to an earlier view (back), which the
    /// slide-transition control uses to reverse the animation direction.
    /// </summary>
    public bool IsReverseNavigation
    {
        get => _isReverseNavigation;
        private set => SetProperty(ref _isReverseNavigation, value);
    }

    private void NavigateTo(ViewModelBase target)
    {
        if (ReferenceEquals(target, CurrentViewModel))
            return;

        // Decide the slide direction before swapping content so the control reads
        // the correct value when its Content binding updates.
        IsReverseNavigation =
            Array.IndexOf(NavigationOrder, target) < Array.IndexOf(NavigationOrder, CurrentViewModel);

        CurrentViewModel = target;
    }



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
}
