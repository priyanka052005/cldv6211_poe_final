using System;
using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class Event
    {
        [Key]
        public int EventId { get; set; }

        [Required]
        public string EventName { get; set; } = string.Empty;

        public int EventTypeId { get; set; }
        public EventType? EventType { get; set; }
        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public string ReferenceNumber { get; set; } = string.Empty;

        public int ClientId { get; set; }

        public int SpecialistId { get; set; }

        public int? VenueId { get; set; }

        public string Description { get; set; } = string.Empty;
    }
}


// This model structure was developed using guidance from:
// - Microsoft Learn ASP.NET Core MVC Models
//   https://learn.microsoft.com/en-us/aspnet/mvc/overview/getting-started/introduction/adding-a-model
//
// - Microsoft Learn Entity Framework Core Modeling
//   https://learn.microsoft.com/en-us/aspnet/mvc/overview/older-versions/getting-started-with-aspnet-mvc3/cs/adding-a-model
//
// The implementation has been adapted and customised for the
// EventEase application to define data structure and relationships.
//
//References
//Rick-Anderson (2022a). Adding a Model (C#). [online] Microsoft.com. Available at: https://learn.microsoft.com/en-us/aspnet/mvc/overview/older-versions/getting-started-with-aspnet-mvc3/cs/adding-a-model [Accessed 18 Mar. 2026].
//Rick-Anderson (2022c). Adding a New Model. [online] learn.microsoft.com. Available at: https://learn.microsoft.com/en-us/aspnet/mvc/overview/getting-started/introduction/adding-a-model [Accessed 18 Mar. 2026].
