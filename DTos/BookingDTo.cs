namespace SmartBookingSystem.DTos
{
    public class BookingDTo
    {
        public int UserId { get; set; }
        public string Name { get; set; }
      
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int DoctorId { get; set; }
        public string PatientName { get; set; }
        public string DoctorName { get; set; }

        public string status { get; set; }

        

    }
}
