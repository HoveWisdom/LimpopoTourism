using LimpopoTourism.Domain.Common;
using LimpopoTourism.Domain.Enums;
using LimpopoTourism.Domain.Entities.Destinations;
using LimpopoTourism.Domain.Entities.Media;

namespace LimpopoTourism.Domain.Entities.Attractions;

public class Attraction : AuditableEntity<Guid>, ISoftDelete
{
    public Guid DestinationId { get; private set; }
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public string? Description { get; private set; }
    public string? Category { get; private set; }
    public string? OpeningHours { get; private set; }
    public PriceRange PriceRange { get; private set; } = PriceRange.Unknown;
    public bool IsFamilyFriendly { get; private set; }
    public string? AccessibilityInfo { get; private set; }
    public double RatingAverage { get; private set; }
    public int RatingCount { get; private set; }
    public bool IsActive { get; private set; } = true;

    // Navigation
    public Destination Destination { get; private set; } = null!;
    public ICollection<MediaResource> MediaResources { get; private set; } = new List<MediaResource>();

    // Soft delete
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    private Attraction() { } // EF

    public Attraction(Guid destinationId, string name, string slug)
    {
        Id = Guid.NewGuid();
        DestinationId = destinationId;
        Name = name;
        Slug = slug;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string name,
        string slug,
        string? description,
        string? category,
        string? openingHours,
        PriceRange priceRange,
        bool isFamilyFriendly,
        string? accessibilityInfo,
        bool isActive)
    {
        Name = name;
        Slug = slug;
        Description = description;
        Category = category;
        OpeningHours = openingHours;
        PriceRange = priceRange;
        IsFamilyFriendly = isFamilyFriendly;
        AccessibilityInfo = accessibilityInfo;
        IsActive = isActive;
        LastModifiedAt = DateTime.UtcNow;
    }

    public void UpdateRating(double ratingAverage, int ratingCount)
    {
        RatingAverage = ratingAverage;
        RatingCount = ratingCount;
        LastModifiedAt = DateTime.UtcNow;
    }
}