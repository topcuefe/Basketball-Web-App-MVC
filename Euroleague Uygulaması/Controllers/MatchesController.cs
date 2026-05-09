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
    }
}
