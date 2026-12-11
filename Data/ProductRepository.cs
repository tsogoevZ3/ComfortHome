using Microsoft.EntityFrameworkCore;
namespace ComfortHome.Data;
public interface IProductRepository
{
    Task<List<Product>> ListAsync();
}
public class ProductRepository(IDbContextFactory<StoreContext> factory) : IProductRepository
{
    /// <summary>Returns the current catalog with category and specifications.</summary>
    public async Task<List<Product>> ListAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Products.AsNoTracking().Include(x => x.Category).Include(x => x.Spec).OrderBy(x => x.Id).ToListAsync();
    }
}