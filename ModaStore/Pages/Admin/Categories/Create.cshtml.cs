using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ModaStore.Data;
using ModaStore.Models;

namespace ModaStore.Pages.Admin.Categories;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Category Category { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var trimmedName = Category.Name.Trim();
        var exists = await _context.Categories.AnyAsync(c => c.Name == trimmedName);
        if (exists)
        {
            ModelState.AddModelError("Category.Name", "Bu isimde bir kategori zaten mevcut.");
            return Page();
        }

        Category.Name = trimmedName;
        Category.Description = Category.Description?.Trim();

        _context.Categories.Add(Category);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"\"{Category.Name}\" kategorisi eklendi.";
        return RedirectToPage("./Index");
    }
}