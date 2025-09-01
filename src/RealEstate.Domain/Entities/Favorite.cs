namespace RealEstate.Domain.Entities;

public class Favorite
{
    public long FavoriteId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public long UserId { get; set; }   // FK -> User
    public User User { get; set; }

    public long HouseId { get; set; }  // FK -> House
    public House House { get; set; } = null!;
}
