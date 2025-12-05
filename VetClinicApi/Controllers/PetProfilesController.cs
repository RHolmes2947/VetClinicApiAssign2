using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinicApi.Data;
using VetClinicApi.Models;

namespace VetClinicApi.Controllers
{
    [Route("api/petprofiles")]
    [ApiController]
    public class PetProfilesController : ControllerBase
    {
        private readonly VetClinicContext _context;

        public PetProfilesController(VetClinicContext context)
        {
            _context = context;
        }

        // GET: api/petprofiles/{petId}
        [HttpGet("{petId}")]
        public async Task<ActionResult<PetProfile>> GetProfile(int petId)
        {
            var profile = await _context.PetProfiles
                .FirstOrDefaultAsync(p => p.PetId == petId);

            if (profile == null)
                return NotFound();

            return profile;
        }

        // POST: api/petprofiles
        // Creates OR overwrites a profile
        [HttpPost]
        public async Task<ActionResult<PetProfile>> CreateOrReplaceProfile(PetProfile profile)
        {
            // Pet must exist
            if (!_context.Pets.Any(p => p.Id == profile.PetId))
                return BadRequest("PetId does not exist.");

            var existing = await _context.PetProfiles
                .FirstOrDefaultAsync(p => p.PetId == profile.PetId);

            if (existing != null)
            {
                // Overwrite existing profile
                existing.VetNotes = profile.VetNotes;
            }
            else
            {
                _context.PetProfiles.Add(profile);
            }

            await _context.SaveChangesAsync();

            return Ok(profile);
        }

        // PUT: api/petprofiles/{petId}
        [HttpPut("{petId}")]
        public async Task<IActionResult> UpdateProfile(int petId, PetProfile profile)
        {
            if (petId != profile.PetId)
                return BadRequest("PetId mismatch.");

            var existing = await _context.PetProfiles
                .FirstOrDefaultAsync(p => p.PetId == petId);

            if (existing == null)
                return NotFound();

            existing.VetNotes = profile.VetNotes;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/petprofiles/{petId}
        [HttpDelete("{petId}")]
        public async Task<IActionResult> DeleteProfile(int petId)
        {
            var profile = await _context.PetProfiles
                .FirstOrDefaultAsync(p => p.PetId == petId);

            if (profile == null)
                return NotFound();

            _context.PetProfiles.Remove(profile);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
