
using SQLite;

namespace SpeedTruck.Models;

[Table("Fretes")]
public class Frete
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public int VeiculoId { get; set; }

    public string Origem { get; set; } = "";

    public string Destino { get; set; } = "";

    public string DescricaoCarga { get; set; } = "";

    public double PesoKg { get; set; }

    public double DistanciaKm { get; set; }

    public decimal Valor { get; set; }

    public DateTime DataAgendamento { get; set; }
        = DateTime.Today;

    public string Status { get; set; } = "Pendente";

    public bool EntregaConcluida { get; set; }

    public bool FreteAgendado { get; set; }

    public string FormaPagamento { get; set; }
        = "Faturamento";
}

