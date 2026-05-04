namespace SmartBookingSystem.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int PatientId { get; set; }
        public Patient patient { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; }
        public Doctor Doctor    { get; set; }
        public int doctorid { get; set; }

    }
}
