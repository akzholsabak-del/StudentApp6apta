namespace StudentApp.Services;

public class AvatarStorageService : IAvatarStorageService
{
    public const long MaxFileSizeBytes = 2 * 1024 * 1024; // 2 МБ

    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png" };

    private static readonly HashSet<string> AllowedContentTypes =
        new(StringComparer.OrdinalIgnoreCase) { "image/jpeg", "image/png" };

    private static readonly byte[] JpegSignature = { 0xFF, 0xD8, 0xFF };
    private static readonly byte[] PngSignature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

    private readonly IWebHostEnvironment _environment;

    public AvatarStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    private string UploadFolder => Path.Combine(_environment.WebRootPath, "uploads", "avatars");

    public async Task<string?> ValidateAsync(IFormFile file)
    {
        // 1. Бос файл
        if (file.Length == 0)
        {
            return "Таңдалған файл бос. Басқа сурет таңдаңыз.";
        }

        // 2. Өлшемі (2 МБ)
        if (file.Length > MaxFileSizeBytes)
        {
            return "Файл өлшемі 2 МБ-тан аспауы тиіс.";
        }

        // 3. Кеңейтім (белгіленген тізім бойынша)
        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
        {
            return "Тек .jpg, .jpeg және .png кеңейтімді файлдарға рұқсат етіледі.";
        }

        // 4. Клиент жіберген мазмұн түрі (Content-Type)
        if (!AllowedContentTypes.Contains(file.ContentType))
        {
            return "Файл түрі қолдау таппайды. Тек JPEG және PNG суреттері қабылданады.";
        }

        // 5. Файлдың нақты мазмұны (алғашқы байттар). Кеңейтімді өзгерту арқылы алдау мүмкін емес.
        var header = new byte[PngSignature.Length];
        int bytesRead;
        await using (var stream = file.OpenReadStream())
        {
            bytesRead = await stream.ReadAtLeastAsync(header.AsMemory(), header.Length, throwOnEndOfStream: false);
        }

        var isJpeg = StartsWith(header, bytesRead, JpegSignature);
        var isPng = StartsWith(header, bytesRead, PngSignature);
        var isPngExtension = extension.Equals(".png", StringComparison.OrdinalIgnoreCase);

        if ((isPngExtension && !isPng) || (!isPngExtension && !isJpeg))
        {
            return "Файл мазмұны кеңейтіміне сәйкес келмейді. Бұл жарамды JPEG немесе PNG суреті емес.";
        }

        return null;
    }

    public async Task<string> SaveAsync(IFormFile file)
    {
        // Клиент жіберген атау ПАЙДАЛАНЫЛМАЙДЫ: тек кеңейтім (тексерілген тізімнен) алынады.
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{extension}";

        Directory.CreateDirectory(UploadFolder);

        var fullPath = Path.Combine(UploadFolder, fileName);
        await using (var target = new FileStream(fullPath, FileMode.CreateNew))
        {
            await file.CopyToAsync(target);
        }

        // Дерекқорға wwwroot-қа қатысты жол сақталады
        return $"uploads/avatars/{fileName}";
    }

    public void Delete(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return;
        }

        // Path.GetFileName жолдың басқа бумаға шығып кетуіне (../) жол бермейді
        var fileName = Path.GetFileName(relativePath);
        var fullPath = Path.Combine(UploadFolder, fileName);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }

    private static bool StartsWith(byte[] data, int length, byte[] signature)
    {
        if (length < signature.Length)
        {
            return false;
        }

        for (var i = 0; i < signature.Length; i++)
        {
            if (data[i] != signature[i])
            {
                return false;
            }
        }

        return true;
    }
}
