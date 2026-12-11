using ComfortHome.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
namespace ComfortHome.Services;
public class CheckoutForm
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
}
public class CheckoutValidator : AbstractValidator<CheckoutForm>
{
    public CheckoutValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150).WithName("Имя");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(254).WithName("Почта");
        RuleFor(x => x.Address).NotEmpty().MaximumLength(500).WithName("Адрес");
    }
}
public class CartState
{
    public Dictionary<int,int> Items { get; } = [];
    public List<Guid> References { get; } = [];
    public int Count => Items.Values.Sum();
    public void Add(int id) => Items[id] = Math.Min(99,Items.GetValueOrDefault(id)+1);
    public void Set(int id,int quantity) { if(quantity <= 0) Items.Remove(id); else Items[id] = Math.Min(quantity,99); }
}
public class StoreService(IProductRepository repo, IOrderRepository orders, IDbContextFactory<StoreContext> factory, IValidator<CheckoutForm> validator)
{
    public Task<List<Product>> CatalogAsync() => repo.ListAsync();
    /// <summary>Atomically creates an order and decreases stock using optimistic concurrency.</summary>
    public async Task<Guid> PurchaseAsync(CheckoutForm form, IReadOnlyDictionary<int,int> items)
    {
        var result = await validator.ValidateAsync(form);
        if (!result.IsValid) throw new InvalidOperationException(string.Join(" • ",result.Errors.Select(x=>x.ErrorMessage)));
        if (items.Count == 0 || items.Values.Any(x=>x is < 1 or > 99)) throw new InvalidOperationException("Проверьте корзину.");
        await using var db = await factory.CreateDbContextAsync();
        var ids = items.Keys.ToArray();
        var products = await db.Products.Where(x=>ids.Contains(x.Id)).ToListAsync();
        if (products.Count != ids.Length) throw new InvalidOperationException("Товар не найден.");
        var order = new Order { Reference=Guid.NewGuid(), Customer=new Customer {Name=form.Name.Trim(),Email=form.Email.Trim()}, Address=form.Address.Trim(),CreatedAt=DateTime.UtcNow };
        foreach(var p in products)
        {
            var n=items[p.Id];
            if(p.Stock<n) throw new InvalidOperationException($"Недостаточно товара: {p.Name} (в наличии {p.Stock}).");
            p.Stock-=n;
            order.Lines.Add(new OrderLine {ProductId=p.Id, Quantity=n, UnitPrice=p.Price});
            order.Total+=p.Price*n;
        }
        db.Orders.Add(order);
        try { await db.SaveChangesAsync(); }
        catch(DbUpdateConcurrencyException) { throw new InvalidOperationException("Остатки изменились. Повторите заказ."); }
        return order.Reference;
    }
    /// <summary>Looks up an order using its random receipt identifier.</summary>
    public Task<Order?> FindOrderAsync(Guid reference) => orders.FindAsync(reference);
}