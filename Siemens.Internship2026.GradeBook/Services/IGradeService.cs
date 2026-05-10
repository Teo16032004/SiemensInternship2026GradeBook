using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services;

public class GradeListResult
{
    public IEnumerable<Grade> Data { get; set; } = new List<Grade>();
    public GradeStatistics Statistics { get; set; } = new();
}

public class GradeStatistics
{
    public int TotalCount { get; set; }
    public decimal AverageValue { get; set; }
    public DateTime RetrievedAt { get; set; }
}

public interface IGradeService
{
    Task<GradeListResult> GetAllGradesWithStatisticsAsync();
    Task<Grade?> GetGradeByIdAsync(int id);
    Task<IEnumerable<Grade>> GetTopPassingGradesAsync(int n);
}
