using System.Text.Json;
using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Repositories;

public class GradeListResponse
{
    public IEnumerable<Grade> Items { get; set; } = new List<Grade>();
}

public class GradeRepository : IGradeRepository
{
    private readonly HttpClient _httpClient;
    private const string DataSourceUrl = "https://gist.githubusercontent.com/ArdeleanTudor/8ea407832cd9794960e0e6bbd1319f6e/raw/";

    public GradeRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    private async Task<IEnumerable<Grade>> FetchGradesAsync()
    {
        var response = await _httpClient.GetAsync(DataSourceUrl);
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var gradeListResponse = JsonSerializer.Deserialize<GradeListResponse>(content, options);
        return gradeListResponse?.Items ?? Enumerable.Empty<Grade>();
    }

    public async Task<Grade?> GetByIdAsync(int id)
    {
        var grades = await FetchGradesAsync();
        return grades.FirstOrDefault(i => i.Id == id && i.IsActive);
    }

    public async Task<IEnumerable<Grade>> GetAllAsync()
    {
        var grades = await FetchGradesAsync();
        return grades.Where(i => i.IsActive);
    }
}
