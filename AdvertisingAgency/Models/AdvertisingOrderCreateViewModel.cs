
using System.ComponentModel.DataAnnotations;

namespace AdvertisingAgency.Models;

public class AdvertisingOrderCreateViewModel
{
    [Range(1, int.MaxValue,
        ErrorMessage = "Выберите клиента.")]
    [Display(Name = "Клиент")]
    public int ClientId { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Выберите категорию рекламы.")]
    [Display(Name = "Категория рекламы")]
    public int AdCategoryId { get; set; }

    [Required(ErrorMessage = "Введите название заказа.")]
    [StringLength(200)]
    [Display(Name = "Название заказа")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Дата начала")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Дата окончания")]
    public DateTime EndDate { get; set; } =
        DateTime.Today.AddDays(7);
}
