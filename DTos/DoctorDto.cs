using SmartBookingSystem.Models;

namespace SmartBookingSystem.DTos
{
    public class DoctorDto
    {
        public string Name { get; set; }
        public string specialization { get; set; }
      
        public TimeSpan Startwork { get; set; }
        public TimeSpan Endwork { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
}
