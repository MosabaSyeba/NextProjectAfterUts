using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NextProjectAfterUTS.Backend.Data;
using NextProjectAfterUTS.Backend.Models;
using NextProjectAfterUTS.Shared.DTOs;
using NextProjectAfterUTS.Shared.Models;


namespace NextProjectAfterUTS.Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TrainersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TrainersController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrainerDto>>> GetTrainers([FromQuery] string? search = null)
    {
        IQueryable<Trainer> trainers = _context.Trainers.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            trainers = trainers.Where(t =>
                EF.Functions.Like(t.Name, $"%{search}%") ||
                EF.Functions.Like(t.Skill, $"%{search}%") ||
                EF.Functions.Like(t.Email, $"%{search}%"));
        }

        var trainerDtos = await trainers
            .Select(t => new TrainerDto
            {
                Id = t.Id,
                Name = t.Name,
                Skill = t.Skill,
                Email = t.Email,
                PhotoUrl = t.PhotoUrl  
            })
            .ToListAsync();

        return Ok(trainerDtos ?? Enumerable.Empty<TrainerDto>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TrainerDetailDto>> GetTrainer(int id)
    {
        var trainer = await _context.Trainers
            .Include(t => t.Courses)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trainer == null)
            return NotFound();

        var trainerDetailDto = new TrainerDetailDto
        {
            Id = trainer.Id,
            Name = trainer.Name,
            Skill = trainer.Skill,
            Email = trainer.Email,
            PhotoUrl = trainer.PhotoUrl, 

            Courses = trainer.Courses.Select(c => new CourseDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                DurationHours = c.DurationHours,
                Price = c.Price,
                TrainerName = trainer.Name,
                TrainerSkill = trainer.Skill
            }).ToList()
        };

        return trainerDetailDto;
    }

    [HttpPost]
    public async Task<ActionResult<TrainerDto>> PostTrainer(TrainerCreateUpdateDto trainerDto)
    {
        var trainer = new Trainer
        {
            Name = trainerDto.Name,
            Skill = trainerDto.Skill,
            Email = trainerDto.Email,
            PhotoUrl = trainerDto.PhotoUrl  
        };

        _context.Trainers.Add(trainer);
        await _context.SaveChangesAsync();

        var createdTrainerDto = new TrainerDto
        {
            Id = trainer.Id,
            Name = trainer.Name,
            Skill = trainer.Skill,
            Email = trainer.Email,
            PhotoUrl = trainer.PhotoUrl  
        };

        return CreatedAtAction(nameof(GetTrainer), new { id = trainer.Id }, createdTrainerDto);
    }

    [HttpPost("upload-photo")]
    public async Task<IActionResult> UploadPhoto([FromForm] UploadRequest request)

    {
        if (request.File == null || request.File.Length == 0)
            return BadRequest("No file uploaded.");

        var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "trainers");

        if (!Directory.Exists(uploadFolder))
            Directory.CreateDirectory(uploadFolder);

        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(request.File.FileName);
        var filePath = Path.Combine(uploadFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await request.File.CopyToAsync(stream);
        }

        var url = $"uploads/trainers/{fileName}";

        return Ok(new { photoUrl = url });
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> PutTrainer(int id, TrainerCreateUpdateDto trainerDto)
    {
        var trainer = await _context.Trainers.FindAsync(id);

        if (trainer == null)
            return NotFound();

        trainer.Name = trainerDto.Name;
        trainer.Skill = trainerDto.Skill;
        trainer.Email = trainerDto.Email;
        trainer.PhotoUrl = trainerDto.PhotoUrl;  

        _context.Entry(trainer).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Trainers.Any(e => e.Id == id))
                return NotFound();

            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTrainer(int id)
    {
        var trainer = await _context.Trainers.FindAsync(id);
        if (trainer == null)
            return NotFound();

        _context.Trainers.Remove(trainer);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
