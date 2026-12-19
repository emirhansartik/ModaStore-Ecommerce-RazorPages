using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ModaStore.Models;

public class Order
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, 10000000)]
    public decimal TotalAmount { get; set; }

    [Required(ErrorMessage = "Teslimat adresi zorunludur.")]
    [StringLength(300)]
    [Display(Name = "Teslimat Adresi")]
    public string ShippingAddress { get; set; } = string.Empty;

    [StringLength(50)]
    public string Status { get; set; } = "Sipariş Alındı";

    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}