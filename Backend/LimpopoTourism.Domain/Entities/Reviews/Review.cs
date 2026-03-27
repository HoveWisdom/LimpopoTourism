using LimpopoTourism.Domain.Common;
using LimpopoTourism.Domain.Enums;

namespace LimpopoTourism.Domain.Entities.Reviews;

public class Review : AuditableEntity<Guid>, ISoftDelete
{
    public Guid UserId { get; private set; }
    public EntityType EntityType { get; private set; }
    public Guid EntityId { get; private set; }
    public int Rating { get; private set; } // 1–5
    public string? Title { get; private set; }
    public string Comment { get; private set; } = null!;
    public bool IsApproved { get; private set; } = false;
    public bool IsFlagged { get; private set; } = false;

    // Soft delete
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    private Review() { }

    public Review(Guid userId, EntityType entityType, Guid entityId, int rating, string comment, string? title = null)
    {
        if (rating < 1 || rating > 5)
        {
            throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be between 1 and 5.");
        }

        Id = Guid.NewGuid();
        UserId = userId;
        EntityType = entityType;
        EntityId = entityId;
        Rating = rating;
        Comment = comment;
        Title = title;
        CreatedAt = DateTime.UtcNow;
    }

    public void Approve()
    {
        IsApproved = true;
        LastModifiedAt = DateTime.UtcNow;
    }

    public void Flag()
    {
        IsFlagged = true;
        LastModifiedAt = DateTime.UtcNow;
    }
}