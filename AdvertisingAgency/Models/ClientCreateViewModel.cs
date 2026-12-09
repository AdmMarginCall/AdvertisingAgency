
using System.ComponentModel.DataAnnotations;

namespace AdvertisingAgency.Models;

public class ClientCreateViewModel
{
    [Required(ErrorMessage = "Введите ФИО.")]
    [StringLength(150)]
    [Display(Name = "ФИО")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите электронную почту.")]
    [EmailAddress(ErrorMessage = "Некорректная электронная почта.")]
    [StringLength(256)]
    [Display(Name = "Электронная почта")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Некорректный номер телефона.")]
    [StringLength(20)]
    [Display(Name = "Телефон")]
    public string? Phone { get; set; }

    [StringLength(250)]
    [Display(Name = "Адрес")]
    public string? Address { get; set; }

    [Required(ErrorMessage = "Введите пароль.")]
    [StringLength(100, MinimumLength = 6,
        ErrorMessage = "Пароль должен содержать от 6 до 100 символов.")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Подтвердите пароль.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password),
        ErrorMessage = "Пароли не совпадают.")]
    [Display(Name = "Подтверждение пароля")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
