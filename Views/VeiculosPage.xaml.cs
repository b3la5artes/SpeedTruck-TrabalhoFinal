
using SpeedTruck.Models;
using SpeedTruck.ViewModels;

namespace SpeedTruck.Views;

public partial class VeiculosPage : ContentPage
{
    private readonly VeiculosViewModel _vm;

    public VeiculosPage(VeiculosViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    private void Marca_Changed(object? sender, EventArgs e)
    {
        if (sender is Picker picker)
            _vm.SelecionarMarca(picker.SelectedItem as string);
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
        if ((sender as Button)?.CommandParameter is Veiculo veiculo)
            _vm.EditarCommand.Execute(veiculo);
    }

    private async void Excluir_Clicked(
        object? sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter is Veiculo veiculo)
            await _vm.ExcluirCommand.ExecuteAsync(veiculo);
    }
}
