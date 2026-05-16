using System.ComponentModel.DataAnnotations;

namespace LuxeNail_Spa.Models
{
    public class AddAppointmentViewModel
    {
        [Required]
        public string CustomerName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string Service { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }
    }
}
