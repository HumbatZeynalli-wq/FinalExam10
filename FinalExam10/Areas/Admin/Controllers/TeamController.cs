using FinalExam10.Data;
using FinalExam10.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalExam10.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TeamController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public TeamController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Teams.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var team = await _context.Teams.FirstOrDefaultAsync(m => m.Id == id);
            if (team == null) return NotFound();
            return View(team);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Team team)
        {
            if (!ModelState.IsValid) return View(team);

            if (team.ImageFile != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(team.ImageFile.FileName);
                string path = Path.Combine(_env.WebRootPath, "assets/images", fileName);

                using (FileStream stream = new FileStream(path, FileMode.Create))
                {
                    await team.ImageFile.CopyToAsync(stream);
                }
                team.ImageUrl = fileName;
            }

            _context.Teams.Add(team);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.Teams.FindAsync(id);
            if (data == null) return NotFound();

            if (!string.IsNullOrEmpty(data.ImageUrl))
            {
                string path = Path.Combine(_env.WebRootPath, "assets/images", data.ImageUrl);
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            }

            _context.Teams.Remove(data);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}