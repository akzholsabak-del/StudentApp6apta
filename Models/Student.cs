using System.ComponentModel.DataAnnotations;

namespace StudentApp.Models;

public class Student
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

    /// <summary>
    /// Аватардың wwwroot-қа қатысты жолы, мысалы: uploads/avatars/3f2a....png. Аватар жоқ болса — null.
    /// </summary>
    [StringLength(260)]
    [Display(Name = "Аватар")]
    public string? ProfileImagePath { get; set; }
}
