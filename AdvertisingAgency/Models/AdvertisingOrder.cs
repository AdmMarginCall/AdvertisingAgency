
using System.ComponentModel.DataAnnotations;

namespace AdvertisingAgency.Models;

public class AdvertisingOrder
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    public int ManagerId { get; set; }

    public int AdCategoryId { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = null!;

    [StringLength(1000)]
    public string? Description { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.New;

    public Client Client { get; set; } = null!;

    public Manager Manager { get; set; } = null!;

    public AdCategory AdCategory { get; set; } = null!;
}
