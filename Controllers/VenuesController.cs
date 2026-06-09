using Azure.Storage.Blobs;
using EventEase.Data;
using EventEase.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{
    public class VenuesController : Controller
    {
        private readonly EventEaseDbContext _context;
        private readonly IConfiguration _configuration;

        public VenuesController(EventEaseDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            var venues = from v in _context.Venues
                         select v;

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                venues = venues.Where(v =>
                    v.VenueName.Contains(searchString) ||
                    v.Location.Contains(searchString) ||
                    v.Capacity.ToString().Contains(searchString) ||
                    v.VenueId.ToString().Contains(searchString)
                );
            }

            return View(await venues.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venues
                .FirstOrDefaultAsync(m => m.VenueId == id);

            if (venue == null)
            {
                return NotFound();
            }

            return View(venue);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Venue venue, IFormFile? imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                venue.ImageUrl = await UploadImageToBlob(imageFile);
            }

            if (ModelState.IsValid)
            {
                _context.Add(venue);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Venue created successfully.";
                return RedirectToAction(nameof(Index));
            }

            return View(venue);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venues.FindAsync(id);

            if (venue == null)
            {
                return NotFound();
            }

            return View(venue);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Venue venue, IFormFile? imageFile)
        {
            if (id != venue.VenueId)
            {
                return NotFound();
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                venue.ImageUrl = await UploadImageToBlob(imageFile);
            }
            else
            {
                var existingVenue = await _context.Venues
                    .AsNoTracking()
                    .FirstOrDefaultAsync(v => v.VenueId == id);

                if (existingVenue != null)
                {
                    venue.ImageUrl = existingVenue.ImageUrl;
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(venue);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Venue updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VenueExists(venue.VenueId))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(venue);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venues
                .FirstOrDefaultAsync(m => m.VenueId == id);

            if (venue == null)
            {
                return NotFound();
            }

            return View(venue);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hasBookings = await _context.Bookings
                .AnyAsync(b => b.VenueId == id);

            if (hasBookings)
            {
                TempData["ErrorMessage"] = "This venue cannot be deleted because it is linked to an active booking.";
                return RedirectToAction(nameof(Index));
            }

            var venue = await _context.Venues.FindAsync(id);

            if (venue != null)
            {
                _context.Venues.Remove(venue);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Venue deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<string> UploadImageToBlob(IFormFile imageFile)
        {
            string connectionString = _configuration["AzureStorage:ConnectionString"];
            string containerName = _configuration["AzureStorage:ContainerName"];

            var blobOptions = new BlobClientOptions(BlobClientOptions.ServiceVersion.V2021_12_02);

            BlobContainerClient containerClient = new BlobContainerClient(
                connectionString,
                containerName,
                blobOptions
            );

            await containerClient.CreateIfNotExistsAsync(
              Azure.Storage.Blobs.Models.PublicAccessType.Blob
             );

            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);

            BlobClient blobClient = containerClient.GetBlobClient(fileName);

            using (var stream = imageFile.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, overwrite: true);
            }

            return blobClient.Uri.ToString();
        }

        private bool VenueExists(int id)
        {
            return _context.Venues.Any(e => e.VenueId == id);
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

//CODE ATTRIBUTION

//The following sources were used during the development of this ASP.NET Core MVC application:

//ASP.NET Core MVC CRUD Functionality:
//Microsoft Learn
//https://learn.microsoft.com/en-us/aspnet/core/data/ef-mvc/crud?view=aspnetcore-10.0

//Azure Blob Storage Upload Functionality:
//Microsoft Learn
//https://learn.microsoft.com/en-us/azure/storage/blobs/storage-blob-upload

//Azure Blob Storage Introduction:
//Microsoft Learn
//https://learn.microsoft.com/en-us/azure/storage/blobs/storage-blobs-introduction

//Azure Blob Storage .NET Quickstart:
//Microsoft Learn
//https://learn.microsoft.com/en-us/azure/storage/blobs/storage-quickstart-blobs-dotnet

//Azure BlobClient Upload Method:
//Microsoft Learn
//https://learn.microsoft.com/en-us/dotnet/api/azure.storage.blobs.blobclient.upload

//Azure Storage Explorer:
//Microsoft Azure
//https://azure.microsoft.com/en-us/products/storage/storage-explorer/

//Azure AI Search Documentation:
//Microsoft Learn
//https://learn.microsoft.com/en-us/azure/search/search-what-is-azure-search
