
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

        // Display all memories
        public IActionResult Index()
        {
            var memories = _context.Memories.ToList();

            return View(memories);
        }

        // Display the Add Memory form
        public IActionResult Create()
        {
            return View();
        }

        // Save a new memory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Memory memory)
        {
            if (ModelState.IsValid)
            {
                _context.Memories.Add(memory);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(memory);
        }

        // Display the Edit Memory form
        public IActionResult Edit(int id)
        {
            var memory = _context.Memories.Find(id);

            if (memory == null)
            {
                return NotFound();
            }

            return View(memory);
        }

        // Save edited memory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Memory memory)
        {
            if (id != memory.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Memories.Update(memory);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(memory);
        }

        // Display the Delete Confirmation page
        public IActionResult Delete(int id)
        {
            var memory = _context.Memories.Find(id);

            if (memory == null)
            {
                return NotFound();
            }

            return View(memory);
        }

        // Delete the selected memory
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var memory = _context.Memories.Find(id);

            if (memory != null)
            {
                _context.Memories.Remove(memory);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
