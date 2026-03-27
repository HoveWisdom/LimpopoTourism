using LimpopoTourism.Domain.Common;
using LimpopoTourism.Domain.Entities.Attractions;
using LimpopoTourism.Domain.Entities.Media;
using LimpopoTourism.Domain.Entities.Tours;
using LimpopoTourism.Domain.Enums;

namespace LimpopoTourism.Domain.Entities.Destinations;

public class Destination : AuditableEntity<Guid>, ISoftDelete
{
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public string? ShortDescription { get; private set; }
    public string? LongDescription { get; private set; }
    public string? Region { get; private set; }
    public double? Latitude { get; private set; }
    public double? Longitude { get; private set; }
    public bool IsActive { get; private set; } = true;

    // Navigation properties
    public ICollection<Attraction> Attractions { get; private set; } = new List<Attraction>();
    public ICollection<TourPackage> TourPackages { get; private set; } = new List<TourPackage>();
    public ICollection<MediaResource> MediaResources { get; private set; } = new List<MediaResource>();

    // Soft delete
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    private Destination() { } // EF

    public Destination(string name, string slug)
    {
        Id = Guid.NewGuid();
        Name = name;
        Slug = slug;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string name,
        string slug,
        string? shortDescription,
        string? longDescription,
        string? region,
        double? latitude,
        double? longitude,
        bool isActive)
    {
        Name = name;
        Slug = slug;
        ShortDescription = shortDescription;
        LongDescription = longDescription;
        Region = region;
        Latitude = latitude;
        Longitude = longitude;
        IsActive = isActive;
        LastModifiedAt = DateTime.UtcNow;
    }
}