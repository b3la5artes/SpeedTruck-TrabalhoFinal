
using SQLite;
using SpeedTruck.Models;

namespace SpeedTruck.Data;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _db;
    private readonly Lazy<Task> _inicializacao;

    public DatabaseService()
    {
        string caminho = Path.Combine(
            FileSystem.AppDataDirectory,
            "speedtruck.db3");

        _db = new SQLiteAsyncConnection(caminho);
        _inicializacao = new Lazy<Task>(InicializarBancoAsync);
    }

    public Task InicializarAsync()
        => _inicializacao.Value;

    private async Task InicializarBancoAsync()
    {
        await _db.CreateTableAsync<Cliente>();
        await _db.CreateTableAsync<Veiculo>();
        await _db.CreateTableAsync<Frete>();

        try
        {
            await _db.ExecuteAsync(
                "ALTER TABLE Veiculos ADD COLUMN Marca TEXT NOT NULL DEFAULT ''");
        }
        catch (SQLiteException ex) when (
            ex.Message.Contains("duplicate column name", StringComparison.OrdinalIgnoreCase))
        {
            // A coluna já existe em bancos criados após esta atualização.
        }

        try
        {
            await _db.ExecuteAsync(
                "ALTER TABLE Clientes ADD COLUMN Cep TEXT NOT NULL DEFAULT ''");
        }
        catch (SQLiteException ex) when (
            ex.Message.Contains("duplicate column name", StringComparison.OrdinalIgnoreCase))
        {
            // A coluna já existe em bancos criados após esta atualização.
        }
    }

    // CLIENTES

    public async Task<List<Cliente>> ListarClientesAsync()
    {
        await InicializarAsync();

        return await _db.Table<Cliente>()
            .OrderBy(x => x.Nome)
            .ToListAsync();
    }

    public async Task<List<Cliente>> PesquisarClientesAsync(
        string pesquisa)
    {
        var lista = await ListarClientesAsync();

        if (string.IsNullOrWhiteSpace(pesquisa))
            return lista;

        pesquisa = pesquisa.Trim();

        return lista.Where(x =>
            x.Nome.Contains(pesquisa,
                StringComparison.OrdinalIgnoreCase) ||
            x.Documento.Contains(pesquisa,
                StringComparison.OrdinalIgnoreCase) ||
            x.Telefone.Contains(pesquisa,
                StringComparison.OrdinalIgnoreCase)
        ).ToList();
    }

    public async Task SalvarClienteAsync(Cliente cliente)
    {
        await InicializarAsync();

        if (cliente.Id == 0)
            await _db.InsertAsync(cliente);
        else
            await _db.UpdateAsync(cliente);
    }

    public async Task<int> ExcluirClienteAsync(Cliente cliente)
    {
        await InicializarAsync();
        return await _db.DeleteAsync(cliente);
    }

    // VEÍCULOS

    public async Task<List<Veiculo>> ListarVeiculosAsync()
    {
        await InicializarAsync();

        return await _db.Table<Veiculo>()
            .OrderBy(x => x.Placa)
            .ToListAsync();
    }

    public async Task<List<Veiculo>> PesquisarVeiculosAsync(
        string pesquisa)
    {
        var lista = await ListarVeiculosAsync();

        if (string.IsNullOrWhiteSpace(pesquisa))
            return lista;

        pesquisa = pesquisa.Trim();

        return lista.Where(x =>
            x.Placa.Contains(pesquisa,
                StringComparison.OrdinalIgnoreCase) ||
            x.Modelo.Contains(pesquisa,
                StringComparison.OrdinalIgnoreCase) ||
            x.Tipo.Contains(pesquisa,
                StringComparison.OrdinalIgnoreCase)
        ).ToList();
    }

    public async Task SalvarVeiculoAsync(Veiculo veiculo)
    {
        await InicializarAsync();

        if (veiculo.Id == 0)
            await _db.InsertAsync(veiculo);
        else
            await _db.UpdateAsync(veiculo);
    }

    public async Task<int> ExcluirVeiculoAsync(Veiculo veiculo)
    {
        await InicializarAsync();
        return await _db.DeleteAsync(veiculo);
    }

    // FRETES

    public async Task<List<Frete>> ListarFretesAsync()
    {
        await InicializarAsync();

        return await _db.Table<Frete>()
            .OrderByDescending(x => x.Id)
            .ToListAsync();
    }

    public async Task<List<Frete>> PesquisarFretesAsync(
        string pesquisa)
    {
        var lista = await ListarFretesAsync();

        if (string.IsNullOrWhiteSpace(pesquisa))
            return lista;

        pesquisa = pesquisa.Trim();

        return lista.Where(x =>
            x.Origem.Contains(pesquisa,
                StringComparison.OrdinalIgnoreCase) ||
            x.Destino.Contains(pesquisa,
                StringComparison.OrdinalIgnoreCase) ||
            x.DescricaoCarga.Contains(pesquisa,
                StringComparison.OrdinalIgnoreCase) ||
            x.Status.Contains(pesquisa,
                StringComparison.OrdinalIgnoreCase)
        ).ToList();
    }

    public async Task SalvarFreteAsync(Frete frete)
    {
        await InicializarAsync();

        if (frete.Id == 0)
            await _db.InsertAsync(frete);
        else
            await _db.UpdateAsync(frete);
    }

    public async Task<int> ExcluirFreteAsync(Frete frete)
    {
        await InicializarAsync();
        return await _db.DeleteAsync(frete);
    }

    // DASHBOARD

    public async Task<int> TotalClientesAsync()
    {
        await InicializarAsync();
        return await _db.Table<Cliente>().CountAsync();
    }

    public async Task<int> TotalVeiculosAsync()
    {
        await InicializarAsync();
        return await _db.Table<Veiculo>()
            .Where(x => x.Ativo)
            .CountAsync();
    }

    public async Task<int> TotalFretesAsync()
    {
        await InicializarAsync();
        return await _db.Table<Frete>().CountAsync();
    }

    public async Task<int> FretesConcluidosAsync()
    {
        await InicializarAsync();
        return await _db.Table<Frete>()
            .Where(x => x.EntregaConcluida)
            .CountAsync();
    }

    public async Task<decimal> FaturamentoAsync()
    {
        await InicializarAsync();
        var lista = await _db.Table<Frete>()
            .Where(x => x.EntregaConcluida)
            .ToListAsync();

        return lista.Sum(x => x.Valor);
    }
}
