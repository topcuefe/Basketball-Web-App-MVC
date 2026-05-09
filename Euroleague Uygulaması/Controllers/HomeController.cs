using Euroleague_Uygulaması.Data;
using Euroleague_Uygulaması.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Euroleague_Uygulaması.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        // İŞTE ÇÖZÜM BURADA: Sınıfın içinde sadece bu TEK yapıcı metot olmalı.
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // İstatistikleri hesapla
            ViewBag.TotalTeams = _context.Teams.Count();
            ViewBag.TotalPlayers = _context.Players.Count();
            ViewBag.TotalMatches = _context.Matches.Count();

            // Son 5 maçı al
            var recentMatches = _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .OrderByDescending(m => m.MatchDate)
                .Take(5)
                .ToList();

            return View(recentMatches);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}