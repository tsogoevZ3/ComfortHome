using ComfortHome.Components;
using ComfortHome.Data;
using ComfortHome.Services;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
var dbDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dbDirectory);
builder.Services.AddDbContextFactory<StoreContext>(o => o.UseSqlite(
    builder.Configuration.GetConnectionString("Store") ??  $"Data Source={Path.Combine(dbDirectory, "comforthome.db")};Foreign Keys=True"));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<StoreService>();
builder.Services.AddScoped<CartState>();
builder.Services.AddScoped<IValidator<CheckoutForm>, CheckoutValidator>();
var app = builder.Build();
app.UseStaticFiles();
app.UseAntiforgery();
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StoreContext>();
    await db.Database.EnsureCreatedAsync();
    await SeedData.InitializeAsync(db);
}
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();