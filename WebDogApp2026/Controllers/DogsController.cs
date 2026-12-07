using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDogApp.Infrastructure.Data.Domain;
using WebDogApp.Infrastructure.Data;

namespace WebDogApp2026.Controllers
{
    public class DogsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DogsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Включваме и свързаната таблица Breeds (ако има такава връзка в модела)
            var applicationDbContext = _context.Dogs.Include(d => d.Breed);
            return View(await applicationDbContext.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Dog dog)
        {
            if (ModelState.IsValid)
            {
                _context.Add(dog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(dog);
        }
    }
}