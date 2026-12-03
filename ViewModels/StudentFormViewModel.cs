using System.ComponentModel.DataAnnotations;

namespace StudentApp.ViewModels;

public class StudentFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Аты міндетті")]
    [StringLength(50, ErrorMessage = "Аты 50 таңбадан аспауы тиіс")]
    [Display(Name = "Аты")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тегі міндетті")]
    [StringLength(50, ErrorMessage = "Тегі 50 таңбадан аспауы тиіс")]
    [Display(Name = "Тегі")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Мамандығы міндетті")]
    [StringLength(100, ErrorMessage = "Мамандығы 100 таңбадан аспауы тиіс")]
    [Display(Name = "Мамандығы")]
    public string Specialty { get; set; } = string.Empty;

    // Аватар міндетті емес. Nullable болғандықтан [Required] автоматты түрде қосылмайды.
    [Display(Name = "Аватар (JPG немесе PNG, ең көбі 2 МБ)")]
    public IFormFile? Avatar { get; set; }

    [Display(Name = "Ағымдағы аватарды жою")]
    public bool RemoveAvatar { get; set; }

    // Тек көрсету үшін. Серверде бұл мән формадан ОҚЫЛМАЙДЫ, дерекқордан алынады.
    public string? ProfileImagePath { get; set; }
}
