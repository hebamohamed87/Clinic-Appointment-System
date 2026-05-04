namespace SmartBookingSystem.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string specialization { get; set; }
        public List<Booking>bookings { get; set; }
        public TimeSpan Startwork { get; set; }
        public TimeSpan Endwork { get; set; }

        public bool IsAvailable { get; set; }

    }
}
