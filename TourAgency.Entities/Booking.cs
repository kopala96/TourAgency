
using System.ComponentModel.DataAnnotations.Schema;

namespace TourAgency.Entities;
public class Booking
{
    public int Id { get; set; }
    public int BookedById { get; set; }
    public Tourist BookedBy { get; set; } = null!;
    public int TourId { get; set; }
    public Tour Tour { get; set; } = null!;
    public DateTime BookingDate { get; set; }
    public DateTime DepartureDate { get; set; }
    public DateTime ReturnDate { get; set; }
    [Column(TypeName = "money")]
    public decimal PricePerPerson { get; set; }
    [Column(TypeName = "money")]
    public decimal TotalPrice { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }
    public ICollection<BookingTourist>? Travelers { get; set; }
    public ICollection<BookingHotel>? Hotels { get; set; }
}
