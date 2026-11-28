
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

        var inicio = new FlyoutItem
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
        };

        var abas = new TabBar
        {
            Route = "operacoes",
            Items =
            {
                new Tab
                {
                    Title = "Clientes",
                    Icon = "people.png",
                    Items =
                    {
                        new ShellContent
                        {
                            Content = clientes
                        }
                    }
                },

                new Tab
                {
                    Title = "Veículos",
                    Icon = "truck.png",
                    Items =
                    {
                        new ShellContent
                        {
                            Content = veiculos
                        }
                    }
                },

                new Tab
                {
                    Title = "Fretes",
                    Icon = "freight.png",
                    Items =
                    {
                        new ShellContent
                        {
                            Content = fretes
                        }
                    }
                }
            }
        };

        Items.Add(inicio);
        Items.Add(abas);
    }
}
