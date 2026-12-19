using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ModaStore.Data;
using ModaStore.Models;

namespace ModaStore.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<CategoryCard> Categories { get; set; } = new();
    public List<BestSellerItem> BestSellers { get; set; } = new();
    public List<Product> FeaturedProducts { get; set; } = new();

    public class CategoryCard
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ProductCount { get; set; }
    }

    public class BestSellerItem
    {
        public Product Product { get; set; } = default!;
        public int TotalSold { get; set; }
    }

    public async Task OnGetAsync()
    {
        Categories = await _context.Categories
            .OrderBy(c => c.Name)
            .Select(c => new CategoryCard
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                ProductCount = c.Products.Count
            })
            .ToListAsync();

        var bestSellerStats = await _context.OrderDetails
            .GroupBy(od => od.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                TotalSold = g.Sum(od => od.Quantity)
            })
            .OrderByDescending(x => x.TotalSold)
            .Take(4)
            .ToListAsync();

        if (bestSellerStats.Any())
        {
            var ids = bestSellerStats.Select(x => x.ProductId).ToList();
            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => ids.Contains(p.Id))
                .ToListAsync();

            BestSellers = bestSellerStats
                .Join(products,
                    stat => stat.ProductId,
                    prod => prod.Id,
                    (stat, prod) => new BestSellerItem
                    {
                        Product = prod,
                        TotalSold = stat.TotalSold
                    })
                .ToList();
        }

        FeaturedProducts = await _context.Products
            .Include(p => p.Category)
            .OrderByDescending(p => p.CreatedAt)
            .Take(8)
            .ToListAsync();
    }
}