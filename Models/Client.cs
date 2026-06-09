using System;
using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class Client
    {
        [Key]
        public int ClientId { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public string PhoneNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string IDNumber { get; set; } = string.Empty;

        public int SpecialistId { get; set; }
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
