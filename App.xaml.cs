using SpeedTruck.Data;

namespace SpeedTruck;

public partial class App : Application
{
    private readonly DatabaseService _database;
    private readonly AppShell _shell;

    public App(DatabaseService database, AppShell shell)
    {
        InitializeComponent();

        _database = database;
        _shell = shell;
    }

    protected override Window CreateWindow(
        IActivationState? activationState)
    {
        var loadingPage = new ContentPage
        {
            BackgroundColor = Color.FromArgb("#101D32"),
            Content = new ActivityIndicator
            {
                IsRunning = true,
                Color = Color.FromArgb("#F59E0B"),
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            }
        };

        var window = new Window(loadingPage);

        _ = InicializarAsync(window);

        return window;
    }

    private async Task InicializarAsync(Window window)
    {
        try
        {
            await _database.InicializarAsync();
            window.Page = _shell;
        }
        catch (Exception ex)
        {
            window.Page = new ContentPage
            {
                Content = new Label
                {
                    Text = $"Erro ao inicializar banco: {ex.Message}",
                    Padding = 20
                }
            };
        }
    }
}