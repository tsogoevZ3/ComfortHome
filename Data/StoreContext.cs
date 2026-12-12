using Microsoft.EntityFrameworkCore;
namespace ComfortHome.Data;
public class StoreContext(DbContextOptions<StoreContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductSpec> Specs => Set<ProductSpec>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
    protected override void OnModelCreating(ModelBuilder b) => Configure(b);
    internal static void Configure(ModelBuilder b)
    {

        b.Entity<Category>().HasKey(x => x.Id);
        b.Entity<Product>().HasKey(x => x.Id);
        b.Entity<Customer>().HasKey(x => x.Id);
        b.Entity<Order>().HasKey(x => x.Id);
        b.Entity<Category>().ToTable("Categories").Property(x => x.Name).IsRequired().HasMaxLength(100);
        b.Entity<Product>().Property(x => x.Description).IsRequired();
        b.Entity<Product>().Property(x => x.Image).IsRequired();
        b.Entity<Product>().Property(x => x.Name).IsRequired();
        b.Entity<Product>().HasIndex(x => x.CategoryId);
        b.Entity<ProductSpec>().Property(x => x.Material).IsRequired();
        b.Entity<ProductSpec>().Property(x => x.Size).IsRequired();
        b.Entity<ProductSpec>().Property(x => x.Color).IsRequired();
        b.Entity<Customer>().Property(x => x.Name).IsRequired();
        b.Entity<Customer>().Property(x => x.Email).IsRequired();
        b.Entity<Order>().Property(x => x.Address).IsRequired();
        b.Entity<Order>().Property(x => x.CreatedAt);
        b.Entity<Order>().HasIndex(x => x.CustomerId);
        b.Entity<OrderLine>().Property(x => x.Quantity);
        b.Entity<OrderLine>().HasIndex(x => x.ProductId);
        b.Entity<Product>().ToTable("Products", t => t.HasCheckConstraint("CK_Products_Stock", "Stock >= 0")).Property(x => x.Name).HasMaxLength(150);
        b.Entity<Product>().Property(x => x.Price).HasPrecision(12,2);
        b.Entity<Product>().Property(x => x.Stock).IsConcurrencyToken();
        b.Entity<Product>().HasOne(x => x.Category).WithMany(x => x.Products).HasForeignKey(x => x.CategoryId);
        b.Entity<ProductSpec>().ToTable("Specs").HasKey(x => x.ProductId);
        b.Entity<ProductSpec>().HasOne(x => x.Product).WithOne(x => x.Spec).HasForeignKey<ProductSpec>(x => x.ProductId);
        b.Entity<Customer>().ToTable("Customers").Property(x => x.Email).HasMaxLength(254);
        b.Entity<Customer>().Property(x => x.Name).HasMaxLength(150);
        b.Entity<Order>().ToTable("Orders").HasIndex(x => x.Reference).IsUnique();
        b.Entity<Order>().Property(x => x.Address).HasMaxLength(500);
        b.Entity<Order>().Property(x => x.Total).HasPrecision(12,2);
        b.Entity<Order>().HasOne(x => x.Customer).WithMany(x => x.Orders).HasForeignKey(x => x.CustomerId);
        b.Entity<OrderLine>().ToTable("OrderLines", t => t.HasCheckConstraint("CK_OrderLines_Quantity", "Quantity > 0")).HasKey(x => new {x.OrderId,x.ProductId});
        b.Entity<OrderLine>().Property(x => x.UnitPrice).HasPrecision(12,2);
        b.Entity<OrderLine>().HasOne(x => x.Order).WithMany(x => x.Lines).HasForeignKey(x => x.OrderId);
        b.Entity<OrderLine>().HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
    }
}