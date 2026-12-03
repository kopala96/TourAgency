namespace TourAgency.Entities;

public class BookingHotel
{
    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;
    public int TourId { get; set; }
    public int CityId { get; set; }

    public int HotelId { get; set; }
    public TourHotel TourHotel { get; set; } = null!;
}
