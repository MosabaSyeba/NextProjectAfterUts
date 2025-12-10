using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NextProjectAfterUTS.Backend.Data;
using NextProjectAfterUTS.Shared.DTOs;
using NextProjectAfterUTS.Shared.Models;

namespace NextProjectAfterUTS.Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EnglishCoursesController(ApplicationDbContext context) : ControllerBase
{
    private readonly ApplicationDbContext _context = context;

    // GET: api/EnglishCourses?search={keyword} (Read & Search)
    [HttpGet]
    // PERBAIKAN KUNCI: Mengubah 'string search' menjadi 'string? search'
    // Tanda tanya (?) membuat parameter ini nullable dan opsional.
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetCourses([FromQuery] string? search = null)
    {
        IQueryable<Course> courses = _context.Courses.Include(c => c.Trainer);

        if (!string.IsNullOrEmpty(search))
        {
            courses = courses.Where(c =>
                EF.Functions.Like(c.Title, $"%{search}%") ||
                (c.Description != null && EF.Functions.Like(c.Description, $"%{search}%")) ||
                (c.Trainer != null && EF.Functions.Like(c.Trainer.Name, $"%{search}%")));
        }

        var courseDtos = await courses
            .Select(c => new CourseDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                DurationHours = c.DurationHours,
                Price = c.Price,
                TrainerId = c.TrainerId,
                TrainerName = c.Trainer!.Name,
                TrainerSkill = c.Trainer!.Skill
            })
            .ToListAsync();

        return Ok(courseDtos ?? Enumerable.Empty<CourseDto>());
    }

    // GET: api/EnglishCourses/5 (Read Detail)
    [HttpGet("{id}")]
    public async Task<ActionResult<CourseDto>> GetCourse(int id)
    {
        var course = await _context.Courses
            .Include(c => c.Trainer)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
        {
            return NotFound();
        }

        var courseDto = new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            DurationHours = course.DurationHours,
            Price = course.Price,
            TrainerId = course.TrainerId,
            TrainerName = course.Trainer!.Name,
            TrainerSkill = course.Trainer!.Skill
        };

        return courseDto;
    }

    // POST: api/EnglishCourses (Create)
    [HttpPost]
    public async Task<ActionResult<CourseDto>> PostCourse(CourseCreateUpdateDto courseDto)
    {
        var course = new Course
        {
            Title = courseDto.Title,
            Description = courseDto.Description,
            DurationHours = courseDto.DurationHours,
            Price = courseDto.Price,
            TrainerId = courseDto.TrainerId
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        var createdCourse = await _context.Courses
            .Include(c => c.Trainer)
            .FirstAsync(c => c.Id == course.Id);

        var createdCourseDto = new CourseDto
        {
            Id = createdCourse.Id,
            Title = createdCourse.Title,
            Description = createdCourse.Description,
            DurationHours = createdCourse.DurationHours,
            Price = createdCourse.Price,
            TrainerId = createdCourse.TrainerId,
            TrainerName = createdCourse.Trainer!.Name,
            TrainerSkill = createdCourse.Trainer!.Skill
        };

        return CreatedAtAction(nameof(GetCourse), new { id = createdCourse.Id }, createdCourseDto);
    }

    // PUT: api/EnglishCourses/5 (Update)
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCourse(int id, CourseCreateUpdateDto courseDto)
    {
        var course = await _context.Courses.FindAsync(id);

        if (course == null)
        {
            return NotFound();
        }

        course.Title = courseDto.Title;
        course.Description = courseDto.Description;
        course.DurationHours = courseDto.DurationHours;
        course.Price = courseDto.Price;
        course.TrainerId = courseDto.TrainerId;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Courses.Any(e => e.Id == id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/EnglishCourses/5 (Delete)
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            return NotFound();
        }

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
