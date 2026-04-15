namespace TourAgency.WinForms.Models;

public class Organizer
{
    public int OrganizerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }

    public ICollection<Tour> Tours { get; set; } = new List<Tour>();
}
