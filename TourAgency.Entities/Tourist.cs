using System.ComponentModel.DataAnnotations;

namespace TourAgency.Entities;

public class Tourist
{
    public int Id { get; set; }
    [MaxLength(50)]
    public string FirstName { get; set; } = null!;
    [MaxLength(50)]
    public string LastName { get; set; } = null!;
    [MaxLength(100)]
    public string Email { get; set; } = null!;
    [MaxLength(20)]
    public string PhoneNumber { get; set; } = null!;
    [StringLength(11, MinimumLength = 11)]
    public string PersonalNumber { get; set; } = null!;
    public DateTime BirthDate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }
    public ICollection<Booking>? Bookings { get; set; }
    public ICollection<BookingTourist>? Trips { get; set; }

}
