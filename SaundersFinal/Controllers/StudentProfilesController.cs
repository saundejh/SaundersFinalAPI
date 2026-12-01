using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaundersFinal.Data;
using SaundersFinal.Models;

namespace SaundersFinal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentProfilesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentProfilesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id?}")]
        public async Task<IActionResult> Get(int? id)
        {
            if (id == null || id == 0)
            {
                return Ok(await _context.StudentProfiles
                    .Take(5)
                    .ToListAsync());
            }

            var student = await _context.StudentProfiles
                .FindAsync(id);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> Post(StudentProfile student)
        {
            _context.StudentProfiles.Add(student);
            await _context.SaveChangesAsync();

            return Ok(student);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(
            int id,
            StudentProfile student)
        {
            if (id != student.Id)
                return BadRequest();

            _context.Entry(student).State =
                EntityState.Modified;

            await _context.SaveChangesAsync();

            return Ok(student);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var student =
                await _context.StudentProfiles.FindAsync(id);

            if (student == null)
                return NotFound();

            _context.StudentProfiles.Remove(student);

            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}