using System.ComponentModel.DataAnnotations;

namespace ModaStore.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Kategori adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Kategori Adı")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}