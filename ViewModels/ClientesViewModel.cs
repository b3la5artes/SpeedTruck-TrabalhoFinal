
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SpeedTruck.Data;
using SpeedTruck.Models;
using System.Collections.ObjectModel;

namespace SpeedTruck.ViewModels;

public partial class ClientesViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    public ObservableCollection<Cliente> Clientes { get; } = new();

    [ObservableProperty]
    private string nome = "";

    [ObservableProperty]
    private string documento = "";

    [ObservableProperty]
    private string telefone = "";

    [ObservableProperty]
    private string email = "";

    [ObservableProperty]
    private string endereco = "";

    [ObservableProperty]
    private bool pessoaJuridica;

    [ObservableProperty]
    private bool ativo = true;

    [ObservableProperty]
    private string pesquisa = "";

    private int idEdicao;

    public ClientesViewModel(DatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    public async Task CarregarAsync()
    {
        Clientes.Clear();

        foreach (var cliente in await _db.ListarClientesAsync())
            Clientes.Add(cliente);
    }

    [RelayCommand]
    public async Task SalvarAsync()
    {
        if (string.IsNullOrWhiteSpace(Nome) ||
            string.IsNullOrWhiteSpace(Documento))
        {
            await Shell.Current.DisplayAlert(
                "Validação",
                "Nome e CPF/CNPJ são obrigatórios.",
                "OK");
            return;
        }

        if (Documento.Trim().Length < 11)
        {
            await Shell.Current.DisplayAlert(
                "Validação",
                "Informe um CPF ou CNPJ válido.",
                "OK");
            return;
        }

        var cliente = new Cliente
        {
            Id = idEdicao,
            Nome = Nome.Trim(),
            Documento = Documento.Trim(),
            Telefone = Telefone.Trim(),
            Email = Email.Trim(),
            Endereco = Endereco.Trim(),
            PessoaJuridica = PessoaJuridica,
            Ativo = Ativo
        };

        try
        {
            await _db.SalvarClienteAsync(cliente);
            Limpar();
            await CarregarAsync();

            await Shell.Current.DisplayAlert(
                "SpeedTruck",
                "Cliente salvo com sucesso!",
                "OK");
        }
        catch (SQLite.SQLiteException)
        {
            await Shell.Current.DisplayAlert(
                "Erro",
                "Este CPF/CNPJ já está cadastrado.",
                "OK");
        }
    }

    [RelayCommand]
    public void Editar(Cliente cliente)
    {
        idEdicao = cliente.Id;
        Nome = cliente.Nome;
        Documento = cliente.Documento;
        Telefone = cliente.Telefone;
        Email = cliente.Email;
        Endereco = cliente.Endereco;
        PessoaJuridica = cliente.PessoaJuridica;
        Ativo = cliente.Ativo;
    }

    [RelayCommand]
    public async Task ExcluirAsync(Cliente cliente)
    {
        bool confirmar = await Shell.Current.DisplayAlert(
            "Excluir cliente",
            $"Deseja excluir {cliente.Nome}?",
            "Sim",
            "Não");

        if (!confirmar)
            return;

        await _db.ExcluirClienteAsync(cliente);
        await CarregarAsync();
    }

    [RelayCommand]
    public async Task PesquisarAsync()
    {
        Clientes.Clear();

        foreach (var cliente in
            await _db.PesquisarClientesAsync(Pesquisa))
        {
            Clientes.Add(cliente);
        }
    }

    [RelayCommand]
    public void Limpar()
    {
        idEdicao = 0;
        Nome = "";
        Documento = "";
        Telefone = "";
        Email = "";
        Endereco = "";
        PessoaJuridica = false;
        Ativo = true;
    }
}
