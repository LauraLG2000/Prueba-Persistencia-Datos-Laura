namespace RetoPedidos.Repositories;
using RetoPedidos.Models;
using Microsoft.Data.SqlClient;
using System.Linq.Expressions;

public class PedidoRepository : IPedidoRepository
{
    private readonly string _connectionString;

    public PedidoRepository(string connectionString)
    {
        this._connectionString = connectionString;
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
                    while(await reader.ReadAsync())
                    {
                        Pedido pedido = new Pedido
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Cliente = Convert.ToString(reader["Cliente"]),
                            Importe = Convert.ToDouble(reader["Importe"]),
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

        using (var connection = new SqlConnecion(_connectionString))
        {
            await connection.OpenAsync();

            string query = "Select * from Pedidos where Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using(var reader = await command.ExecuteReaderAsync())
                {
                    if(await reader.ReadAsync())
                    {
                        pedido = new Pedido
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Cliente = Convert.ToString(reader["Cliente"]),
                            Importe = Convert.ToDouble(reader["Importe"]),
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
        
    }
    public async Task<bool> UpdateAsync(Pedido pedido)
    {
        
    }
    public async Task<bool> DeleteAsync(int id)
    {
        
    }
    public async Task<List<Pedido>> GetByClienteAsync(string cliente)
    {
        
    }
}