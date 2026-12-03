namespace TourAgency.Entities;

public class TourHotel
{
    public int TourId { get; set; }
    public int CityId { get; set; }
    public TourCity TourCity { get; set; } = null!;
    public int HotelId { get; set; }
    public Hotel Hotel { get; set; } = null!;

}
