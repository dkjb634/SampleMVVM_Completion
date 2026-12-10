using System.Windows.Controls;

namespace SampleMvvm.Views;

/// <summary>
/// Interaction logic for WordsGridView.xaml. All behaviour lives in
/// <see cref="ViewModels.WordsGridViewModel"/>; this view is pure presentation.
/// </summary>
public partial class WordsGridView : UserControl
{
    public WordsGridView()
    {
        InitializeComponent();
    }
    // here changes detect
}
