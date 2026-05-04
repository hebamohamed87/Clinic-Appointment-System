using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartBookingSystem.DTos;
using SmartBookingSystem.Models;

namespace SmartBookingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        SmartContext _context;
        public PatientController(SmartContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult insertpatient(PatientDto dto)
        {
            var patient = new Patient
            {
                Name = dto.name,
            };
            _context.patients.Add(patient);
            _context.SaveChanges();
            return Ok(patient);
        }




    }
}
