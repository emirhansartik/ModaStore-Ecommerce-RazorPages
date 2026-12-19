using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ModaStore.Data;
using ModaStore.Models;

namespace ModaStore.Pages.Admin.Categories;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Category Category { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
            return NotFound();

        Category = category;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var existing = await _context.Categories.FindAsync(Category.Id);
        if (existing == null)
            return NotFound();

        var trimmedName = Category.Name.Trim();
        var duplicate = await _context.Categories
            .AnyAsync(c => c.Name == trimmedName && c.Id != Category.Id);

        if (duplicate)
        {
            ModelState.AddModelError("Category.Name", "Bu isimde baþka bir kategori zaten mevcut.");
            return Page();
        }

        existing.Name = trimmedName;
        existing.Description = Category.Description?.Trim();

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"\"{existing.Name}\" kategorisi güncellendi.";
        return RedirectToPage("./Index");
    }
}