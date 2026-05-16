using Microsoft.EntityFrameworkCore;
using LuxeNail_Spa.Models.Entities;

namespace LuxeNail_Spa.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options)
            : base(options)
        {
        }

        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
    }
}
