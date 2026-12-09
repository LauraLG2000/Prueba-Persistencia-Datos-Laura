namespace RetoPedidos.Repositories;

using RetoPedidos.Models;
using Microsoft.Data.SqlClient;
using System.Linq.Expressions;

public class PedidoRepository : IPedidoRepository
{
    private readonly string _connectionString;

    public PedidoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }


    public async Task<List<Pedido>> GetAllAsync()
    {
        List<Pedido> Pedidos = new List<Pedido>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "Select * from Pedidos";

            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        Pedido pedido = new Pedido
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Cliente = Convert.ToString(reader["Cliente"]),
                            Importe = Convert.ToDecimal(reader["Importe"]),
                            Cantidad = Convert.ToInt32(reader["Cantidad"])
                        };

                        Pedidos.Add(pedido);
                    }
                }
            }
        }

        return Pedidos;
    }
    public async Task<Pedido?> GetByIdAsync(int id)
    {
        Pedido pedido = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "Select * from Pedidos where Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        pedido = new Pedido
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Cliente = Convert.ToString(reader["Cliente"]),
                            Importe = Convert.ToDecimal(reader["Importe"]),
                            Cantidad = Convert.ToInt32(reader["Cantidad"])
                        };
                    }
                }
            }
        }

        return pedido;
    }
    public async Task<int> AddAsync(Pedido pedido)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"Insert into Pedidos (Cliente, Importe, Cantidad)
                            output inserted.Id
                            values (@Cliente, @Importe, @Cantidad)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Cliente", pedido.Cliente);
                command.Parameters.AddWithValue("@Importe", pedido.Importe);
                command.Parameters.AddWithValue("@Cantidad", pedido.Cantidad);

                return Convert.ToInt32(await command.ExecuteScalarAsync());
            }
        }
    }
    public async Task<bool> UpdateAsync(Pedido pedido)
    {
        try
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"Update Pedidos set Cliente=@Cliente, Importe=@Importe, Cantidad=@Cantidad
                                where Id = @Id";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", pedido.Id);
                    command.Parameters.AddWithValue("@Cliente", pedido.Cliente);
                    command.Parameters.AddWithValue("@Importe", pedido.Importe);
                    command.Parameters.AddWithValue("@Cantidad", pedido.Cantidad);

                    await command.ExecuteNonQueryAsync();
                }
            }
        } catch(SqlException ex)
        {
            Console.WriteLine($"Error SQL: {ex.Message}");
            throw;
        }
    }
    public async Task<bool> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }
    public async Task<List<Pedido>> GetByClienteAsync(string cliente)
    {
        throw new NotImplementedException();
    }
}