using biblioteca_121226.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace biblioteca_121226.Repositories.SQLServer;

public class ClienteRepository
{
    private readonly string connectionString;

    public ClienteRepository(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public void Create(Cliente cliente)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "sp_inserir_cliente";

                command.Parameters.Add(new SqlParameter("@nome", SqlDbType.VarChar)).Value = cliente.Nome;
                command.Parameters.Add(new SqlParameter("@email", SqlDbType.VarChar)).Value = cliente.Email;
                command.Parameters.Add(new SqlParameter("@telefone", SqlDbType.VarChar)).Value = (object?)cliente.Telefone ?? DBNull.Value;

                command.ExecuteNonQuery();
            }
        }
    }

    public List<Cliente> Read()
    {
        List<Cliente> clientes = new List<Cliente>();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandText = "select id_cliente, nome, email, telefone, data_cadastro from cliente order by id_cliente";

                SqlDataReader dr = command.ExecuteReader();

                while (dr.Read())
                    clientes.Add(MontarCliente(dr));
            }
        }

        return clientes;
    }

    private static Cliente MontarCliente(SqlDataReader dr)
    {
        Cliente cliente = new Cliente();

        cliente.Id = Convert.ToInt32(dr["id_cliente"]);
        cliente.Nome = (string)dr["nome"];
        cliente.Email = (string)dr["email"];

        if (dr["telefone"] != DBNull.Value)
            cliente.Telefone = (string)dr["telefone"];

        cliente.DataCadastro = Convert.ToDateTime(dr["data_cadastro"]);

        return cliente;
    }
}
