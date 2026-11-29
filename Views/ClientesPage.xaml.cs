
using SpeedTruck.Models;
using SpeedTruck.ViewModels;

namespace SpeedTruck.Views;

public partial class ClientesPage : ContentPage
{
    private readonly ClientesViewModel _vm;
    private bool formatando;

    public ClientesPage(ClientesViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    private void Documento_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (formatando || sender is not Entry entry)
            return;

        string valor = ApenasDigitos(entry.Text);
        valor = valor.Length <= 11
            ? FormatarCpf(valor)
            : FormatarCnpj(valor);

        DefinirTexto(entry, valor);
    }

    private void Telefone_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (formatando || sender is not Entry entry)
            return;

        string valor = ApenasDigitos(entry.Text);
        DefinirTexto(entry, FormatarTelefone(valor));
    }

    private async void Cep_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (formatando || sender is not Entry entry)
            return;

        string valor = ApenasDigitos(entry.Text);
        DefinirTexto(entry, valor.Length > 5
            ? $"{valor[..5]}-{valor[5..] }"
            : valor);

        if (valor.Length == 8)
            await _vm.BuscarCepAsync();
    }

    private void DefinirTexto(Entry entry, string valor)
    {
        if (entry.Text == valor)
            return;

        formatando = true;
        entry.Text = valor;
        formatando = false;
    }

    private static string ApenasDigitos(string? valor)
        => new((valor ?? "").Where(char.IsDigit).ToArray());

    private static string FormatarCpf(string valor)
    {
        if (valor.Length > 9)
            valor = valor[..9] + valor[9..Math.Min(11, valor.Length)];
        if (valor.Length > 6)
            valor = valor.Insert(6, ".");
        if (valor.Length > 3)
            valor = valor.Insert(3, ".");
        if (valor.Length > 11)
            valor = valor.Insert(11, "-");
        return valor;
    }

    private static string FormatarCnpj(string valor)
    {
        if (valor.Length > 14)
            valor = valor[..14];
        if (valor.Length > 12)
            valor = valor.Insert(12, "-");
        if (valor.Length > 8)
            valor = valor.Insert(8, "/");
        if (valor.Length > 5)
            valor = valor.Insert(5, ".");
        if (valor.Length > 2)
            valor = valor.Insert(2, ".");
        return valor;
    }

    private static string FormatarTelefone(string valor)
    {
        if (valor.Length > 11)
            valor = valor[..11];
        if (valor.Length > 7)
            valor = $"({valor[..2]}) {valor[2..7]}-{valor[7..]}";
        else if (valor.Length > 2)
            valor = $"({valor[..2]}) {valor[2..]}";
        return valor;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.CarregarAsync();
    }

    private async void Pesquisa_TextChanged(
        object? sender, TextChangedEventArgs e)
    {
        await _vm.PesquisarAsync();
    }

    private void Editar_Clicked(
        object? sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter is Cliente cliente)
            _vm.EditarCommand.Execute(cliente);
    }

    private async void Excluir_Clicked(
        object? sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter is Cliente cliente)
            await _vm.ExcluirCommand.ExecuteAsync(cliente);
    }

    private void PessoaFisica_Changed(
        object? sender, CheckedChangedEventArgs e)
    {
        if (e.Value)
        {
            _vm.PessoaJuridica = false;
            _vm.PessoaFisica = true;
        }
    }

    private void PessoaJuridica_Changed(
        object? sender, CheckedChangedEventArgs e)
    {
        if (e.Value)
        {
            _vm.PessoaFisica = false;
            _vm.PessoaJuridica = true;
        }
    }
}
