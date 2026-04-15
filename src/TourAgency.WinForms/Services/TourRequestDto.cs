namespace TourAgency.WinForms.Services;

public sealed class TourRequestDto
{
    public int RequestId { get; set; }
    public string TourName { get; set; } = string.Empty;
    public string ClientFullName { get; set; } = string.Empty;
    public DateTime RequestedDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public string OrganizerComment { get; set; } = string.Empty;
}
