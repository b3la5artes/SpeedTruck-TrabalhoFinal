
using SQLite;

namespace SpeedTruck.Models;

[Table("Clientes")]
public class Cliente
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Nome { get; set; } = "";

    [NotNull, Unique]
    public string Documento { get; set; } = "";

    public string Telefone { get; set; } = "";

    public string Email { get; set; } = "";

    public string Endereco { get; set; } = "";

    public string Cep { get; set; } = "";

    public bool PessoaJuridica { get; set; }

    public bool Ativo { get; set; } = true;
}
