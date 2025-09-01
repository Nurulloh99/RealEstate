using RealEstate.Domain.Enums;

namespace RealEstate.Domain.Entities;

public class House
{
    public long HouseId { get; set; }
    public string HouseTitle { get; set; }
    public string? Description { get; set; }
    public string Address { get; set; } = null!;
    public string City { get; set; } = null!;
    public string? District { get; set; }
    public int Rooms { get; set; }
    public string Area { get; set; } // m²
    public decimal Price { get; set; }
    public HouseType HouseType { get; set; }
    public HouseStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Favorite> Favorites { get; set; }
    public ICollection<Review> Reviews { get; set; }
}
