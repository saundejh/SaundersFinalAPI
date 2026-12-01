using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaundersFinal.Data;
using SaundersFinal.Models;

namespace SaundersFinal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HobbiesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public HobbiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id?}")]
        public async Task<IActionResult> Get(int? id)
        {
            if (id == null || id == 0)
            {
                return Ok(await _context.Hobbies
                    .Take(5)
                    .ToListAsync());
            }

            var hobby = await _context.Hobbies.FindAsync(id);

            if (hobby == null)
                return NotFound();

            return Ok(hobby);
        }

        [HttpPost]
        public async Task<IActionResult> Post(Hobby hobby)
        {
            _context.Hobbies.Add(hobby);
            await _context.SaveChangesAsync();

            return Ok(hobby);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Hobby hobby)
        {
            if (id != hobby.Id)
                return BadRequest();

            _context.Entry(hobby).State =
                EntityState.Modified;

            await _context.SaveChangesAsync();

            return Ok(hobby);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var hobby = await _context.Hobbies.FindAsync(id);

            if (hobby == null)
                return NotFound();

            _context.Hobbies.Remove(hobby);

            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}