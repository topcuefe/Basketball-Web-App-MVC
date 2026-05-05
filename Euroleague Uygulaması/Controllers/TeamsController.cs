using Euroleague_Uygulaması.Data;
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
    }
}
