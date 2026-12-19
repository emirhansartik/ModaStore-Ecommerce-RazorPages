using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ModaStore.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [StringLength(150, ErrorMessage = "Ürün adı en fazla 150 karakter olabilir.")]
    [Display(Name = "Ürün Adı")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Fiyat zorunludur.")]
    [Range(0.01, 1000000, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Fiyat (₺)")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Stok adedi zorunludur.")]
    [Range(0, 100000, ErrorMessage = "Stok 0 veya pozitif olmalıdır.")]
    [Display(Name = "Stok")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "Ürün açıklaması zorunludur.")]
    [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string Description { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Beden bilgisi en fazla 50 karakter olabilir.")]
    [Display(Name = "Beden Seçenekleri")]
    public string? Size { get; set; }

    [StringLength(300)]
    [Display(Name = "Görsel Yolu")]
    public string? ImageUrl { get; set; }

    [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
    [Display(Name = "Kategori")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}