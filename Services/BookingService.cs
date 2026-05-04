using Microsoft.EntityFrameworkCore;
using SmartBookingSystem.DTos;
using SmartBookingSystem.Models;

namespace SmartBookingSystem.Services
{
    public class BookingService:IBookingService
    {
        SmartContext _context;
        public BookingService(SmartContext context)
        {
            _context = context;
        }
        public async Task<object>createbooking(BookingDTo dto)
        {

            var patient = await _context.patients.FindAsync(dto.UserId);
            if (patient == null)

                return ("User not found");


            bool isconflict = await _context.Bookings.AnyAsync(
               b =>
        (b.doctorid == dto.DoctorId && dto.StartTime < b.EndTime && dto.EndTime > b.StartTime));

            if (isconflict)

                return ("Time slot is already booked");


            var booking = new Booking
            {
                PatientId = dto.UserId,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                doctorid = dto.DoctorId,
                Name = dto.Name,
                Status = "Booked"
            };
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return (booking);

        }
        public List<SoltDto> GetAvailableSlots(int doctorid, DateTime date)
        {


            var doctor = _context.doctors.Find(doctorid);
            if (doctor == null)
                return null;
            if (doctor.IsAvailable = false)
                return null;
            var stratday = date.Date.Add(doctor.Startwork);
            var endday = date.Date.Add(doctor.Endwork);
            var booking = _context.Bookings.
                Where(b => b.doctorid == doctorid && b.StartTime.Date == date.Date).
                OrderBy(b => b.StartTime).ToList();

            var result = new List<SoltDto>();
            DateTime current = stratday;
            foreach (var b in booking)
            {
                if (current < b.StartTime)
                {
                    result.Add(new SoltDto


                    {
                        starttime = current,
                        endtime = b.StartTime,
                    });
                }
                current = b.EndTime;
            }
            if (current < endday)
            {
                result.Add(new SoltDto
                {
                    starttime = current,
                    endtime = endday,
                });
            }
            return (result);
        
    }

    }
}
