using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ModaStore.Data;
using ModaStore.Helpers;
using ModaStore.Models;

namespace ModaStore.Pages.Cart;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<CartItem> CartItems { get; set; } = new();
    public int TotalQuantity => CartItems.Sum(x => x.Quantity);
    public decimal SubTotal => CartItems.Sum(x => x.UnitPrice * x.Quantity);
    public decimal TotalAmount => SubTotal;
    public bool HasStockIssues { get; set; }

    public async Task OnGetAsync()
    {
        var cart = HttpContext.Session.GetCart();
        if (!cart.Any())
        {
            CartItems = new List<CartItem>();
            return;
        }

        var productIds = cart.Select(x => x.ProductId).ToList();
        var products = await _context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        var updatedCart = new List<CartItem>();
        var removedAny = false;

        foreach (var item in cart)
        {
            if (!products.TryGetValue(item.ProductId, out var dbProduct))
            {
                removedAny = true;
                continue;
            }

            item.ProductName = dbProduct.Name;
            item.UnitPrice = dbProduct.Price;
            item.ImageUrl = dbProduct.ImageUrl;
            item.AvailableStock = dbProduct.Stock;

            if (item.Quantity > dbProduct.Stock || dbProduct.Stock == 0)
            {
                HasStockIssues = true;
            }

            updatedCart.Add(item);
        }

        if (removedAny)
        {
            HttpContext.Session.SaveCart(updatedCart);
            TempData["ErrorMessage"] = "Satýþtan kaldýrýlan bazý ürünler sepetinizden çýkarýldý.";
        }
        else
        {
            HttpContext.Session.SaveCart(updatedCart);
        }

        CartItems = updatedCart;
    }

    public async Task<IActionResult> OnPostAddAsync(int productId, int quantity = 1, string? returnUrl = null)
    {
        if (quantity < 1)
        {
            TempData["ErrorMessage"] = "Sepete eklenecek adet en az 1 olmalýdýr.";
            return RedirectBackOrCart(returnUrl);
        }

        var product = await _context.Products.FindAsync(productId);
        if (product == null)
        {
            TempData["ErrorMessage"] = "Ürün bulunamadý.";
            return RedirectBackOrCart(returnUrl);
        }

        if (product.Stock <= 0)
        {
            TempData["ErrorMessage"] = $"\"{product.Name}\" tükendiði için sepete eklenemez.";
            return RedirectBackOrCart(returnUrl);
        }

        var cart = HttpContext.Session.GetCart();
        var existingItem = cart.FirstOrDefault(x => x.ProductId == productId);
        var currentQty = existingItem?.Quantity ?? 0;
        var newQty = currentQty + quantity;

        if (newQty > product.Stock)
        {
            TempData["ErrorMessage"] = currentQty > 0
                ? $"\"{product.Name}\" için stokta en fazla {product.Stock} adet var (sepetinizde zaten {currentQty} adet bulunuyor)."
                : $"\"{product.Name}\" için stokta yalnýzca {product.Stock} adet bulunuyor.";
            return RedirectBackOrCart(returnUrl);
        }

        if (existingItem != null)
        {
            existingItem.Quantity = newQty;
            existingItem.ProductName = product.Name;
            existingItem.UnitPrice = product.Price;
            existingItem.ImageUrl = product.ImageUrl;
        }
        else
        {
            cart.Add(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = quantity,
                ImageUrl = product.ImageUrl
            });
        }

        // Not: Sepete eklerken veritabanýndaki stok azaltýlmaz.
        HttpContext.Session.SaveCart(cart);
        TempData["SuccessMessage"] = $"\"{product.Name}\" ({quantity} adet) sepete eklendi.";

        return RedirectBackOrCart(returnUrl);
    }

    public async Task<IActionResult> OnPostIncreaseAsync(int productId)
    {
        var cart = HttpContext.Session.GetCart();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);
        if (item == null)
            return RedirectToPage();

        var product = await _context.Products.FindAsync(productId);
        if (product == null)
        {
            cart.Remove(item);
            HttpContext.Session.SaveCart(cart);
            TempData["ErrorMessage"] = "Ürün artýk mevcut deðil, sepetten çýkarýldý.";
            return RedirectToPage();
        }

        if (item.Quantity + 1 > product.Stock)
        {
            TempData["ErrorMessage"] = $"\"{product.Name}\" için maksimum stok miktarýna ({product.Stock} adet) ulaþtýnýz.";
            return RedirectToPage();
        }

        item.Quantity += 1;
        item.UnitPrice = product.Price;
        item.ProductName = product.Name;
        item.ImageUrl = product.ImageUrl;
        HttpContext.Session.SaveCart(cart);

        return RedirectToPage();
    }

    public IActionResult OnPostDecreaseAsync(int productId)
    {
        var cart = HttpContext.Session.GetCart();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);
        if (item == null)
            return RedirectToPage();

        if (item.Quantity <= 1)
        {
            cart.Remove(item);
        }
        else
        {
            item.Quantity -= 1;
        }

        HttpContext.Session.SaveCart(cart);
        return RedirectToPage();
    }

    public IActionResult OnPostRemoveAsync(int productId)
    {
        var cart = HttpContext.Session.GetCart();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);
        if (item != null)
        {
            cart.Remove(item);
            HttpContext.Session.SaveCart(cart);
            TempData["SuccessMessage"] = $"\"{item.ProductName}\" sepetten çýkarýldý.";
        }

        return RedirectToPage();
    }

    public IActionResult OnPostClearAsync()
    {
        HttpContext.Session.ClearCart();
        TempData["SuccessMessage"] = "Sepetiniz temizlendi.";
        return RedirectToPage();
    }

    private IActionResult RedirectBackOrCart(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToPage();
    }
}