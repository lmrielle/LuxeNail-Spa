using System.ComponentModel.DataAnnotations;

namespace LuxeNail_Spa.Models.Entities
{
    public class Appointment
    {
        public Guid Id { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Service { get; set; }
        public DateTime AppointmentDate { get; set; }
    }
}
