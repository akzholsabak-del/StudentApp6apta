namespace StudentApp.Services;

public interface IAvatarStorageService
{
    /// <summary>Файлды тексереді. Қате болса — қате мәтіні, дұрыс болса — null.</summary>
    Task<string?> ValidateAsync(IFormFile file);

    /// <summary>Тексерілген файлды Guid атымен сақтап, wwwroot-қа қатысты жолды қайтарады.</summary>
    Task<string> SaveAsync(IFormFile file);

    /// <summary>Файлды дискіден жояды (бар болса).</summary>
    void Delete(string? relativePath);
}
