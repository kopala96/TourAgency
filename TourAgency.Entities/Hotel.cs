using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TourAgency.Entities;

public class Hotel
{
    public int Id { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = null!;
    public int CityId { get; set; }
    public City City { get; set; } = null!;

    [Range(1, 5)]
    public byte Stars { get; set; }

    [Column(TypeName = "money")]
    public decimal PricePerDay { get; set; }
    public bool IsFoodIncluded { get; set; }
    [MaxLength(500)]
    public string ? AdditionalServices { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }
    public ICollection<TourHotel>? TourHotels { get; set; }
}
