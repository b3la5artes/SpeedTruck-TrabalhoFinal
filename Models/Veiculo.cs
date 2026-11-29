
using SQLite;

namespace SpeedTruck.Models;

[Table("Veiculos")]
public class Veiculo
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Unique]
    public string Placa { get; set; } = "";

    public string Marca { get; set; } = "";

    public string Modelo { get; set; } = "";

    public string Tipo { get; set; } = "";

    public double CapacidadeKg { get; set; }

    public string Renavam { get; set; } = "";

    public DateTime VencimentoDocumento { get; set; }

    public bool Ativo { get; set; } = true;
}

