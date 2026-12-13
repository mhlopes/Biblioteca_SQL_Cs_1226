using biblioteca_121226.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace biblioteca_121226.Repositories.SQLServer;

public class LivroRepository
{
    private readonly string connectionString;

    public LivroRepository(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public void Create(Livro livro)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "sp_inserir_livro";

                command.Parameters.Add(new SqlParameter("@isbn", SqlDbType.VarChar)).Value = livro.Isbn;
                command.Parameters.Add(new SqlParameter("@titulo", SqlDbType.VarChar)).Value = livro.Titulo;
                command.Parameters.Add(new SqlParameter("@editora", SqlDbType.VarChar)).Value = (object?)livro.Editora ?? DBNull.Value;
                command.Parameters.Add(new SqlParameter("@ano_publicacao", SqlDbType.Int)).Value = (object?)livro.AnoPublicacao ?? DBNull.Value;
                command.Parameters.Add(new SqlParameter("@qt_disponivel", SqlDbType.Int)).Value = livro.QtDisponivel;

                command.ExecuteNonQuery();
            }
        }
    }

    public void VincularAutor(string isbn, int idAutor)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "sp_vincular_autor_livro";

                command.Parameters.Add(new SqlParameter("@isbn", SqlDbType.VarChar)).Value = isbn;
                command.Parameters.Add(new SqlParameter("@id_autor", SqlDbType.Int)).Value = idAutor;

                command.ExecuteNonQuery();
            }
        }
    }

    public List<Livro> Read()
    {
        List<Livro> livros = new List<Livro>();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandText = @"select l.isbn, l.titulo, l.editora, l.ano_publicacao, l.qt_disponivel,
                                               isnull(string_agg(a.nome, ', '), '') as autores
                                        from livro l
                                        left join autor_livro al on al.isbn = l.isbn
                                        left join autor a on a.id_autor = al.id_autor
                                        group by l.isbn, l.titulo, l.editora, l.ano_publicacao, l.qt_disponivel
                                        order by l.titulo";

                SqlDataReader dr = command.ExecuteReader();

                while (dr.Read())
                    livros.Add(MontarLivro(dr));
            }
        }

        return livros;
    }

    private static Livro MontarLivro(SqlDataReader dr)
    {
        Livro livro = new Livro();

        livro.Isbn = (string)dr["isbn"];
        livro.Titulo = (string)dr["titulo"];

        if (dr["editora"] != DBNull.Value)
            livro.Editora = (string)dr["editora"];

        if (dr["ano_publicacao"] != DBNull.Value)
            livro.AnoPublicacao = Convert.ToInt32(dr["ano_publicacao"]);

        livro.QtDisponivel = Convert.ToInt32(dr["qt_disponivel"]);
        livro.Autores = (string)dr["autores"];

        return livro;
    }
}
