using System.Windows;
using SampleMvvm.Services;
using SampleMvvm.ViewModels;

namespace SampleMvvm;

/// <summary>
/// Interaction logic for App.xaml. Acts as the composition root: it builds the
/// object graph by hand (database → repository → view models → window) and wires
/// the single shared <see cref="WordsRepository"/> into both view models so a word
/// added in the grid is immediately reflected in the completion list.sss
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var database = new DatabaseService();
        database.Initialize();

        var repository = new WordsRepository(database);

        var mainViewModel = new MainViewModel(
            new CompletionViewModel(repository),
            new WordsGridViewModel(repository));

        var window = new MainWindow { DataContext = mainViewModel };
        window.Show();
    }
}
