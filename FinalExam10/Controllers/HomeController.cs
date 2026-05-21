
using FinalExam10.Data;
using FinalExam10.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalExam10.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

      
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var members = await _context.Teams.ToListAsync();

            return View(members);
        }
    }
}