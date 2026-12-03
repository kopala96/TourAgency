using System.ComponentModel.DataAnnotations;

namespace TourAgency.Entities;

public class Country
{
    public int Id { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }
    public ICollection<City>? Cities { get; set; }
}
