namespace RetoPedidos.Repositories;

using RetoPedidos.Models;
using Microsoft.Data.SqlClient;
using System.Linq.Expressions;

public class PedidoRepository : IPedidoRepository
{
    private readonly IConfiguration _configuration;

    public PedidoRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<List<Pedido>> GetAllAsync()
    {
        List<Pedido> Pedidos = new List<Pedido>();

        string? connectionString = _configuration.GetConnectionString("_connectionString");

        using (var connection = new SqlConnection(connectionString))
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

        string? connectionString = _configuration.GetConnectionString("_connectionString");

        using (var connection = new SqlConnection(connectionString))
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
        string? connectionString = _configuration.GetConnectionString("_connectionString");

        using (var connection = new SqlConnection(connectionString))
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
            string? connectionString = _configuration.GetConnectionString("_connectionString");

            using (var connection = new SqlConnection(connectionString))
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
                }
            }

            return true;
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error SQL: {ex.Message}");
            return false;
        }

    }
    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            string? connectionString = _configuration.GetConnectionString("_connectionString");

            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"Delete from Pedidos where Id = @Id";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                }
            }
            return true;
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error SQL: {ex.Message}");
            return false;
        }

    }
    public async Task<List<Pedido>> GetByClienteAsync(string cliente)
    {
        throw new NotImplementedException();
    }
}