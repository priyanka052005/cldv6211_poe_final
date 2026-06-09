using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;

namespace EventEase.Controllers
{
    public class EventsController : Controller
    {
        private readonly EventEaseDbContext _context;

        public EventsController(EventEaseDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            var events = from e in _context.Events
                         select e;

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                events = events.Where(e =>
                    (e.ReferenceNumber != null && e.ReferenceNumber.Contains(searchString)) ||
                    e.EventId.ToString().Contains(searchString) ||
                    e.EventTypeId.ToString().Contains(searchString) ||
                    e.VenueId.ToString().Contains(searchString) ||
                    e.ClientId.ToString().Contains(searchString) ||
                    e.SpecialistId.ToString().Contains(searchString));
            }

            return View(await events.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var eventItem = await _context.Events.FirstOrDefaultAsync(e => e.EventId == id);
            if (eventItem == null) return NotFound();

            return View(eventItem);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Clients = new SelectList(await _context.Clients.ToListAsync(), "ClientId", "FirstName");
            ViewBag.Specialists = new SelectList(await _context.Specialists.ToListAsync(), "SpecialistId", "FirstName");
            ViewBag.EventTypes = new SelectList(await _context.EventTypes.ToListAsync(), "EventTypeId", "EventTypeName");
            ViewBag.Venues = new SelectList(await _context.Venues.ToListAsync(), "VenueId", "VenueName");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event eventItem)
        {
            if (ModelState.IsValid)
            {
                eventItem.ReferenceNumber = "EVT-" + DateTime.Now.ToString("yyyyMMddHHmmss");

                _context.Add(eventItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clients = new SelectList(await _context.Clients.ToListAsync(), "ClientId", "FirstName", eventItem.ClientId);
            ViewBag.Specialists = new SelectList(await _context.Specialists.ToListAsync(), "SpecialistId", "FirstName", eventItem.SpecialistId);
            ViewBag.EventTypes = new SelectList(await _context.EventTypes.ToListAsync(), "EventTypeId", "EventTypeName", eventItem.EventTypeId);
            ViewBag.Venues = new SelectList(await _context.Venues.ToListAsync(), "VenueId", "VenueName", eventItem.VenueId);

            return View(eventItem);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var eventItem = await _context.Events.FindAsync(id);
            if (eventItem == null) return NotFound();

            ViewBag.Clients = new SelectList(await _context.Clients.ToListAsync(), "ClientId", "FirstName", eventItem.ClientId);
            ViewBag.Specialists = new SelectList(await _context.Specialists.ToListAsync(), "SpecialistId", "FirstName", eventItem.SpecialistId);
            ViewBag.EventTypes = new SelectList(await _context.EventTypes.ToListAsync(), "EventTypeId", "EventTypeName", eventItem.EventTypeId);
            ViewBag.Venues = new SelectList(await _context.Venues.ToListAsync(), "VenueId", "VenueName", eventItem.VenueId);

            return View(eventItem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Event eventItem)
        {
            if (id != eventItem.EventId) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(eventItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clients = new SelectList(await _context.Clients.ToListAsync(), "ClientId", "FirstName", eventItem.ClientId);
            ViewBag.Specialists = new SelectList(await _context.Specialists.ToListAsync(), "SpecialistId", "FirstName", eventItem.SpecialistId);
            ViewBag.EventTypes = new SelectList(await _context.EventTypes.ToListAsync(), "EventTypeId", "EventTypeName", eventItem.EventTypeId);
            ViewBag.Venues = new SelectList(await _context.Venues.ToListAsync(), "VenueId", "VenueName", eventItem.VenueId);

            return View(eventItem);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var eventItem = await _context.Events.FirstOrDefaultAsync(e => e.EventId == id);
            if (eventItem == null) return NotFound();

            return View(eventItem);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventItem = await _context.Events.FindAsync(id);

            if (eventItem != null)
            {
                _context.Events.Remove(eventItem);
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
