using System.Text.Json;
using Microsoft.EntityFrameworkCore;
namespace ComfortHome.Data;
public static class SeedData
{
    private record Entry(string Name,string Category,decimal Price,int Stock,string Description,string Material,string Size,string Color,string Image);
    public static async Task InitializeAsync(StoreContext db)
    {
        if(await db.Products.AnyAsync()) return;
        var path=Path.Combine(AppContext.BaseDirectory,"Data","catalog.json");
        var entries=JsonSerializer.Deserialize<List<Entry>>(await File.ReadAllTextAsync(path))!;
        var categories=entries.Select(x=>x.Category).Distinct().ToDictionary(x=>x,x=>new Category{Name=x});
        foreach(var e in entries)
            db.Products.Add(new Product{Name=e.Name,Category=categories[e.Category],Price=e.Price,Stock=e.Stock,Description=e.Description,Image=e.Image,Spec=new ProductSpec{Material=e.Material,Size=e.Size,Color=e.Color}});
        await db.SaveChangesAsync();
    }
}