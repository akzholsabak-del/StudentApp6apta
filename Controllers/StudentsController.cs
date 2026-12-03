using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApp.Data;
using StudentApp.Models;
using StudentApp.Services;
using StudentApp.ViewModels;

namespace StudentApp.Controllers;

public class StudentsController : Controller
{
    private const int PageSize = 5;

    private readonly ApplicationDbContext _context;
    private readonly IAvatarStorageService _avatars;
    private readonly ILogger<StudentsController> _logger;

    public StudentsController(
        ApplicationDbContext context,
        IAvatarStorageService avatars,
        ILogger<StudentsController> logger)
    {
        _context = context;
        _avatars = avatars;
        _logger = logger;
    }

    // GET: Students?searchString=ай&pageNumber=2
    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
    {
        var query = _context.Students.AsNoTracking();

        // Іздеу: аты, тегі немесе мамандығы бойынша. Бос жол болса — барлық жазба.
        var term = searchString?.Trim();
        if (!string.IsNullOrEmpty(term))
        {
            query = query.Where(s =>
                s.FirstName.Contains(term) ||
                s.LastName.Contains(term) ||
                s.Specialty.Contains(term));
        }

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));

        // Бет нөмірі 1-ден кем және соңғы беттен артық болмауы тиіс
        pageNumber = Math.Clamp(pageNumber, 1, totalPages);

        // Skip алдында тұрақты OrderBy
        var students = await query
            .OrderBy(s => s.Id)
            .Skip((pageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var model = new StudentListViewModel
        {
            Students = students,
            SearchString = term,
            PageNumber = pageNumber,
            PageSize = PageSize,
            TotalCount = totalCount
        };

        return View(model);
    }

    // GET: Students/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var student = await _context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (student == null)
        {
            return NotFound();
        }

        return View(student);
    }

    // GET: Students/Create
    public IActionResult Create()
    {
        return View(new StudentFormViewModel());
    }

    // POST: Students/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentFormViewModel model)
    {
        var avatar = model.Avatar;
        var hasAvatar = HasFile(avatar);

        if (hasAvatar)
        {
            var error = await _avatars.ValidateAsync(avatar!);
            if (error != null)
            {
                ModelState.AddModelError(nameof(model.Avatar), error);
            }
        }

        // Қате болса студент жазбасы сақталмайды, форма қайта көрсетіледі
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? savedPath = null;
        try
        {
            if (hasAvatar)
            {
                savedPath = await _avatars.SaveAsync(avatar!);
            }

            var student = new Student
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                Specialty = model.Specialty.Trim(),
                ProfileImagePath = savedPath
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex) when (ex is DbUpdateException or IOException)
        {
            _logger.LogError(ex, "Студентті сақтау кезінде қате шықты");
            _avatars.Delete(savedPath); // дерекқорға түспеген файлды қалдырмаймыз
            ModelState.AddModelError(string.Empty, "Студентті сақтау мүмкін болмады. Қайталап көріңіз.");
            return View(model);
        }

        TempData["Success"] = "Студент сәтті қосылды.";
        return RedirectToAction(nameof(Index));
    }

    // GET: Students/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var student = await _context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (student == null)
        {
            return NotFound();
        }

        return View(new StudentFormViewModel
        {
            Id = student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            Specialty = student.Specialty,
            ProfileImagePath = student.ProfileImagePath
        });
    }

    // POST: Students/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StudentFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
        if (student == null)
        {
            return NotFound();
        }

        // Ағымдағы жол ҚАЙ ЖАҒДАЙДА да дерекқордан алынады (жасырын өріске сенбейміз)
        model.ProfileImagePath = student.ProfileImagePath;

        var avatar = model.Avatar;
        var hasAvatar = HasFile(avatar);

        if (hasAvatar)
        {
            var error = await _avatars.ValidateAsync(avatar!);
            if (error != null)
            {
                ModelState.AddModelError(nameof(model.Avatar), error);
            }
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var oldPath = student.ProfileImagePath;
        string? newPath = null;

        try
        {
            student.FirstName = model.FirstName.Trim();
            student.LastName = model.LastName.Trim();
            student.Specialty = model.Specialty.Trim();

            if (hasAvatar)
            {
                newPath = await _avatars.SaveAsync(avatar!);
                student.ProfileImagePath = newPath;
            }
            else if (model.RemoveAvatar)
            {
                student.ProfileImagePath = null;
            }

            await _context.SaveChangesAsync();
        }
        catch (Exception ex) when (ex is DbUpdateException or IOException)
        {
            _logger.LogError(ex, "Студентті жаңарту кезінде қате шықты (Id = {Id})", id);
            _avatars.Delete(newPath);
            ModelState.AddModelError(string.Empty, "Өзгерістерді сақтау мүмкін болмады. Қайталап көріңіз.");
            return View(model);
        }

        // Дерекқор сәтті жаңарғаннан кейін ғана ескі файл жойылады
        if (oldPath != student.ProfileImagePath)
        {
            _avatars.Delete(oldPath);
        }

        TempData["Success"] = "Өзгерістер сақталды.";
        return RedirectToAction(nameof(Index));
    }

    // GET: Students/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var student = await _context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (student == null)
        {
            return NotFound();
        }

        return View(student);
    }

    // POST: Students/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student != null)
        {
            var path = student.ProfileImagePath;
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            _avatars.Delete(path);
            TempData["Success"] = "Студент жойылды.";
        }

        return RedirectToAction(nameof(Index));
    }

    // Браузер файл таңдалмаса да бос бөлік (файл аты жоқ, өлшемі 0) жіберуі мүмкін — оны файл деп санамаймыз
    private static bool HasFile(IFormFile? file)
    {
        return file != null && !(file.Length == 0 && string.IsNullOrEmpty(file.FileName));
    }
}
