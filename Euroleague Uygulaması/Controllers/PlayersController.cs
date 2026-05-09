using Euroleague_Uygulaması.Data;
using Euroleague_Uygulaması.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Include metodu için bu şarttır!

namespace Euroleague_Uygulaması.Controllers
{
    [Authorize]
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

        // 1. AŞAMA: Düzenlenecek oyuncuyu bul ve formu dolu getir
        public IActionResult Edit(int id)
        {
            var player = _context.Players.Find(id);
            if (player == null)
            {
                return NotFound();
            }

            // Açılır liste (Dropdown) için takımları tekrar sayfaya göndermeliyiz!
            ViewBag.Teams = _context.Teams.ToList();

            return View(player);
        }

        // 2. AŞAMA: Formdan gelen güncel veriyi kaydet
        [HttpPost]
        public IActionResult Edit(Player player)
        {
            _context.Players.Update(player);  // Oyuncuyu güncelle
            _context.SaveChanges();           // Veritabanına kaydet
            return RedirectToAction("Index"); // Listeye dön
        }

        // 1. AŞAMA: Silinecek oyuncuyu bul ve onay sayfasına gönder
        public IActionResult Delete(int id)
        {
            // Ekranda takım adını da göstermek istediğimiz için Include kullanıyoruz.
            // Find(id) metodu Include ile birlikte kullanılamadığı için FirstOrDefault yapısını kullanıyoruz.
            var player = _context.Players.Include(p => p.Team).FirstOrDefault(p => p.ID == id);

            if (player == null)
            {
                return NotFound();
            }
            return View(player);
        }

        // 2. AŞAMA: Onay butonuna basıldığında oyuncuyu kalıcı olarak sil
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var player = _context.Players.Find(id);
            if (player != null)
            {
                _context.Players.Remove(player); // Oyuncuyu EF Core'dan sil
                _context.SaveChanges();          // Değişikliği veritabanına yansıt
            }
            return RedirectToAction("Index"); // Listeye geri dön
        }
    }
}