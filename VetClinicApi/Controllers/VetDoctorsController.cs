using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinicApi.Data;
using VetClinicApi.Models;

namespace VetClinicApi.Controllers
{
    [Route("api/vetdoctors")]
    [ApiController]
    public class VetDoctorsController : ControllerBase
    {
        private readonly VetClinicContext _context;

        public VetDoctorsController(VetClinicContext context)
        {
            _context = context;
        }

        // GET: api/vetdoctors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VetDoctor>>> GetDoctors()
        {
            return await _context.VetDoctors.ToListAsync();
        }

        // GET: api/vetdoctors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<VetDoctor>> GetDoctor(int id)
        {
            var doctor = await _context.VetDoctors
                .Include(d => d.Pets)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null)
                return NotFound();

            return doctor;
        }

        // POST: api/vetdoctors
        [HttpPost]
        public async Task<ActionResult<VetDoctor>> CreateDoctor(VetDoctor doctor)
        {
            _context.VetDoctors.Add(doctor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDoctor), new { id = doctor.Id }, doctor);
        }

        // PUT: api/vetdoctors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDoctor(int id, VetDoctor doctor)
        {
            if (id != doctor.Id)
                return BadRequest("ID mismatch");

            _context.Entry(doctor).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.VetDoctors.Any(d => d.Id == id))
                    return NotFound();

                throw;
            }

            return NoContent();
        }

        // DELETE: api/vetdoctors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            var doctor = await _context.VetDoctors.FindAsync(id);

            if (doctor == null)
                return NotFound();

            _context.VetDoctors.Remove(doctor);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
