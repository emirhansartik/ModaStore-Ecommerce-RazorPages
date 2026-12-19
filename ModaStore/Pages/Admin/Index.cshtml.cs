using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ModaStore.Data;

namespace ModaStore.Pages.Admin;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public int ProductCount { get; set; }
    public int CategoryCount { get; set; }
    public int OrderCount { get; set; }
    public int UserCount { get; set; }
    public int LowStockCount { get; set; }

    public async Task OnGetAsync()
    {
        ProductCount = await _context.Products.CountAsync();
        CategoryCount = await _context.Categories.CountAsync();
        OrderCount = await _context.Orders.CountAsync();
        UserCount = await _context.Users.CountAsync();
        LowStockCount = await _context.Products.CountAsync(p => p.Stock <= 5);
    }
}