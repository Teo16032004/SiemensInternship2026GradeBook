using Microsoft.AspNetCore.Mvc;
using Siemens.Internship2026.GradeBook.Services;

namespace Siemens.Internship2026.GradeBook.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GradesController : ControllerBase
{
    private readonly IGradeService _gradeService;
    private readonly ILogger<GradesController> _logger;

    public GradesController(IGradeService gradeService, ILogger<GradesController> logger)
    {
        _gradeService = gradeService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("GET api/grades called");

        var result = await _gradeService.GetAllGradesWithStatisticsAsync();

        _logger.LogInformation("Returning {TotalCount} items, average value: {AverageValue}", 
            result.Statistics.TotalCount, result.Statistics.AverageValue);

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("GET api/grades/{Id} called", id);

        if (id <= 0)
        {
            _logger.LogWarning("Invalid id: {Id}", id);
            return BadRequest("Id must be a positive integer.");
        }

        var grade = await _gradeService.GetGradeByIdAsync(id);
        if (grade == null)
        {
            _logger.LogWarning("Grade {Id} not found", id);
            return NotFound($"Grade with Id {id} was not found.");
        }

        return Ok(grade);
    }

    [HttpGet("top/{n}")]
    public async Task<IActionResult> GetTopPassing(int n)
    {
        _logger.LogInformation("GET api/grades/top/{N} called", n);

        if (n <= 0)
        {
            _logger.LogWarning("Invalid parameter n: {N}", n);
            return BadRequest("Parameter 'n' must be a positive integer.");
        }

        var topGrades = await _gradeService.GetTopPassingGradesAsync(n);
        
        return Ok(topGrades);
    }
}
