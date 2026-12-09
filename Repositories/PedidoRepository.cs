namespace RetoPedidos.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly string _connectionString;
    public async Task<List<Pedido>> GetAllAsync()
    {
        
    }
    public async Task<Pedido?> GetByIdAsync(int id)
    {
        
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