
using SpeedTruck.Data;

namespace SpeedTruck;

public partial class App : Application
{
    public App(DatabaseService database, AppShell shell)
    {
        InitializeComponent();

        MainPage = new ContentPage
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

        InicializarAsync(database, shell);
    }

    private async void InicializarAsync(
        DatabaseService database,
        AppShell shell)
    {
        try
        {
            await database.InicializarAsync();
            MainPage = shell;
        }
        catch (Exception ex)
        {
            MainPage = new ContentPage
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
