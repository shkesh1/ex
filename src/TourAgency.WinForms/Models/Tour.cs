namespace TourAgency.WinForms.Models;

public class Tour
{
    public int TourId { get; set; }
    public string TourName { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public Country? Country { get; set; }
    public int OrganizerId { get; set; }
    public Organizer? Organizer { get; set; }
    public int ManagerId { get; set; }
    public Manager? Manager { get; set; }
    public DateTime StartDate { get; set; }
    public int Capacity { get; set; }
    public ICollection<BookingRequest> BookingRequests { get; set; } = new List<BookingRequest>();
}
