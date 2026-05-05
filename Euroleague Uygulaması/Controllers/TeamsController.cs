using Euroleague_Uygulaması.Data;
using Euroleague_Uygulaması.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Euroleague_Uygulaması.Controllers
{
    public class TeamsController : Controller
    {
        private readonly AppDbContext _context;
        public TeamsController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var teams = _context.Teams.ToList();
            return View(teams);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Team team)
        {
            _context.Teams.Add(team); // Takımı EF Core'a ekle
            _context.SaveChanges();   // Veritabanına kaydet (SQL'e yaz)
            return RedirectToAction("Index"); // İşlem bitince listeye geri dön
        }
    }
}
