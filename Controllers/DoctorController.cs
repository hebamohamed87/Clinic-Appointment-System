using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBookingSystem.DTos;
using SmartBookingSystem.Models;

namespace SmartBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        SmartContext _context;
        public DoctorController(SmartContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult getall()
        {
            var doctors = _context.doctors.Include(i => i.bookings).ToList();
            return Ok(doctors);
        }
        [HttpPost]
        public IActionResult insertdoctor([FromBody]DoctorDto dto)
        {
            var doctor = new Doctor
            {
                Name = dto.Name,
                specialization = dto.specialization,
                Startwork = dto.Startwork,
                Endwork = dto.Endwork,
            };
            _context.doctors.Add(doctor);
            _context.SaveChanges();
            return Ok(doctor);

        }
        [HttpPut("{id}")]

        public IActionResult update(int id, DoctorDto dto)
        {
            var doctor = _context.doctors.FirstOrDefault(i => i.Id == id);
            if (doctor == null)
                return NotFound("Doctor not found");

            doctor.Name = dto.Name;
            doctor.specialization = dto.specialization;
                doctor.Startwork = dto.Startwork;
                doctor.Endwork = dto.Endwork;
                doctor.IsAvailable = dto.IsAvailable;
            
          
            _context.SaveChanges();
            return Ok(doctor);
                

        }
    }
}
