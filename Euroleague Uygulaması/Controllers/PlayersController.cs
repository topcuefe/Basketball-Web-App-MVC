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
    }
}