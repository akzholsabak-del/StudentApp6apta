using Microsoft.EntityFrameworkCore;
using StudentApp.Models;

namespace StudentApp.Data;

public static class DbSeeder
{
    // Пагинацияны көрсету үшін 12 студент (3 бет: 5 + 5 + 2)
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (await context.Students.AnyAsync())
        {
            return;
        }

        context.Students.AddRange(
            new Student { FirstName = "Айдос", LastName = "Серіков", Specialty = "Ақпараттық жүйелер" },
            new Student { FirstName = "Мадина", LastName = "Нұрғалиева", Specialty = "Жасанды интеллект" },
            new Student { FirstName = "Ерлан", LastName = "Қасымов", Specialty = "Информатика" },
            new Student { FirstName = "Динара", LastName = "Әбілқасым", Specialty = "Математика" },
            new Student { FirstName = "Нұрсұлтан", LastName = "Тоқтаров", Specialty = "Ақпараттық жүйелер" },
            new Student { FirstName = "Аружан", LastName = "Оразбаева", Specialty = "Жасанды интеллект" },
            new Student { FirstName = "Бекзат", LastName = "Жүнісов", Specialty = "Информатика" },
            new Student { FirstName = "Томирис", LastName = "Ахметова", Specialty = "Физика" },
            new Student { FirstName = "Данияр", LastName = "Мұратов", Specialty = "Ақпараттық жүйелер" },
            new Student { FirstName = "Сабина", LastName = "Қайратқызы", Specialty = "Математика" },
            new Student { FirstName = "Жандос", LastName = "Бекұлы", Specialty = "Информатика" },
            new Student { FirstName = "Әсел", LastName = "Темірбекова", Specialty = "Жасанды интеллект" });

        await context.SaveChangesAsync();
    }
}
