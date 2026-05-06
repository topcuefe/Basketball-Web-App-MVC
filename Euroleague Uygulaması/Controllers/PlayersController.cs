using Euroleague_Uygulaması.Data;
using Euroleague_Uygulaması.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Include metodu için bu şarttır!

namespace Euroleague_Uygulaması.Controllers
{
    public class PlayersController : Controller
    {
        private readonly AppDbContext _context;

        public PlayersController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Include(p => p.Team) diyerek, oyuncuları çekerken takımlarını da yanlarında getirmesini söylüyoruz.
            var players = _context.Players.Include(p => p.Team).ToList();
            return View(players);
        }

        // 1. AŞAMA: Boş formu ve takımlar listesini ekrana getir
        public IActionResult Create()
        {
            // Veritabanındaki tüm takımları al
            var teams = _context.Teams.ToList();

            // Bu takımlar listesini, formdaki açılır listeyi doldurmak için kullanacağız.
            // Verileri Controller'dan View'a taşımak için ViewBag kullanabiliriz.
            ViewBag.Teams = teams;

            return View();
        }

        // 2. AŞAMA: Formdan gelen veriyi (seçilen takım ID'si ile birlikte) kaydet
        [HttpPost]
        public IActionResult Create(Player player)
        {
            // Formdan gelen 'player' nesnesinin TeamId özelliği seçilen takımın ID'si ile dolu gelecek!
            _context.Players.Add(player); // Oyuncuyu EF Core'a ekle
            _context.SaveChanges();     // Veritabanına kaydet
            return RedirectToAction("Index"); // İşlem bitince oyuncu listesine geri dön
        }
    }
}