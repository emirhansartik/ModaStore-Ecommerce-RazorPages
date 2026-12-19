using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ModaStore.Data;
using ModaStore.Models;

namespace ModaStore.Pages.Products;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public Product Product { get; set; } = default!;
    public int TotalSold { get; set; }
    public List<Product> RelatedProducts { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound();

        Product = product;

        TotalSold = await _context.OrderDetails
            .Where(od => od.ProductId == id)
            .SumAsync(od => (int?)od.Quantity) ?? 0;

        RelatedProducts = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.CategoryId == product.CategoryId && p.Id != id)
            .OrderByDescending(p => p.CreatedAt)
            .Take(4)
            .ToListAsync();

        return Page();
    }
}