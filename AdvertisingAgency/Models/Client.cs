
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace AdvertisingAgency.Models;

public class Client
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = null!;

    [Required]
    [StringLength(150)]
    public string FullName { get; set; } = null!;

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    public IdentityUser User { get; set; } = null!;

    public ICollection<AdvertisingOrder> Orders { get; set; }
        = new List<AdvertisingOrder>();
}
