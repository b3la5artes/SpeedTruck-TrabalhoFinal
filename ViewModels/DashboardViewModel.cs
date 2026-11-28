
using CommunityToolkit.Mvvm.ComponentModel;
using SpeedTruck.Data;

namespace SpeedTruck.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    [ObservableProperty]
    private int totalClientes;

    [ObservableProperty]
    private int totalVeiculos;

    [ObservableProperty]
    private int totalFretes;

    [ObservableProperty]
    private int fretesConcluidos;

    [ObservableProperty]
    private decimal faturamento;

    public DashboardViewModel(DatabaseService db)
    {
        _db = db;
    }

    public async Task CarregarAsync()
    {
        TotalClientes = await _db.TotalClientesAsync();
        TotalVeiculos = await _db.TotalVeiculosAsync();
        TotalFretes = await _db.TotalFretesAsync();
        FretesConcluidos = await _db.FretesConcluidosAsync();
        Faturamento = await _db.FaturamentoAsync();
    }
}
