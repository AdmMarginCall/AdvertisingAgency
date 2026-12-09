
using System.ComponentModel.DataAnnotations;

namespace AdvertisingAgency.Models;

public class AdCategory
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }

    public ICollection<AdvertisingOrder> Orders { get; set; }
        = new List<AdvertisingOrder>();
}
