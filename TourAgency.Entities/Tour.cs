using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TourAgency.Entities;

public class Tour
{
    public int Id { get; set; }

    [StringLength(5, MinimumLength = 5)]
    public string Code { get; set; } = null!;

    [MaxLength(100)]
    public string Name { get; set; } = null!;
    public int DurationDays { get; set; }

    [Column(TypeName = "money")]
    public decimal BasePrice { get; set; }
    [Column(TypeName = "money")]
    public decimal TotalPrice { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }
    public ICollection<TourCity>? TourCities { get; set; }
    public ICollection<Booking>? Bookings { get; set; }
}
