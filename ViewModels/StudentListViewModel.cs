using StudentApp.Models;

namespace StudentApp.ViewModels;

public class StudentListViewModel
{
    public IReadOnlyList<Student> Students { get; set; } = Array.Empty<Student>();

    public string? SearchString { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 5;

    public int TotalCount { get; set; }

    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));

    public bool HasPreviousPage => PageNumber > 1;

    public bool HasNextPage => PageNumber < TotalPages;
}
