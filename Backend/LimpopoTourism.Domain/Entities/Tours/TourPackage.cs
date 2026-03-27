using LimpopoTourism.Domain.Common;
using LimpopoTourism.Domain.Entities.Destinations;
using LimpopoTourism.Domain.Entities.Media;

namespace LimpopoTourism.Domain.Entities.Tours;

public class TourPackage : AuditableEntity<Guid>, ISoftDelete
{
    public string Title { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public string? Description { get; private set; }
    public int DurationDays { get; private set; }
    public decimal BasePrice { get; private set; }
    public bool IsFeatured { get; private set; }
    public int MaxGroupSize { get; private set; }
    public string? LanguageOptions { get; private set; }

    public Guid? PrimaryDestinationId { get; private set; }
    public Destination? PrimaryDestination { get; private set; }

    public ICollection<TourPackageStop> Stops { get; private set; } = new List<TourPackageStop>();
    public ICollection<MediaResource> MediaResources { get; private set; } = new List<MediaResource>();

    // Soft delete
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    private TourPackage() { }

    public TourPackage(string title, string slug, int durationDays, decimal basePrice)
    {
        Id = Guid.NewGuid();
        Title = title;
        Slug = slug;
        DurationDays = durationDays;
        BasePrice = basePrice;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string title,
        string slug,
        string? description,
        int durationDays,
        decimal basePrice,
        bool isFeatured,
        int maxGroupSize,
        string? languageOptions,
        Guid? primaryDestinationId)
    {
        Title = title;
        Slug = slug;
        Description = description;
        DurationDays = durationDays;
        BasePrice = basePrice;
        IsFeatured = isFeatured;
        MaxGroupSize = maxGroupSize;
        LanguageOptions = languageOptions;
        PrimaryDestinationId = primaryDestinationId;
        LastModifiedAt = DateTime.UtcNow;
    }
}