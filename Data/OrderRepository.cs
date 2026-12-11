using Microsoft.EntityFrameworkCore;
namespace ComfortHome.Data;
public interface IOrderRepository
{
    Task<Order?> FindAsync(Guid reference);
}
public class OrderRepository(IDbContextFactory<StoreContext> factory) : IOrderRepository
{
    /// <summary>Loads a receipt with its lines and products.</summary>
    public async Task<Order?> FindAsync(Guid reference)
    {
        await using var db=await factory.CreateDbContextAsync();
        return await db.Orders.AsNoTracking().Include(x=>x.Lines).ThenInclude(x=>x.Product).SingleOrDefaultAsync(x=>x.Reference==reference);
    }
}