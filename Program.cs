using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<EventEaseDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<EventEaseDbContext>();

    if (!context.EventTypes.Any())
    {
        context.EventTypes.AddRange(
            new EventType { EventTypeName = "Wedding" },
            new EventType { EventTypeName = "Birthday" },
            new EventType { EventTypeName = "Conference" },
            new EventType { EventTypeName = "Corporate Event" },
            new EventType { EventTypeName = "Concert" },
            new EventType { EventTypeName = "Charity Event" },
            new EventType { EventTypeName = "Festival" },
            new EventType { EventTypeName = "Seminar / Workshop" },
            new EventType { EventTypeName = "Product Launch" },
            new EventType { EventTypeName = "Graduation" }
        );

        context.SaveChanges();
    }
}


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

//References
//tdykstra (2025). ASP.NET Core fundamentals overview. [online] Microsoft.com. Available at: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/?view=aspnetcore-10.0&tabs=macos [Accessed 18 Mar. 2026].