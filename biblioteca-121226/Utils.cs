namespace biblioteca_121226;

public static class Utils
{
    private const int RegistrosPorPagina = 10;

    public static string Coluna(string? texto, int largura)
    {
        texto ??= "-";
        if (texto.Length > largura - 1)
            texto = texto.Substring(0, largura - 4) + "...";
        return texto.PadRight(largura);
    }

    public static void NavegarRegistros<T>(string titulo, string cabecalho, List<T> registros)
    {
        if (registros.Count == 0)
        {
            Console.WriteLine("\nNenhum registro encontrado.\nPressione ENTER.");
            Console.ReadLine();
            return;
        }

        int totalPaginas = (registros.Count + RegistrosPorPagina - 1) / RegistrosPorPagina;
        int pagina = 0;
        string linha = new string('-', cabecalho.Length);

        while (true)
        {
            Console.Clear();
            Console.WriteLine($"{titulo}\n");
            Console.WriteLine(cabecalho);
            Console.WriteLine(linha);

            foreach (var registro in registros.Skip(pagina * RegistrosPorPagina).Take(RegistrosPorPagina))
                Console.WriteLine(registro);

            Console.WriteLine(linha);
            Console.WriteLine($"Página {pagina + 1} de {totalPaginas} ({registros.Count} registros)");

            Console.WriteLine("\n1 - Próximo | 2 - Anterior | 3 - Primeiro | 4 - Último | 0 - Sair");
            Console.Write("Opção: ");
            switch ((Console.ReadLine() ?? "").Trim())
            {
                case "1":
                    if (pagina < totalPaginas - 1) pagina++;
                    break;
                case "2":
                    if (pagina > 0) pagina--;
                    break;
                case "3":
                    pagina = 0;
                    break;
                case "4":
                    pagina = totalPaginas - 1;
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Opção inválida!");
                    Thread.Sleep(700);
                    break;
            }
        }
    }
}
