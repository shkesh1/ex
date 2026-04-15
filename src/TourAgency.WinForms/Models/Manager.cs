namespace TourAgency.WinForms.Models;

public class Manager
{
    public int ManagerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }

    public ICollection<Tour> Tours { get; set; } = new List<Tour>();
}
