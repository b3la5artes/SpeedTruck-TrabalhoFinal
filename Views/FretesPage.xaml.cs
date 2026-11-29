
using SpeedTruck.Models;
using SpeedTruck.ViewModels;

namespace SpeedTruck.Views;

public partial class FretesPage : ContentPage
{
    private readonly FretesViewModel _vm;

    public FretesPage(FretesViewModel vm)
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

    private void Cliente_Changed(
        object? sender, EventArgs e)
    {
        if (ClientePicker.SelectedItem is Cliente cliente)
            _vm.ClienteId = cliente.Id;
        else
            _vm.ClienteId = 0;
    }

    private void Veiculo_Changed(
        object? sender, EventArgs e)
    {
        if (VeiculoPicker.SelectedItem is Veiculo veiculo)
            _vm.VeiculoId = veiculo.Id;
        else
            _vm.VeiculoId = 0;
    }

    private async void Pesquisa_TextChanged(
        object? sender, TextChangedEventArgs e)
    {
        await _vm.PesquisarAsync();
    }

    private void Editar_Clicked(
        object? sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter is Frete frete)
        {
            _vm.EditarCommand.Execute(frete);

            ClientePicker.SelectedItem =
                _vm.Clientes.FirstOrDefault(x => x.Id == frete.ClienteId);

            VeiculoPicker.SelectedItem =
                _vm.Veiculos.FirstOrDefault(x => x.Id == frete.VeiculoId);
        }
    }

    private async void Excluir_Clicked(
        object? sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter is Frete frete)
            await _vm.ExcluirCommand.ExecuteAsync(frete);
    }

    private void Imediato_Changed(
        object? sender, CheckedChangedEventArgs e)
    {
        if (e.Value)
            _vm.Agendado = false;
    }

    private void Agendado_Changed(
        object? sender, CheckedChangedEventArgs e)
    {
        if (e.Value)
            _vm.Agendado = true;
    }
}
