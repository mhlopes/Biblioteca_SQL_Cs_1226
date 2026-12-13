namespace biblioteca_121226.Models;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Telefone { get; set; }
    public DateTime DataCadastro { get; set; }

    public static readonly string Cabecalho =
        Utils.Coluna("ID", 6) + Utils.Coluna("NOME", 30) + Utils.Coluna("E-MAIL", 32) +
        Utils.Coluna("TELEFONE", 14) + Utils.Coluna("CADASTRO", 11);

    public override string ToString()
    {
        return Utils.Coluna(Id.ToString(), 6) + Utils.Coluna(Nome, 30) + Utils.Coluna(Email, 32) +
               Utils.Coluna(Telefone, 14) + Utils.Coluna(DataCadastro.ToString("dd/MM/yyyy"), 11);
    }
}
