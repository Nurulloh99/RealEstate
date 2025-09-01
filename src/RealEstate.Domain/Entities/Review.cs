namespace RealEstate.Domain.Entities;

public class Review
{
    public long ReviewId { get; set; }
    public long Rating { get; set; }    // 1–5
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public long UserId { get; set; }    // FK -> User
    public User User { get; set; }

    public long HouseId { get; set; }    // FK -> User
    public House House { get; set; }
}
