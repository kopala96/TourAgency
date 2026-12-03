using System.ComponentModel.DataAnnotations;
namespace TourAgency.Entities;

public class City
{
    public int Id { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = null!;
    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;

    public bool IsActive { get; set; } = true;
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }
    public ICollection<Hotel>? Hotels { get; set; }
    public ICollection<TourCity>? TourCities { get; set; }
}
