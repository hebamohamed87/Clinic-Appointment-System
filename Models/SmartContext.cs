

using Microsoft.EntityFrameworkCore;

namespace SmartBookingSystem.Models
{
    public class SmartContext :DbContext
    {
        public SmartContext(DbContextOptions<SmartContext> options):base(options) 
        { }   
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Patient> patients { get; set; }
        public DbSet<TimeSlot> timeSlots { get; set; }
        public DbSet<Doctor> doctors { get; set; }

    }
}
