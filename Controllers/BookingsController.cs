using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;

namespace EventEase.Controllers
{
    public class BookingsController : Controller
    {
        private readonly EventEaseDbContext _context;

        public BookingsController(EventEaseDbContext context)
        {
            _context = context;
        }

        private async Task LoadDropdowns(Booking? booking = null)
        {
            ViewBag.Clients = new SelectList(await _context.Clients.ToListAsync(), "ClientId", "FirstName", booking?.ClientId);
            ViewBag.Specialists = new SelectList(await _context.Specialists.ToListAsync(), "SpecialistId", "FirstName", booking?.SpecialistId);
            ViewBag.EventTypes = new SelectList(await _context.EventTypes.ToListAsync(), "EventTypeId", "EventTypeName", booking?.EventTypeId);
            ViewBag.Venues = new SelectList(await _context.Venues.ToListAsync(), "VenueId", "VenueName", booking?.VenueId);
        }

        private async Task LoadNameLookups()
        {
            ViewBag.ClientNames = await _context.Clients
                .ToDictionaryAsync(c => c.ClientId, c => c.FirstName + " " + c.LastName);

            ViewBag.SpecialistNames = await _context.Specialists
                .ToDictionaryAsync(s => s.SpecialistId, s => s.FirstName + " " + s.LastName);

            ViewBag.EventTypeNames = await _context.EventTypes
                .ToDictionaryAsync(e => e.EventTypeId, e => e.EventTypeName);

            ViewBag.VenueNames = await _context.Venues
                .ToDictionaryAsync(v => v.VenueId, v => v.VenueName);
        }

        public async Task<IActionResult> Index(string searchString)
        {
            var bookings = _context.Bookings.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                bookings = bookings.Where(b =>
                    b.BookingName.Contains(searchString) ||
                    b.ReferenceNumber.Contains(searchString) ||
                    b.Description.Contains(searchString) ||
                    b.Status.Contains(searchString));
            }

            ViewBag.SearchString = searchString;
            await LoadNameLookups();

            return View(await bookings.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.BookingId == id);
            if (booking == null) return NotFound();

            await LoadNameLookups();
            return View(booking);
        }

        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (string.IsNullOrWhiteSpace(booking.Status))
            {
                booking.Status = "Pending";
            }

            if (booking.EndDate < booking.StartDate)
            {
                ModelState.AddModelError("", "End date cannot be before start date.");
            }

            if (booking.VenueId.HasValue)
            {
                bool overlappingBooking = await _context.Bookings.AnyAsync(b =>
                    b.VenueId == booking.VenueId &&
                    booking.StartDate <= b.EndDate &&
                    booking.EndDate >= b.StartDate);

                if (overlappingBooking)
                {
                    ModelState.AddModelError("", "This venue is already booked for the selected dates.");
                }
            }

            if (ModelState.IsValid)
            {
                booking.ReferenceNumber = "BKG-" + DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999);

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await LoadDropdowns(booking);
            return View(booking);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            await LoadDropdowns(booking);
            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Booking booking)
        {
            if (id != booking.BookingId) return NotFound();

            if (string.IsNullOrWhiteSpace(booking.Status))
            {
                booking.Status = "Pending";
            }

            if (booking.EndDate < booking.StartDate)
            {
                ModelState.AddModelError("", "End date cannot be before start date.");
            }

            if (booking.VenueId.HasValue)
            {
                bool overlappingBooking = await _context.Bookings.AnyAsync(b =>
                    b.VenueId == booking.VenueId &&
                    booking.StartDate <= b.EndDate &&
                    booking.EndDate >= b.StartDate &&
                    b.BookingId != booking.BookingId);

                if (overlappingBooking)
                {
                    ModelState.AddModelError("", "This venue is already booked for the selected dates.");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Update(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await LoadDropdowns(booking);
            return View(booking);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.BookingId == id);
            if (booking == null) return NotFound();

            await LoadNameLookups();
            return View(booking);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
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
