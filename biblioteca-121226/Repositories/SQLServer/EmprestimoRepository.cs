using biblioteca_121226.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace biblioteca_121226.Repositories.SQLServer;

public class EmprestimoRepository
{
    private readonly string connectionString;

    public EmprestimoRepository(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public void Emprestar(string isbn, int idCliente)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "sp_pegar_emprestimo";

                command.Parameters.Add(new SqlParameter("@isbn", SqlDbType.VarChar)).Value = isbn;
                command.Parameters.Add(new SqlParameter("@id_cliente", SqlDbType.Int)).Value = idCliente;

                command.ExecuteNonQuery();
            }
        }
    }

    public void Devolver(int idEmprestimo)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "sp_devolver_emprestimo";

                command.Parameters.Add(new SqlParameter("@id_emprestimo", SqlDbType.Int)).Value = idEmprestimo;

                command.ExecuteNonQuery();
            }
        }
    }

    public List<Emprestimo> Read()
    {
        List<Emprestimo> emprestimos = new List<Emprestimo>();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandText = @"exec sp_marcar_atrasados;
                                        select e.id_emprestimo, e.isbn, l.titulo, e.id_cliente, c.nome,
                                               e.data_emprestimo, e.data_prevista, e.data_devolucao, e.status_emprestimo
                                        from emprestimo e
                                        join livro l on l.isbn = e.isbn
                                        join cliente c on c.id_cliente = e.id_cliente
                                        order by e.id_emprestimo";

                SqlDataReader dr = command.ExecuteReader();

                while (dr.Read())
                    emprestimos.Add(MontarEmprestimo(dr));
            }
        }

        return emprestimos;
    }

    private static Emprestimo MontarEmprestimo(SqlDataReader dr)
    {
        Emprestimo emprestimo = new Emprestimo();

        emprestimo.Id = Convert.ToInt32(dr["id_emprestimo"]);
        emprestimo.Isbn = (string)dr["isbn"];
        emprestimo.TituloLivro = (string)dr["titulo"];
        emprestimo.IdCliente = Convert.ToInt32(dr["id_cliente"]);
        emprestimo.NomeCliente = (string)dr["nome"];
        emprestimo.DataEmprestimo = Convert.ToDateTime(dr["data_emprestimo"]);
        emprestimo.DataPrevista = Convert.ToDateTime(dr["data_prevista"]);

        if (dr["data_devolucao"] != DBNull.Value)
            emprestimo.DataDevolucao = Convert.ToDateTime(dr["data_devolucao"]);

        emprestimo.Status = (string)dr["status_emprestimo"];

        return emprestimo;
    }
}
