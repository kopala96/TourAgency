using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;


namespace TourAgency.Repositories
{
    public class TourAgencyDbContext : DbContext
    {
        public TourAgencyDbContext(DbContextOptions<TourAgencyDbContext> options) : base(options)
        {
        }

        public DbSet<Country> Countries { get; set; } = null!;
        public DbSet<City> Cities { get; set; } = null!;
        public DbSet<Hotel> Hotels { get; set; } = null!;
        public DbSet<Tour> Tours { get; set; } = null!;
        public DbSet<TourCity> TourCities { get; set; } = null!;
        public DbSet<TourHotel> TourHotels { get; set; } = null!;
        public DbSet<Tourist> Tourists { get; set; } = null!;
        public DbSet<Booking> Bookings { get; set; } = null!;
        public DbSet<BookingTourist> BookingTourists { get; set; } = null!;
        public DbSet<BookingHotel> BookingHotels { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           modelBuilder.ApplyConfigurationsFromAssembly(typeof(TourAgencyDbContext).Assembly);
        }
    }
     

}
