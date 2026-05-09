using Microsoft.AspNetCore.Mvc;
using Euroleague_Uygulaması.Data;
using Euroleague_Uygulaması.Models;
using Microsoft.EntityFrameworkCore; // Include için şart!

namespace Euroleague_Uygulaması.Controllers
{
    public class MatchesController : Controller
    {
        private readonly AppDbContext _context;

        public MatchesController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Hem Ev Sahibi (HomeTeam) hem de Deplasman (AwayTeam) bilgilerini dahil ediyoruz
            var matches = _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .OrderByDescending(m => m.MatchDate) // Maçları tarihe göre yeniden eskiye sıralayalım
                .ToList();

            return View(matches);
        }
    }
}
