using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services;

public class GradeService : IGradeService
{
    private readonly IGradeRepository _repository;

    public GradeService(IGradeRepository repository)
    {
        _repository = repository;
    }

    public async Task<GradeListResult> GetAllGradesWithStatisticsAsync()
    {
        var grades = await _repository.GetAllAsync();
        var gradeList = grades.ToList();

        var totalCount = gradeList.Count;
        var averageValue = gradeList.Any() ? gradeList.Average(i => i.Value) : 0;

        return new GradeListResult
        {
            Data = gradeList,
            Statistics = new GradeStatistics
            {
                TotalCount = totalCount,
                AverageValue = averageValue,
                RetrievedAt = DateTime.UtcNow
            }
        };
    }

    public async Task<Grade?> GetGradeByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Grade>> GetTopPassingGradesAsync(int n)
    {
        var allGrades = await _repository.GetAllAsync();
        
        return allGrades
            .Where(g => g.Value >= 5)
            .Take(n);
    }
}
