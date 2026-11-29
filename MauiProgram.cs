git status
git add .
git status
git commit -m "Corrige avisos e requisitos da aplicação"
git push origin master
using SpeedTruck.Data;
using SpeedTruck.ViewModels;
using SpeedTruck.Views;

namespace SpeedTruck;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>();

        // Banco de dados
        builder.Services.AddSingleton<DatabaseService>();

        // ViewModels
        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<ClientesViewModel>();
        builder.Services.AddTransient<VeiculosViewModel>();
        builder.Services.AddTransient<FretesViewModel>();

        // Views
        builder.Services.AddSingleton<DashboardPage>();
        builder.Services.AddSingleton<ClientesPage>();
        builder.Services.AddSingleton<VeiculosPage>();
        builder.Services.AddSingleton<FretesPage>();

        // Navegação
        builder.Services.AddSingleton<AppShell>();

        return builder.Build();
    }
}
