using System.ComponentModel.DataAnnotations;

namespace TourAgency.Entities;

public class BookingTourist
{
    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;
    public int TouristId { get; set; }
    public Tourist Tourist { get; set; } = null!;
    [MaxLength(50)]
    public string? PowerOfAttorney { get; set; }
}
