using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TourAgency.WinForms.Models;

public class BookingRequest
{
    public int BookingRequestId { get; set; }

    public int TourId { get; set; }

    public int ClientId { get; set; }

    public DateTime RequestedDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(20)]
    public string Status { get; set; } = BookingStatus.Pending;

    [MaxLength(500)]
    public string? OrganizerComment { get; set; }

    [ForeignKey(nameof(TourId))]
    public Tour Tour { get; set; } = null!;

    [ForeignKey(nameof(ClientId))]
    public Client Client { get; set; } = null!;
}
