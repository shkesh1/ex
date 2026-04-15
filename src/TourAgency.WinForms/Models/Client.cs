using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TourAgency.WinForms.Models;

public class Client
{
    [Key]
    public int ClientId { get; set; }

    [MaxLength(200)]
    public string FullName { get; set; } = string.Empty;

    public int Age { get; set; }

    [MaxLength(30)]
    public string PassportNumber { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? InternationalPassportNumber { get; set; }

    [InverseProperty(nameof(BookingRequest.Client))]
    public List<BookingRequest> BookingRequests { get; set; } = [];
}
