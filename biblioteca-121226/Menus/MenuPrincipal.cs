using biblioteca_121226.Models;
using biblioteca_121226.Repositories.SQLServer;
using Microsoft.Data.SqlClient;

namespace biblioteca_121226.Menus;

public class MenuPrincipal
{
    private readonly AutorRepository _autores;
    private readonly LivroRepository _livros;
    private readonly ClienteRepository _clientes;
    private readonly EmprestimoRepository _emprestimos;

    public MenuPrincipal(string connectionString)
    {
        _autores = new AutorRepository(connectionString);
        _livros = new LivroRepository(connectionString);
        _clientes = new ClienteRepository(connectionString);
        _emprestimos = new EmprestimoRepository(connectionString);
    }

    public void Exibir()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("BIBLIOTECA\n");
            Console.WriteLine("1 - Cadastrar autor");
            Console.WriteLine("2 - Listar autores");
            Console.WriteLine("3 - Cadastrar livro");
            Console.WriteLine("4 - Listar livros");
            Console.WriteLine("5 - Cadastrar cliente");
            Console.WriteLine("6 - Listar clientes");
            Console.WriteLine("7 - Realizar empréstimo");
            Console.WriteLine("8 - Devolver empréstimo");
            Console.WriteLine("9 - Listar empréstimos");
            Console.WriteLine("0 - Sair");
            Console.Write("Opção: ");
            var opcao = Console.ReadLine() ?? "";
            if (opcao == "0")
                return;

            try
            {
                switch (opcao)
                {
                    case "1": CadastrarAutor(); break;
                    case "2": ListarAutores(); break;
                    case "3": CadastrarLivro(); break;
                    case "4": ListarLivros(); break;
                    case "5": CadastrarCliente(); break;
                    case "6": ListarClientes(); break;
                    case "7": RealizarEmprestimo(); break;
                    case "8": DevolverEmprestimo(); break;
                    case "9": ListarEmprestimos(); break;
                    default: Pausar("Opção inválida."); break;
                }
            }
            catch (SqlException ex)
            {
                Pausar($"ERRO NO BANCO: {ex.Message}");
            }
        }
    }

    private void CadastrarAutor()
    {
        Autor autor = new Autor();
        autor.Nome = Ler("Nome: ");
        autor.Nacionalidade = LerOpcional("Nacionalidade (ENTER para pular): ");

        _autores.Create(autor);
        Pausar("Autor cadastrado.");
    }

    private void ListarAutores()
    {
        Utils.NavegarRegistros("AUTORES", Autor.Cabecalho, _autores.Read());
    }

    private void CadastrarLivro()
    {
        Livro livro = new Livro();
        livro.Isbn = Ler("ISBN (13 dígitos): ");
        if (livro.Isbn.Length != 13 || !SoNumeros(livro.Isbn))
        {
            Pausar("ERRO: o ISBN deve ter exatamente 13 números.");
            return;
        }

        livro.Titulo = Ler("Título: ");
        livro.Editora = LerOpcional("Editora (ENTER para pular): ");

        string? ano = LerOpcional("Ano de publicação (ENTER para pular): ");
        if (ano != null)
            livro.AnoPublicacao = LerInt(ano);

        livro.QtDisponivel = LerInt(Ler("Quantidade disponível: "));

        string ids = Ler("IDs dos autores separados por vírgula (ex: 1,2): ");

        List<int> idsAutores = new List<int>();
        foreach (var id in ids.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            idsAutores.Add(LerInt(id));

        List<Autor> autores = _autores.Read();
        foreach (var idAutor in idsAutores)
        {
            if (!autores.Exists(autor => autor.Id == idAutor))
            {
                Pausar($"ERRO: autor {idAutor} não encontrado. Livro não cadastrado.");
                return;
            }
        }

        _livros.Create(livro);
        foreach (var idAutor in idsAutores)
            _livros.VincularAutor(livro.Isbn, idAutor);

        Pausar("Livro cadastrado.");
    }

    private void ListarLivros()
    {
        Utils.NavegarRegistros("LIVROS", Livro.Cabecalho, _livros.Read());
    }

    private void CadastrarCliente()
    {
        Cliente cliente = new Cliente();
        cliente.Nome = Ler("Nome: ");
        cliente.Email = Ler("E-mail (@5by5.com.br): ");
        if (!EmailValido(cliente.Email))
        {
            Pausar("ERRO: e-mail inválido. Use o formato nome@5by5.com.br, sem espaços.");
            return;
        }

        cliente.Telefone = LerOpcional("Telefone com DDD, 11 dígitos (ENTER para pular): ");
        if (cliente.Telefone != null && (cliente.Telefone.Length != 11 || !SoNumeros(cliente.Telefone)))
        {
            Pausar("ERRO: o telefone deve ter exatamente 11 números (DDD + número).");
            return;
        }

        _clientes.Create(cliente);
        Pausar("Cliente cadastrado.");
    }

    private void ListarClientes()
    {
        Utils.NavegarRegistros("CLIENTES", Cliente.Cabecalho, _clientes.Read());
    }

    private void RealizarEmprestimo()
    {
        string isbn = Ler("ISBN do livro: ");
        if (isbn.Length != 13 || !SoNumeros(isbn))
        {
            Pausar("ERRO: o ISBN deve ter exatamente 13 números.");
            return;
        }

        int idCliente = LerInt(Ler("ID do cliente: "));

        _emprestimos.Emprestar(isbn, idCliente);
        Pausar($"Empréstimo realizado. Devolver até {DateTime.Today.AddDays(7):dd/MM/yyyy}.");
    }

    private void DevolverEmprestimo()
    {
        int id = LerInt(Ler("ID do empréstimo: ")); 

        _emprestimos.Devolver(id);
        Pausar("Livro devolvido.");
    }

    private void ListarEmprestimos()
    {
        Utils.NavegarRegistros("EMPRÉSTIMOS", Emprestimo.Cabecalho, _emprestimos.Read());
    }

    private static string Ler(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            var valor = (Console.ReadLine() ?? "").Trim();
            if (valor != "")
                return valor;
            Console.WriteLine("Campo obrigatório.");
        }
    }

    private static string? LerOpcional(string mensagem)
    {
        Console.Write(mensagem);
        var valor = (Console.ReadLine() ?? "").Trim();
        return valor == "" ? null : valor;
    }

    private static bool SoNumeros(string texto)
    {
        return texto.All(char.IsAsciiDigit);
    }

    private static bool EmailValido(string email)
    {
        const string dominio = "@5by5.com.br";
        if (email.Length > 100 || !email.EndsWith(dominio, StringComparison.OrdinalIgnoreCase))
            return false;

        string usuario = email.Substring(0, email.Length - dominio.Length);
        return usuario != "" && !usuario.Contains('@') && !usuario.Contains(' ');
    }

    private static int LerInt(string valor)
    {
        while (!int.TryParse(valor, out _))
            valor = Ler("Número inválido, digite novamente: ");
        return int.Parse(valor);
    }

    private static void Pausar(string mensagem)
    {
        Console.WriteLine($"{mensagem}\nPressione ENTER.");
        Console.ReadLine();
    }
}
