using Microsoft.EntityFrameworkCore;
using ShoeShop.Data;
using ShoeShop.Domain;

// Ensure EF Core can find your DbContext
var options = new DbContextOptionsBuilder<ShoeShopDbContext>()
    .UseSqlite("Data Source=ShoeShop.db")
    .Options;

using var context = new ShoeShopDbContext(options);

// Test: list all shoes
var shoes = context.Shoes
    .Include(s => s.ColorVariations)
    .Include(s => s.PurchaseOrderItems)
    .ToList();

Console.WriteLine("Shoes in database:");
foreach (var shoe in shoes)
{
    Console.WriteLine($"- {shoe.Name} | Price: {shoe.Price}");
}
