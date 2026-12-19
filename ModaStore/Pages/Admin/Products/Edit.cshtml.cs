using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ModaStore.Data;
using ModaStore.Models;

namespace ModaStore.Pages.Admin.Products;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    public EditModel(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [BindProperty]
    public Product Product { get; set; } = new();

    [BindProperty]
    public IFormFile? ImageFile { get; set; }

    public SelectList CategoryOptions { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return NotFound();

        Product = product;
        await LoadCategoriesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var existing = await _context.Products.FindAsync(Product.Id);
        if (existing == null)
            return NotFound();

        await LoadCategoriesAsync();

        if (!ModelState.IsValid)
        {
            Product.ImageUrl = existing.ImageUrl;
            return Page();
        }

        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == Product.CategoryId);
        if (!categoryExists)
        {
            ModelState.AddModelError("Product.CategoryId", "Lütfen geçerli bir kategori seçiniz.");
            Product.ImageUrl = existing.ImageUrl;
            return Page();
        }

        if (ImageFile != null && ImageFile.Length > 0)
        {
            var newImageUrl = await SaveImageAsync(ImageFile);
            if (newImageUrl == null)
            {
                Product.ImageUrl = existing.ImageUrl;
                return Page();
            }

            DeleteCustomImageIfExists(existing.ImageUrl);
            existing.ImageUrl = newImageUrl;
        }

        existing.Name = Product.Name.Trim();
        existing.Price = Product.Price;
        existing.Stock = Product.Stock;
        existing.Description = Product.Description.Trim();
        existing.Size = Product.Size?.Trim();
        existing.CategoryId = Product.CategoryId;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"\"{existing.Name}\" ürünü güncellendi.";
        return RedirectToPage("./Index");
    }

    private async Task LoadCategoriesAsync()
    {
        var categories = await _context.Categories
            .OrderBy(c => c.Name)
            .Select(c => new { c.Id, c.Name })
            .ToListAsync();

        CategoryOptions = new SelectList(categories, "Id", "Name");
    }

    private async Task<string?> SaveImageAsync(IFormFile file)
    {
        if (file.Length > MaxFileSizeBytes)
        {
            ModelState.AddModelError(nameof(ImageFile), "Görsel boyutu en fazla 5 MB olabilir.");
            return null;
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            ModelState.AddModelError(nameof(ImageFile), "Sadece .jpg, .jpeg, .png veya .webp görselleri yüklenebilir.");
            return null;
        }

        var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "products");
        Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/images/products/{uniqueFileName}";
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