
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SpeedTruck.Data;
using SpeedTruck.Models;
using System.Collections.ObjectModel;

namespace SpeedTruck.ViewModels;

public partial class VeiculosViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    public ObservableCollection<Veiculo> Veiculos { get; } = new();

    public ObservableCollection<string> Marcas { get; } = new()
    {
        "Chevrolet",
        "Fiat",
        "Ford",
        "Iveco",
        "Mercedes-Benz",
        "Scania",
        "Volkswagen",
        "Volvo"
    };

    public ObservableCollection<string> Modelos { get; } = new();

    [ObservableProperty]
    private string placa = "";

    [ObservableProperty]
    private string marca = "";

    [ObservableProperty]
    private string modelo = "";

    [ObservableProperty]
    private string tipo = "Van";

    [ObservableProperty]
    private string capacidade = "";

    [ObservableProperty]
    private string renavam = "";

    [ObservableProperty]
    private DateTime vencimento = DateTime.Today.AddYears(1);

    [ObservableProperty]
    private bool ativo = true;

    [ObservableProperty]
    private string pesquisa = "";

    private int idEdicao;

    public VeiculosViewModel(DatabaseService db)
    {
        _db = db;
        SelecionarMarca(Marcas[0]);
    }

    public void SelecionarMarca(string? novaMarca)
    {
        Marca = novaMarca ?? "";
        Modelos.Clear();

        foreach (var modelo in ObterModelos(Marca))
            Modelos.Add(modelo);

        if (!Modelos.Contains(Modelo))
            Modelo = "";
    }

    private static IEnumerable<string> ObterModelos(string marca)
        => marca switch
        {
            "Chevrolet" => ["S10", "Montana", "Spin", "Master"] ,
            "Fiat" => ["Ducato", "Strada", "Toro", "Fiorino"],
            "Ford" => ["Transit", "Ranger", "Cargo"],
            "Iveco" => ["Daily", "Tector", "Hi-Way"],
            "Mercedes-Benz" => ["Sprinter", "Accelo", "Atego", "Actros"],
            "Scania" => ["P 250", "G 370", "R 450"],
            "Volkswagen" => ["Delivery", "Constellation", "Meteor"],
            "Volvo" => ["VM", "FH", "FMX"],
            _ => []
        };

    [RelayCommand]
    public async Task CarregarAsync()
    {
        Veiculos.Clear();

        foreach (var item in await _db.ListarVeiculosAsync())
            Veiculos.Add(item);
    }

    [RelayCommand]
    public async Task SalvarAsync()
    {
        if (string.IsNullOrWhiteSpace(Placa) ||
            string.IsNullOrWhiteSpace(Modelo))
        {
            await Shell.Current.DisplayAlertAsync(
                "Validação",
                "Informe placa e modelo.",
                "OK");
            return;
        }

        if (!double.TryParse(Capacidade, out double kg) || kg <= 0)
        {
            await Shell.Current.DisplayAlertAsync(
                "Validação",
                "Informe uma capacidade válida.",
                "OK");
            return;
        }

        if (Vencimento.Date < DateTime.Today)
        {
            await Shell.Current.DisplayAlertAsync(
                "Validação",
                "O vencimento não pode estar no passado.",
                "OK");
            return;
        }

        var veiculo = new Veiculo
        {
            Id = idEdicao,
            Placa = Placa.Trim().ToUpperInvariant(),
            Marca = Marca,
            Modelo = Modelo.Trim(),
            Tipo = Tipo,
            CapacidadeKg = kg,
            Renavam = Renavam.Trim(),
            VencimentoDocumento = Vencimento,
            Ativo = Ativo
        };

        try
        {
            await _db.SalvarVeiculoAsync(veiculo);
            Limpar();
            await CarregarAsync();

            await Shell.Current.DisplayAlertAsync(
                "SpeedTruck",
                "Veículo salvo com sucesso!",
                "OK");
        }
        catch (SQLite.SQLiteException)
        {
            await Shell.Current.DisplayAlertAsync(
                "Erro",
                "Esta placa já está cadastrada.",
                "OK");
        }
    }

    [RelayCommand]
    public void Editar(Veiculo veiculo)
    {
        idEdicao = veiculo.Id;
        Placa = veiculo.Placa;
        SelecionarMarca(veiculo.Marca);
        Modelo = veiculo.Modelo;
        Tipo = veiculo.Tipo;
        Capacidade = veiculo.CapacidadeKg.ToString();
        Renavam = veiculo.Renavam;
        Vencimento = veiculo.VencimentoDocumento;
        Ativo = veiculo.Ativo;
    }

    [RelayCommand]
    public async Task ExcluirAsync(Veiculo veiculo)
    {
        bool confirmar = await Shell.Current.DisplayAlertAsync(
            "Excluir veículo",
            $"Deseja excluir o veículo {veiculo.Placa}?",
            "Sim",
            "Não");

        if (!confirmar)
            return;

        await _db.ExcluirVeiculoAsync(veiculo);
        await CarregarAsync();
    }

    [RelayCommand]
    public async Task PesquisarAsync()
    {
        Veiculos.Clear();

        foreach (var item in
            await _db.PesquisarVeiculosAsync(Pesquisa))
        {
            Veiculos.Add(item);
        }
    }

    [RelayCommand]
    public void Limpar()
    {
        idEdicao = 0;
        Placa = "";
        SelecionarMarca(Marcas[0]);
        Modelo = "";
        Tipo = "Van";
        Capacidade = "";
        Renavam = "";
        Vencimento = DateTime.Today.AddYears(1);
        Ativo = true;
    }
}
