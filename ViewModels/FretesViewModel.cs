
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SpeedTruck.Data;
using SpeedTruck.Models;
using System.Collections.ObjectModel;

namespace SpeedTruck.ViewModels;

public partial class FretesViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    public ObservableCollection<Frete> Fretes { get; } = new();

    public ObservableCollection<Cliente> Clientes { get; } = new();

    public ObservableCollection<Veiculo> Veiculos { get; } = new();

    [ObservableProperty]
    private int clienteId;

    [ObservableProperty]
    private int veiculoId;

    [ObservableProperty]
    private string origem = "";

    [ObservableProperty]
    private string destino = "";

    [ObservableProperty]
    private string descricaoCarga = "";

    [ObservableProperty]
    private string peso = "";

    [ObservableProperty]
    private string distancia = "";

    [ObservableProperty]
    private string valor = "";

    [ObservableProperty]
    private string status = "Pendente";

    [ObservableProperty]
    private string formaPagamento = "Faturamento";

    [ObservableProperty]
    private bool agendado;

    [ObservableProperty]
    private DateTime dataAgendamento = DateTime.Today;

    [ObservableProperty]
    private string pesquisa = "";

    private int idEdicao;

    public FretesViewModel(DatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    public async Task CarregarAsync()
    {
        Fretes.Clear();
        Clientes.Clear();
        Veiculos.Clear();

        foreach (var item in await _db.ListarFretesAsync())
            Fretes.Add(item);

        foreach (var item in await _db.ListarClientesAsync())
        {
            if (item.Ativo)
                Clientes.Add(item);
        }

        foreach (var item in await _db.ListarVeiculosAsync())
        {
            if (item.Ativo)
                Veiculos.Add(item);
        }
    }

    [RelayCommand]
    public async Task SalvarAsync()
    {
        if (ClienteId <= 0 || VeiculoId <= 0)
        {
            await Shell.Current.DisplayAlertAsync(
                "Validação",
                "Selecione um cliente e um veículo.",
                "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(Origem) ||
            string.IsNullOrWhiteSpace(Destino) ||
            string.IsNullOrWhiteSpace(DescricaoCarga))
        {
            await Shell.Current.DisplayAlertAsync(
                "Validação",
                "Preencha origem, destino e carga.",
                "OK");
            return;
        }

        if (!double.TryParse(Peso, out double kg) || kg <= 0 ||
            !double.TryParse(Distancia, out double km) || km <= 0 ||
            !decimal.TryParse(Valor, out decimal preco) || preco <= 0)
        {
            await Shell.Current.DisplayAlertAsync(
                "Validação",
                "Confira peso, distância e valor.",
                "OK");
            return;
        }

        var veiculo = Veiculos.FirstOrDefault(
            x => x.Id == VeiculoId);

        if (veiculo == null || kg > veiculo.CapacidadeKg)
        {
            await Shell.Current.DisplayAlertAsync(
                "Validação",
                "O peso excede a capacidade do veículo.",
                "OK");
            return;
        }

        var frete = new Frete
        {
            Id = idEdicao,
            ClienteId = ClienteId,
            VeiculoId = VeiculoId,
            Origem = Origem.Trim(),
            Destino = Destino.Trim(),
            DescricaoCarga = DescricaoCarga.Trim(),
            PesoKg = kg,
            DistanciaKm = km,
            Valor = preco,
            Status = Status,
            DataAgendamento = DataAgendamento,
            FreteAgendado = Agendado,
            FormaPagamento = FormaPagamento,
            EntregaConcluida = Status == "Entregue"
        };

        await _db.SalvarFreteAsync(frete);

        Limpar();
        await CarregarAsync();

        await Shell.Current.DisplayAlertAsync(
            "SpeedTruck",
            "Frete salvo com sucesso!",
            "OK");
    }

    [RelayCommand]
    public void Editar(Frete frete)
    {
        idEdicao = frete.Id;
        ClienteId = frete.ClienteId;
        VeiculoId = frete.VeiculoId;
        Origem = frete.Origem;
        Destino = frete.Destino;
        DescricaoCarga = frete.DescricaoCarga;
        Peso = frete.PesoKg.ToString();
        Distancia = frete.DistanciaKm.ToString();
        Valor = frete.Valor.ToString();
        Status = frete.Status;
        DataAgendamento = frete.DataAgendamento;
        Agendado = frete.FreteAgendado;
        FormaPagamento = frete.FormaPagamento;
    }

    [RelayCommand]
    public async Task ExcluirAsync(Frete frete)
    {
        bool confirmar = await Shell.Current.DisplayAlertAsync(
            "Excluir frete",
            "Deseja realmente excluir este frete?",
            "Sim",
            "Não");

        if (!confirmar)
            return;

        await _db.ExcluirFreteAsync(frete);
        await CarregarAsync();
    }

    [RelayCommand]
    public async Task PesquisarAsync()
    {
        Fretes.Clear();

        foreach (var item in
            await _db.PesquisarFretesAsync(Pesquisa))
        {
            Fretes.Add(item);
        }
    }

    [RelayCommand]
    public void Limpar()
    {
        idEdicao = 0;
        ClienteId = 0;
        VeiculoId = 0;
        Origem = "";
        Destino = "";
        DescricaoCarga = "";
        Peso = "";
        Distancia = "";
        Valor = "";
        Status = "Pendente";
        FormaPagamento = "Faturamento";
        Agendado = false;
        DataAgendamento = DateTime.Today;
    }
}
