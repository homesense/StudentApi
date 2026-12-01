using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Models;

namespace StudentApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public StudentsController(AppDbContext context)
    {
        _context = context;
    }

    // READ: GET api/Students  or  GET api/Students/{id}
    // If id is null or 0, returns the first five students; otherwise returns the matching student.
    [HttpGet]
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(IEnumerable<Student>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<Student>>> Get(int? id)
    {
        if (id is null || id == 0)
        {
            var firstFive = await _context.Students
                .OrderBy(s => s.Id)
                .Take(5)
                .ToListAsync();
            return Ok(firstFive);
        }

        var student = await _context.Students.FindAsync(id);
        if (student is null)
        {
            return NotFound();
        }

        return Ok(new List<Student> { student });
    }

    // CREATE: POST api/Students
    [HttpPost]
    [ProducesResponseType(typeof(Student), StatusCodes.Status201Created)]
    public async Task<ActionResult<Student>> Create(Student student)
    {
        student.Id = 0; // let the database generate the key
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = student.Id }, student);
    }

    // UPDATE: PUT api/Students/{id}
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, Student student)
    {
        var existing = await _context.Students.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.FullName = student.FullName;
        existing.CollegeProgram = student.CollegeProgram;
        existing.YearInProgram = student.YearInProgram;
        existing.FavoriteMajorCourse = student.FavoriteMajorCourse;
        existing.FavoriteElectiveCourse = student.FavoriteElectiveCourse;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: DELETE api/Students/{id}
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student is null)
        {
            return NotFound();
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
