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

        // 1. Aşama: Tıklanan takımı bul ve dolu formu ekrana getir
        public IActionResult Edit(int id)
        {
            var team = _context.Teams.Find(id); // ID'ye göre veritabanından bul
            if (team == null)
            {
                return NotFound(); // Eğer takım yoksa 404 Hata Sayfası döndür
            }
            return View(team); // Takımı sayfaya gönder
        }

        // 2. Aşama: Formdan gelen güncel veriyi veritabanına kaydet
        [HttpPost]
        public IActionResult Edit(Team team)
        {
            _context.Teams.Update(team); // Takımı EF Core'da güncelle
            _context.SaveChanges();      // Veritabanına yaz
            return RedirectToAction("Index"); // Listeye geri dön
        }
    }
}
