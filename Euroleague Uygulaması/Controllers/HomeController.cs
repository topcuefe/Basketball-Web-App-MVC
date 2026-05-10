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

        // PUAN DURUMU (STANDINGS) SAYFASI
        public IActionResult Standings()
        {
            var teams = _context.Teams.ToList();
            var matches = _context.Matches.ToList();

            var standings = new List<StandingViewModel>();

            foreach (var team in teams)
            {
                // Takımın hem ev sahibi hem de deplasman olduğu maçları buluyoruz
                var teamMatches = matches.Where(m => m.HomeTeamID == team.ID || m.AwayTeamID == team.ID).ToList();

                int wins = 0, losses = 0, pf = 0, pa = 0;

                foreach (var match in teamMatches)
                {
                    bool isHome = match.HomeTeamID == team.ID;
                    int scored = isHome ? match.HomeTeamScore : match.AwayTeamScore; // Takımın attığı
                    int conceded = isHome ? match.AwayTeamScore : match.HomeTeamScore; // Takımın yediği

                    pf += scored;
                    pa += conceded;

                    // Basketbolda beraberlik yoktur (Uzatmalara gider). Atılan büyükse galibiyettir.
                    if (scored > conceded) wins++;
                    else if (conceded > scored) losses++;
                }

                // Takımın karnesini listeye ekliyoruz
                standings.Add(new StandingViewModel
                {
                    TeamId = team.ID,
                    TeamName = team.TeamName,
                    LogoUrl = team.LogoUrl,
                    Played = teamMatches.Count,
                    Wins = wins,
                    Losses = losses,
                    PointsFor = pf,
                    PointsAgainst = pa
                });
            }

            // SIRALAMA ALGORİTMASI: EuroLeague'de önce Galibiyet sayısına, eşitse Averaja bakılır.
            var sortedStandings = standings
                .OrderByDescending(s => s.Wins)
                .ThenByDescending(s => s.PointDifference)
                .ThenByDescending(s => s.PointsFor)
                .ToList();

            return View(sortedStandings);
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