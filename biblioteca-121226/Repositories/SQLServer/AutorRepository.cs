using biblioteca_121226.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace biblioteca_121226.Repositories.SQLServer;

public class AutorRepository
{
    private readonly string connectionString;

    public AutorRepository(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public void Create(Autor autor)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "sp_inserir_autor";

                command.Parameters.Add(new SqlParameter("@nome", SqlDbType.VarChar)).Value = autor.Nome;
                command.Parameters.Add(new SqlParameter("@nacionalidade", SqlDbType.VarChar)).Value = (object?)autor.Nacionalidade ?? DBNull.Value;

                command.ExecuteNonQuery();
            }
        }
    }

    public List<Autor> Read()
    {
        List<Autor> autores = new List<Autor>();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandText = "select id_autor, nome, nacionalidade from autor order by id_autor";

                SqlDataReader dr = command.ExecuteReader();

                while (dr.Read())
                    autores.Add(MontarAutor(dr));
            }
        }

        return autores;
    }

    private static Autor MontarAutor(SqlDataReader dr)
    {
        Autor autor = new Autor();

        autor.Id = Convert.ToInt32(dr["id_autor"]);
        autor.Nome = (string)dr["nome"];

        if (dr["nacionalidade"] != DBNull.Value)
            autor.Nacionalidade = (string)dr["nacionalidade"];

        return autor;
    }
}
