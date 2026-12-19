using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ModaStore.Data;

namespace ModaStore.Pages.Admin.Products;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public IndexModel(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public List<ProductRow> Products { get; set; } = new();

    public class ProductRow
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? Size { get; set; }
        public string? ImageUrl { get; set; }
    }

    public async Task OnGetAsync()
    {
        Products = await _context.Products
            .Include(p => p.Category)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new ProductRow
            {
                Id = p.Id,
                Name = p.Name,
                CategoryName = p.Category != null ? p.Category.Name : "-",
                Price = p.Price,
                Stock = p.Stock,
                Size = p.Size,
                ImageUrl = p.ImageUrl
            })
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            TempData["ErrorMessage"] = "Silinmek istenen ürün bulunamadý.";
            return RedirectToPage();
        }

        var hasOrders = await _context.OrderDetails.AnyAsync(od => od.ProductId == id);
        if (hasOrders)
        {
            TempData["ErrorMessage"] = $"\"{product.Name}\" geçmiþ sipariþlerde yer aldýðý için silinemez. Satýþtan kaldýrmak için stoðunu 0 yapabilirsiniz.";
            return RedirectToPage();
        }

        var oldImageUrl = product.ImageUrl;
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        DeleteCustomImageIfExists(oldImageUrl);

        TempData["SuccessMessage"] = $"\"{product.Name}\" ürünü silindi.";
        return RedirectToPage();
    }

    private void DeleteCustomImageIfExists(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return;

        if (imageUrl.Equals("/images/products/placeholder.png", StringComparison.OrdinalIgnoreCase))
            return;

        if (!imageUrl.StartsWith("/images/products/", StringComparison.OrdinalIgnoreCase))
            return;

        var fileName = Path.GetFileName(imageUrl);
        var filePath = Path.Combine(_environment.WebRootPath, "images", "products", fileName);
        if (System.IO.File.Exists(filePath))
        {
            System.IO.File.Delete(filePath);
        }
    }
}