using System.Windows;

namespace SampleMvvm;

/// <summary>
/// Interaction logic for MainWindow.xaml. The window is a thin shell; its
/// <c>DataContext</c> (a <see cref="ViewModels.MainViewModel"/>) is supplied by
/// the composition root in <c>App.xaml.cs</c>.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
}
