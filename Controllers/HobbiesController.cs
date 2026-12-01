using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Models;

namespace StudentApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HobbiesController : ControllerBase
{
    private readonly AppDbContext _context;

    public HobbiesController(AppDbContext context)
    {
        _context = context;
    }

    // READ: GET api/Hobbies  or  GET api/Hobbies/{id}
    // If id is null or 0, returns the first five hobbies; otherwise returns the matching hobby.
    [HttpGet]
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(IEnumerable<Hobby>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<Hobby>>> Get(int? id)
    {
        if (id is null || id == 0)
        {
            var firstFive = await _context.Hobbies
                .OrderBy(h => h.Id)
                .Take(5)
                .ToListAsync();
            return Ok(firstFive);
        }

        var hobby = await _context.Hobbies.FindAsync(id);
        if (hobby is null)
        {
            return NotFound();
        }

        return Ok(new List<Hobby> { hobby });
    }

    // CREATE: POST api/Hobbies
    [HttpPost]
    [ProducesResponseType(typeof(Hobby), StatusCodes.Status201Created)]
    public async Task<ActionResult<Hobby>> Create(Hobby hobby)
    {
        hobby.Id = 0; // let the database generate the key
        _context.Hobbies.Add(hobby);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = hobby.Id }, hobby);
    }

    // UPDATE: PUT api/Hobbies/{id}
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, Hobby hobby)
    {
        var existing = await _context.Hobbies.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.Name = hobby.Name;
        existing.Category = hobby.Category;
        existing.YearsPracticing = hobby.YearsPracticing;
        existing.HoursPerWeek = hobby.HoursPerWeek;
        existing.Description = hobby.Description;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: DELETE api/Hobbies/{id}
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var hobby = await _context.Hobbies.FindAsync(id);
        if (hobby is null)
        {
            return NotFound();
        }

        _context.Hobbies.Remove(hobby);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
