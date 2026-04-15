using System.Collections.Generic;

namespace TourAgency.WinForms.Models;

public class Country
{
    public int CountryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsForeign { get; set; }

    public ICollection<Tour> Tours { get; set; } = new List<Tour>();
}
