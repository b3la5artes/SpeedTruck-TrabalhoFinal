using SpeedTruck.Views;

namespace SpeedTruck;

public partial class AppShell : Shell
{
    public AppShell(
        DashboardPage dashboard,
        ClientesPage clientes,
        VeiculosPage veiculos,
        FretesPage fretes)
    {
        InitializeComponent();

        Items.Add(new FlyoutItem
        {
            Title = "Início",
            Route = "inicio",
            Items =
            {
                new ShellContent
                {
                    Title = "Dashboard",
                    Content = dashboard
                }
            }
        });

        Items.Add(new FlyoutItem
        {
            Title = "Clientes",
            Route = "clientes",
            Items =
            {
                new ShellContent
                {
                    Title = "Clientes",
                    Content = clientes
                }
            }
        });

        Items.Add(new FlyoutItem
        {
            Title = "Veículos",
            Route = "veiculos",
            Items =
            {
                new ShellContent
                {
                    Title = "Veículos",
                    Content = veiculos
                }
            }
        });

        Items.Add(new FlyoutItem
        {
            Title = "Fretes",
            Route = "fretes",
            Items =
            {
                new ShellContent
                {
                    Title = "Fretes",
                    Content = fretes
                }
            }
        });
    }
}