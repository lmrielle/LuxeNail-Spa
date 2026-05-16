using System.ComponentModel.DataAnnotations;

namespace LuxeNail_Spa.Models.Entities
{
    public class Contact
    {
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Message { get; set; }
    }
}