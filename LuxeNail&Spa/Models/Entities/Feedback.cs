using System.ComponentModel.DataAnnotations;

namespace LuxeNail_Spa.Models.Entities
{
    public class Feedback
    {
        public Guid Id { get; set; }

        [Required]
        public string Message { get; set; }
    }
}