using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SampleMvvm.ViewModels;

namespace SampleMvvm.Views;

/// <summary>
/// Interaction logic for CompletionView.xaml.
///
/// The view model owns all state (search text, suggestions, popup visibility);
/// this code-behind only handles the keyboard/mouse gestures that drive a
/// completion popup — a purely presentational concern that has no clean
/// declarative equivalent in XAML.
/// </summary>
public partial class CompletionView : UserControl
{
    public CompletionView()
    {
        InitializeComponent();
    }

    private CompletionViewModel? ViewModel => DataContext as CompletionViewModel;

    private void InputTextBox_OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        var vm = ViewModel;
        if (vm is null)
            return;

        switch (e.Key)
        {
            case Key.Down when vm.IsPopupOpen && SuggestionsList.Items.Count > 0:
                // Move focus into the suggestion list, highlighting the first item.
                SuggestionsList.SelectedIndex = 0;
                var container = SuggestionsList.ItemContainerGenerator.ContainerFromIndex(0) as ListBoxItem;
                container?.Focus();
                e.Handled = true;
                break;

            case Key.Enter when vm.IsPopupOpen && SuggestionsList.Items.Count > 0:
                // Accept the highlighted suggestion, or the first one if none highlighted.
                var suggestion = vm.SelectedSuggestion ?? (string)SuggestionsList.Items[0]!;
                vm.CommitSuggestion(suggestion);
                MoveCaretToEnd();
                e.Handled = true;
                break;

            case Key.Escape when vm.IsPopupOpen:
                vm.IsPopupOpen = false;
                e.Handled = true;
                break;
        }
    }

    private void SuggestionsList_OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        var vm = ViewModel;
        if (vm is null)
            return;

        switch (e.Key)
        {
            case Key.Enter:
            case Key.Tab:
                CommitSelection();
                e.Handled = true;
                break;

            case Key.Escape:
                vm.IsPopupOpen = false;
                InputTextBox.Focus();
                e.Handled = true;
                break;

            case Key.Up when SuggestionsList.SelectedIndex <= 0:
                // At the top of the list — jump back to the text box.
                InputTextBox.Focus();
                MoveCaretToEnd();
                e.Handled = true;
                break;
        }
    }

    private void SuggestionsList_OnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        // A click lands on the inner item; commit whatever is now selected.
        if (SuggestionsList.SelectedItem is not null)
        {
            CommitSelection();
            e.Handled = true;
        }
    }

    private void CommitSelection()
    {
        var vm = ViewModel;
        if (vm is null || SuggestionsList.SelectedItem is not string suggestion)
            return;

        vm.CommitSuggestion(suggestion);
        InputTextBox.Focus();
        MoveCaretToEnd();
    }

    private void MoveCaretToEnd() => InputTextBox.CaretIndex = InputTextBox.Text.Length;
}
