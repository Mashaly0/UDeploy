using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using University.Models;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // ÌáÈ ÃÍÏË ÇáßæÑÓÇÊ (Ãæ ßá ÇáßæÑÓÇÊ) áÚÑÖåÇ Ýí ÇáÕÝÍÉ ÇáÑÆíÓíÉ
        var courses = await _context.Courses
            .OrderByDescending(c => c.Id)
            .ToListAsync();

        return View(courses);
    }
    public async Task<IActionResult> About()
    {
        return View();
    }
}
