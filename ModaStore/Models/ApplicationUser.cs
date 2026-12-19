using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ModaStore.Models;

public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Varsayılan Adres")]
    public string? Address { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}