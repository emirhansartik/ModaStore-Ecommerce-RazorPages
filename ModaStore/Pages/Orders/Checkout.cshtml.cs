using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ModaStore.Data;
using ModaStore.Helpers;
using ModaStore.Models;

namespace ModaStore.Pages.Orders;

[Authorize]
public class CheckoutModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CheckoutModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public List<CartItem> CartItems { get; set; } = new();
    public int TotalQuantity => CartItems.Sum(x => x.Quantity);
    public decimal TotalAmount => CartItems.Sum(x => x.UnitPrice * x.Quantity);

    public class InputModel
    {
        [Required(ErrorMessage = "Teslimat adresi zorunludur.")]
        [StringLength(300, ErrorMessage = "Teslimat adresi en fazla 300 karakter olabilir.")]
        [Display(Name = "Teslimat Adresi")]
        public string ShippingAddress { get; set; } = string.Empty;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var loaded = await LoadAndValidateCartAsync();
        if (!loaded)
            return RedirectToPage("/Cart/Index");

        var user = await _userManager.GetUserAsync(User);
        if (user != null && !string.IsNullOrWhiteSpace(user.Address))
        {
            Input.ShippingAddress = user.Address;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var loaded = await LoadAndValidateCartAsync();
        if (!loaded)
            return RedirectToPage("/Cart/Index");

        if (!ModelState.IsValid)
            return Page();

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
            return Challenge();

        var cart = HttpContext.Session.GetCart();
        if (!cart.Any())
        {
            TempData["ErrorMessage"] = "Sepetiniz boþ olduðu için sipariþ oluþturulamadý.";
            return RedirectToPage("/Cart/Index");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var productIds = cart.Select(x => x.ProductId).Distinct().ToList();
            var dbProducts = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            var orderDetails = new List<OrderDetail>();
            decimal totalAmount = 0;

            // Sipariþ oluþturulmadan hemen önce son stok ve fiyat kontrolü
            foreach (var item in cart)
            {
                if (item.Quantity < 1)
                {
                    await transaction.RollbackAsync();
                    TempData["ErrorMessage"] = "Sepette geçersiz ürün adedi tespit edildi.";
                    return RedirectToPage("/Cart/Index");
                }

                if (!dbProducts.TryGetValue(item.ProductId, out var product))
                {
                    await transaction.RollbackAsync();
                    TempData["ErrorMessage"] = $"\"{item.ProductName}\" ürünü artýk satýþta deðil. Lütfen sepetinizi güncelleyin.";
                    return RedirectToPage("/Cart/Index");
                }

                if (product.Stock < item.Quantity)
                {
                    await transaction.RollbackAsync();
                    TempData["ErrorMessage"] = $"\"{product.Name}\" için yeterli stok yok (mevcut: {product.Stock} adet, istenen: {item.Quantity} adet).";
                    return RedirectToPage("/Cart/Index");
                }

                // Sipariþ anýndaki fiyat veritabanýndan okunup OrderDetail'e kopyalanýr
                orderDetails.Add(new OrderDetail
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });

                totalAmount += product.Price * item.Quantity;

                // Satýn alýnan adet kadar stok düþülür
                product.Stock -= item.Quantity;
            }

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                TotalAmount = totalAmount,
                ShippingAddress = Input.ShippingAddress.Trim(),
                Status = "Sipariþ Alýndý",
                OrderDetails = orderDetails
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            // Sipariþ baþarýyla kaydedildikten sonra Session sepeti temizlenir
            HttpContext.Session.ClearCart();

            TempData["SuccessMessage"] = $"#{order.Id} numaralý sipariþiniz baþarýyla oluþturuldu.";
            return RedirectToPage("/Orders/Details", new { id = order.Id });
        }
        catch
        {
            await transaction.RollbackAsync();
            TempData["ErrorMessage"] = "Sipariþ kaydedilirken beklenmeyen bir hata oluþtu. Lütfen tekrar deneyin.";
            return RedirectToPage("/Cart/Index");
        }
    }

    private async Task<bool> LoadAndValidateCartAsync()
    {
        var cart = HttpContext.Session.GetCart();
        if (!cart.Any())
        {
            TempData["ErrorMessage"] = "Sipariþ oluþturmak için önce sepetinize ürün eklemelisiniz.";
            return false;
        }

        var productIds = cart.Select(x => x.ProductId).Distinct().ToList();
        var products = await _context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        var validItems = new List<CartItem>();

        foreach (var item in cart)
        {
            if (!products.TryGetValue(item.ProductId, out var dbProduct))
            {
                TempData["ErrorMessage"] = $"\"{item.ProductName}\" ürünü artýk satýþta deðil. Lütfen sepetinizi kontrol edin.";
                return false;
            }

            if (item.Quantity < 1 || item.Quantity > dbProduct.Stock)
            {
                TempData["ErrorMessage"] = $"\"{dbProduct.Name}\" için stok yetersiz (mevcut: {dbProduct.Stock} adet, sepetteki: {item.Quantity} adet).";
                return false;
            }

            item.ProductName = dbProduct.Name;
            item.UnitPrice = dbProduct.Price;
            item.ImageUrl = dbProduct.ImageUrl;
            item.AvailableStock = dbProduct.Stock;
            validItems.Add(item);
        }

        CartItems = validItems;
        return true;
    }
}