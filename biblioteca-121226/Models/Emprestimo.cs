namespace biblioteca_121226.Models;

public class Emprestimo
{
    public int Id { get; set; }
    public string Isbn { get; set; } = "";
    public string TituloLivro { get; set; } = "";
    public int IdCliente { get; set; }
    public string NomeCliente { get; set; } = "";
    public DateTime DataEmprestimo { get; set; }
    public DateTime DataPrevista { get; set; }
    public DateTime? DataDevolucao { get; set; }
    public string Status { get; set; } = "";

    public static readonly string Cabecalho =
        Utils.Coluna("ID", 6) + Utils.Coluna("CLIENTE", 22) + Utils.Coluna("LIVRO", 30) +
        Utils.Coluna("EMPRÉSTIMO", 12) + Utils.Coluna("PREVISTO", 12) + Utils.Coluna("DEVOLVIDO", 12) + Utils.Coluna("STATUS", 10);

    public override string ToString()
    {
        return Utils.Coluna(Id.ToString(), 6) + Utils.Coluna(NomeCliente, 22) + Utils.Coluna(TituloLivro, 30) +
               Utils.Coluna(DataEmprestimo.ToString("dd/MM/yyyy"), 12) + Utils.Coluna(DataPrevista.ToString("dd/MM/yyyy"), 12) +
               Utils.Coluna(DataDevolucao?.ToString("dd/MM/yyyy"), 12) + Utils.Coluna(Status, 10);
    }
}
