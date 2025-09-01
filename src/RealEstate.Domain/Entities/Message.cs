namespace RealEstate.Domain.Entities;

public class Message
{
    public long MessageId { get; set; }
    public string MessageText { get; set; } = null!;
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public long SenderId { get; set; }   // FK -> User
    public User Sender { get; set; }

    public long ReceiverId { get; set; } // FK -> User
    public User Receiver { get; set; }
}
