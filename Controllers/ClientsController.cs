using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;

namespace EventEase.Controllers
{
    public class ClientsController : Controller
    {
        private readonly EventEaseDbContext _context;

        public ClientsController(EventEaseDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Specialists = new SelectList(await _context.Specialists.ToListAsync(), "SpecialistId", "FirstName");
            return View(await _context.Clients.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Client client)
        {
            if (ModelState.IsValid)
            {
                _context.Clients.Add(client);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Specialists = new SelectList(await _context.Specialists.ToListAsync(), "SpecialistId", "FirstName");
            return View("Index", await _context.Clients.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var client = await _context.Clients.FirstOrDefaultAsync(c => c.ClientId == id);
            if (client == null) return NotFound();

            return View(client);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var client = await _context.Clients.FindAsync(id);
            if (client == null) return NotFound();

            ViewBag.Specialists = new SelectList(await _context.Specialists.ToListAsync(), "SpecialistId", "FirstName", client.SpecialistId);
            return View(client);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Client client)
        {
            if (id != client.ClientId) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(client);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Specialists = new SelectList(await _context.Specialists.ToListAsync(), "SpecialistId", "FirstName", client.SpecialistId);
            return View(client);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var client = await _context.Clients.FirstOrDefaultAsync(c => c.ClientId == id);
            if (client == null) return NotFound();

            return View(client);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client != null)
            {
                _context.Clients.Remove(client);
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
