using LimpopoTourism.Domain.Common;
using LimpopoTourism.Domain.Enums;

namespace LimpopoTourism.Domain.Entities.Media;

public class MediaResource : AuditableEntity<Guid>, ISoftDelete
{
    public EntityType EntityType { get; private set; }
    public Guid EntityId { get; private set; }
    public string Url { get; private set; } = null!;
    public string? ThumbnailUrl { get; private set; }
    public string? Caption { get; private set; }
    public bool IsPrimary { get; private set; }

    // Soft delete
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    private MediaResource() { }

    public MediaResource(EntityType entityType, Guid entityId, string url, bool isPrimary = false, string? caption = null, string? thumbnailUrl = null)
    {
        Id = Guid.NewGuid();
        EntityType = entityType;
        EntityId = entityId;
        Url = url;
        IsPrimary = isPrimary;
        Caption = caption;
        ThumbnailUrl = thumbnailUrl;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(string url, bool isPrimary, string? caption, string? thumbnailUrl)
    {
        Url = url;
        IsPrimary = isPrimary;
        Caption = caption;
        ThumbnailUrl = thumbnailUrl;
        LastModifiedAt = DateTime.UtcNow;
    }
}