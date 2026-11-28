
using SpeedTruck.Models;
using SpeedTruck.ViewModels;

namespace SpeedTruck.Views;

public partial class ClientesPage : ContentPage
{
    private readonly ClientesViewModel _vm;

    public ClientesPage(ClientesViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.CarregarAsync();
    }

    private async void Pesquisa_TextChanged(
        object sender, TextChangedEventArgs e)
    {
        await _vm.PesquisarAsync();
    }

    private void Editar_Clicked(
        object sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter is Cliente cliente)
            _vm.EditarCommand.Execute(cliente);
    }

    private async void Excluir_Clicked(
        object sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter is Cliente cliente)
            await _vm.ExcluirCommand.ExecuteAsync(cliente);
    }

    private void PessoaFisica_Changed(
        object sender, CheckedChangedEventArgs e)
    {
        if (e.Value)
            _vm.PessoaJuridica = false;
    }

    private void PessoaJuridica_Changed(
        object sender, CheckedChangedEventArgs e)
    {
        if (e.Value)
            _vm.PessoaJuridica = true;
    }
}
