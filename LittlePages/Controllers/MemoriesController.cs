
using Microsoft.AspNetCore.Mvc;
using LittlePages.Models;

namespace LittlePages.Controllers
{
    public class MemoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MemoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var memories = _context.Memories.ToList();

            return View(memories);
        }
    }
}
