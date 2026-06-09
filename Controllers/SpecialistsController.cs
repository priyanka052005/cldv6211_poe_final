using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;

namespace EventEase.Controllers
{
    public class SpecialistsController : Controller
    {
        private readonly EventEaseDbContext _context;

        public SpecialistsController(EventEaseDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Specialists.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var specialist = await _context.Specialists.FirstOrDefaultAsync(s => s.SpecialistId == id);
            if (specialist == null) return NotFound();

            return View(specialist);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Specialist specialist)
        {
            if (ModelState.IsValid)
            {
                _context.Add(specialist);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(specialist);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var specialist = await _context.Specialists.FindAsync(id);
            if (specialist == null) return NotFound();

            return View(specialist);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Specialist specialist)
        {
            if (id != specialist.SpecialistId) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(specialist);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(specialist);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var specialist = await _context.Specialists.FirstOrDefaultAsync(s => s.SpecialistId == id);
            if (specialist == null) return NotFound();

            return View(specialist);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var specialist = await _context.Specialists.FindAsync(id);
            if (specialist != null)
            {
                _context.Specialists.Remove(specialist);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

// Source: Microsoft Learn
// URL: https://learn.microsoft.com/en-us/aspnet/core/data/ef-mvc/crud?view=aspnetcore-10.0&viewFallbackFrom=aspnetcore-
// Description: Used as a guide for implementing CRUD operations in this controller

//References
//tdykstra(2024).Tutorial: Implement CRUD Functionality - ASP.NET MVC with EF Core. [online] Microsoft.com.Available at: https://learn.microsoft.com/en-us/aspnet/core/data/ef-mvc/crud?view=aspnetcore-10.0&viewFallbackFrom=aspnetcore- [Accessed 18 Mar. 2026].//
//Codecademy (2025). What is CRUD? Explained. [online] Codecademy. Available at: https://www.codecademy.com/article/what-is-crud-explained [Accessed 18 Mar. 2026].
//Rick-Anderson (2022). Adding a New Controller. [online] learn.microsoft.com. Available at: https://learn.microsoft.com/en-us/aspnet/mvc/overview/getting-started/introduction/adding-a-controller [Accessed 18 Mar. 2026].
