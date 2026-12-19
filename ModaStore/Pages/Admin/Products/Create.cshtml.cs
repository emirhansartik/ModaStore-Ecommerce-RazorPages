using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ModaStore.Data;
using ModaStore.Models;

namespace ModaStore.Pages.Admin.Products;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    public CreateModel(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [BindProperty]
    public Product Product { get; set; } = new();

    [BindProperty]
    public IFormFile? ImageFile { get; set; }

    public SelectList CategoryOptions { get; set; } = default!;

    public async Task OnGetAsync()
    {
        await LoadCategoriesAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadCategoriesAsync();

        if (!ModelState.IsValid)
            return Page();

        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == Product.CategoryId);
        if (!categoryExists)
        {
            ModelState.AddModelError("Product.CategoryId", "Lütfen geçerli bir kategori seçiniz.");
            return Page();
        }

        var imageUrl = "/images/products/placeholder.png";
        if (ImageFile != null && ImageFile.Length > 0)
        {
            var uploadedUrl = await SaveImageAsync(ImageFile);
            if (uploadedUrl == null)
                return Page();

            imageUrl = uploadedUrl;
        }

        Product.Name = Product.Name.Trim();
        Product.Description = Product.Description.Trim();
        Product.Size = Product.Size?.Trim();
        Product.ImageUrl = imageUrl;
        Product.CreatedAt = DateTime.Now;

        _context.Products.Add(Product);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"\"{Product.Name}\" ürünü eklendi.";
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
}