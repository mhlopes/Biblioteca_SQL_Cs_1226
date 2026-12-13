namespace biblioteca_121226.Models;

public class Livro
{
    public string Isbn { get; set; } = "";
    public string Titulo { get; set; } = "";
    public string? Editora { get; set; }
    public int? AnoPublicacao { get; set; }
    public int QtDisponivel { get; set; }
    public string Autores { get; set; } = "";

    public static readonly string Cabecalho =
        Utils.Coluna("ISBN", 15) + Utils.Coluna("TÍTULO", 32) + Utils.Coluna("EDITORA", 22) +
        Utils.Coluna("ANO", 6) + Utils.Coluna("DISP.", 7) + Utils.Coluna("AUTORES", 34);

    public override string ToString()
    {
        return Utils.Coluna(Isbn, 15) + Utils.Coluna(Titulo, 32) + Utils.Coluna(Editora, 22) +
               Utils.Coluna(AnoPublicacao?.ToString(), 6) + Utils.Coluna(QtDisponivel.ToString(), 7) + Utils.Coluna(Autores, 34);
    }
}
