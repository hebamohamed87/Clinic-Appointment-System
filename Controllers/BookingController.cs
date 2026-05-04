using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBookingSystem.DTos;
using SmartBookingSystem.Models;
using SmartBookingSystem.Services;
using System.Numerics;

namespace SmartBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        SmartContext _context;
        private readonly IBookingService _service;


        public BookingController(SmartContext context, IBookingService service)
        {
            _context = context;
            _service= service;
        }
        [HttpGet]
        public IActionResult Get()
        {
            var bookings = _context.Bookings.Include(i=>i.Doctor).Include(p=>p.patient)


                 .Select(b => new BookingDTo
                 {
                  Name=b.Name,
                  DoctorId=b.doctorid,
                  UserId=b.PatientId,
                     PatientName = b.patient.Name,
                     DoctorName = b.Doctor.Name,
                     StartTime = b.StartTime,
                     EndTime = b.EndTime,
                     status = b.Status
                 }).ToList();
            return Ok(bookings);
        }
        [HttpPost]
        public async Task<IActionResult> Create(BookingDTo dto)
        {


            var booking =
              await _service.createbooking(dto);
            if (booking is string)
            { return BadRequest(booking); }
           

            return Ok(booking);

        }
        [HttpDelete("{id}")]
        public IActionResult delete(int id)
        {
            var booking = _context.Bookings.FirstOrDefault(b => b.Id == id);

            if (booking == null)
                return NotFound("Booking not found");
            _context.Remove(booking);
            _context.SaveChanges();
            return Ok();
        }

        [HttpGet("available")]
        public IActionResult GetAviliablesolt(DateTime date , int doctorid)
        {

            var result = _service.GetAvailableSlots(doctorid, date);
            if (result == null)
                return NotFound("doctor not found ");
          
            return Ok(result);
        }

    }
}


