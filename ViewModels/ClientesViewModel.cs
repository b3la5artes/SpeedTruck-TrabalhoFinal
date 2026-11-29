
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SpeedTruck.Data;
using SpeedTruck.Models;
using System.Collections.ObjectModel;
using System.Text.Json;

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
    private string cep = "";

    [ObservableProperty]
    private bool pessoaJuridica;

    [ObservableProperty]
    private bool pessoaFisica;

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
            await Shell.Current.DisplayAlertAsync(
                "Validação",
                "Nome e CPF/CNPJ são obrigatórios.",
                "OK");
            return;
        }

        string documento = ApenasDigitos(Documento);

        if (!DocumentoValido(documento))
        {
            await Shell.Current.DisplayAlertAsync(
                "Validação",
                "Informe um CPF ou CNPJ válido.",
                "OK");
            return;
        }

        var cliente = new Cliente
        {
            Id = idEdicao,
            Nome = Nome.Trim(),
            Documento = documento,
            Telefone = ApenasDigitos(Telefone),
            Email = Email.Trim(),
            Endereco = Endereco.Trim(),
            Cep = ApenasDigitos(Cep),
            PessoaJuridica = PessoaJuridica,
            Ativo = Ativo
        };

        try
        {
            await _db.SalvarClienteAsync(cliente);
            Limpar();
            await CarregarAsync();

            await Shell.Current.DisplayAlertAsync(
                "SpeedTruck",
                "Cliente salvo com sucesso!",
                "OK");
        }
        catch (SQLite.SQLiteException)
        {
            await Shell.Current.DisplayAlertAsync(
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
        Cep = cliente.Cep;
        PessoaJuridica = cliente.PessoaJuridica;
        Ativo = cliente.Ativo;
    }

    [RelayCommand]
    public async Task ExcluirAsync(Cliente cliente)
    {
        bool confirmar = await Shell.Current.DisplayAlertAsync(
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
        Cep = "";
        PessoaJuridica = false;
        PessoaFisica = false;
        Ativo = true;
    }

    public async Task BuscarCepAsync()
    {
        string cepNumerico = ApenasDigitos(Cep);

        if (cepNumerico.Length != 8)
            return;

        try
        {
            using var http = new HttpClient();
            string json = await http.GetStringAsync(
                $"https://viacep.com.br/ws/{cepNumerico}/json/");

            using JsonDocument documento = JsonDocument.Parse(json);

            if (documento.RootElement.TryGetProperty("erro", out _))
                return;

            string logradouro = TextoJson(documento, "logradouro");
            string bairro = TextoJson(documento, "bairro");
            string cidade = TextoJson(documento, "localidade");
            string estado = TextoJson(documento, "uf");

            Endereco = string.Join(", ", new[]
            {
                logradouro,
                bairro,
                cidade,
                estado
            }.Where(x => !string.IsNullOrWhiteSpace(x)));
        }
        catch (HttpRequestException)
        {
            // O endereço pode ser digitado manualmente se o serviço estiver indisponível.
        }
        catch (JsonException)
        {
            // Ignora respostas inválidas do serviço.
        }
    }

    private static string TextoJson(JsonDocument documento, string propriedade)
        => documento.RootElement.TryGetProperty(propriedade, out JsonElement valor)
            ? valor.GetString() ?? ""
            : "";

    private static string ApenasDigitos(string valor)
        => new(valor.Where(char.IsDigit).ToArray());

    private static bool DocumentoValido(string documento)
    {
        if (documento.Length is not (11 or 14) ||
            documento.Distinct().Count() == 1)
            return false;

        return documento.Length == 11
            ? ValidarCpf(documento)
            : ValidarCnpj(documento);
    }

    private static bool ValidarCpf(string cpf)
    {
        int primeiro = CalcularDigito(cpf[..9], 10);
        int segundo = CalcularDigito(cpf[..10], 11);
        return cpf[9] - '0' == primeiro && cpf[10] - '0' == segundo;
    }

    private static bool ValidarCnpj(string cnpj)
    {
        int primeiro = CalcularDigito(cnpj[..12], 5);
        int segundo = CalcularDigito(cnpj[..13], 6);
        return cnpj[12] - '0' == primeiro && cnpj[13] - '0' == segundo;
    }

    private static int CalcularDigito(string valor, int pesoInicial)
    {
        int soma = 0;
        int peso = pesoInicial;

        foreach (char caractere in valor)
        {
            soma += (caractere - '0') * peso--;
            if (peso == 1)
                peso = 9;
        }

        int resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
