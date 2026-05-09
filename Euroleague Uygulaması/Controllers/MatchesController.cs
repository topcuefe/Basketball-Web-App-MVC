using Euroleague_Uygulaması.Data;
using Euroleague_Uygulaması.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Include için şart!

namespace Euroleague_Uygulaması.Controllers
{
    [Authorize]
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
        
        // 1. AŞAMA: Boş formu ve takımlar listesini (Açılır liste için) ekrana getir
        public IActionResult Create()
        {
            ViewBag.Teams = _context.Teams.ToList();
            return View();
        }

        // 2. AŞAMA: Formdan gelen verileri kaydet ve genel skoru otomatik hesapla!
        [HttpPost]
        public IActionResult Create(Match match)
        {
            // C# Gücü: Çeyrek skorlarını toplayıp genel maç skorunu arka planda belirliyoruz!
            match.HomeTeamScore = match.Q1HomeScore + match.Q2HomeScore + match.Q3HomeScore + match.Q4HomeScore + match.OTHomeScore;
            match.AwayTeamScore = match.Q1AwayScore + match.Q2AwayScore + match.Q3AwayScore + match.Q4AwayScore + match.OTAwayScore;

            _context.Matches.Add(match);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // 1. AŞAMA: Düzenlenecek maçı bul ve formu dolu getir
        public IActionResult Edit(int id)
        {
            var match = _context.Matches.Find(id);
            if (match == null)
            {
                return NotFound();
            }

            // Açılır listeler (Dropdown) için takımları tekrar sayfaya gönderiyoruz
            ViewBag.Teams = _context.Teams.ToList();
            return View(match);
        }

        // 2. AŞAMA: Formdan gelen güncel veriyi kaydet ve SKORU YENİDEN HESAPLA
        [HttpPost]
        public IActionResult Edit(Match match)
        {
            // C# Gücü: Kullanıcı çeyrek skorunu değiştirmiş olabilir, toplamı baştan hesaplıyoruz!
            match.HomeTeamScore = match.Q1HomeScore + match.Q2HomeScore + match.Q3HomeScore + match.Q4HomeScore + match.OTHomeScore;
            match.AwayTeamScore = match.Q1AwayScore + match.Q2AwayScore + match.Q3AwayScore + match.Q4AwayScore + match.OTAwayScore;

            _context.Matches.Update(match);  // Maçı güncelle
            _context.SaveChanges();          // Veritabanına yaz
            return RedirectToAction("Index"); // Fikstüre dön
        }

        // 1. AŞAMA: Silinecek maçı bul ve onay sayfasına gönder
        public IActionResult Delete(int id)
        {
            // Maçın kime ait olduğunu ekranda göstermek için Ev Sahibi ve Deplasman takımlarını Include ile çekiyoruz.
            var match = _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .FirstOrDefault(m => m.ID == id);

            if (match == null)
            {
                return NotFound();
            }
            return View(match);
        }

        // 2. AŞAMA: Onay butonuna basıldığında maçı kalıcı olarak sil
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var match = _context.Matches.Find(id);
            if (match != null)
            {
                _context.Matches.Remove(match);  // Maçı EF Core'dan sil
                _context.SaveChanges();          // Değişikliği SQL'e yansıt
            }
            return RedirectToAction("Index"); // Fikstüre geri dön
        }
    }
}
