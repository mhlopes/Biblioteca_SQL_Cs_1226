namespace biblioteca_121226.Models;

public class Autor
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string? Nacionalidade { get; set; }

    public static readonly string Cabecalho =
        Utils.Coluna("ID", 6) + Utils.Coluna("NOME", 40) + Utils.Coluna("NACIONALIDADE", 20);

    public override string ToString()
    {
        return Utils.Coluna(Id.ToString(), 6) + Utils.Coluna(Nome, 40) + Utils.Coluna(Nacionalidade, 20);
    }
}
