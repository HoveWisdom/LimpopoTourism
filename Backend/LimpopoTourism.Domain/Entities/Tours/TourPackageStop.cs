using LimpopoTourism.Domain.Common;
using LimpopoTourism.Domain.Enums;
using LimpopoTourism.Domain.Entities.Destinations;
using LimpopoTourism.Domain.Entities.Attractions;

namespace LimpopoTourism.Domain.Entities.Tours;

public class TourPackageStop : AuditableEntity<Guid>, ISoftDelete
{
    public Guid TourPackageId { get; private set; }
    public TourPackage TourPackage { get; private set; } = null!;

    public EntityType EntityType { get; private set; }
    public Guid EntityId { get; private set; }
    public int Order { get; private set; }
    public string? Notes { get; private set; }

    // Soft delete
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    private TourPackageStop() { }

    public TourPackageStop(Guid tourPackageId, EntityType entityType, Guid entityId, int order, string? notes = null)
    {
        Id = Guid.NewGuid();
        TourPackageId = tourPackageId;
        EntityType = entityType;
        EntityId = entityId;
        Order = order;
        Notes = notes;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateOrder(int order)
    {
        Order = order;
        LastModifiedAt = DateTime.UtcNow;
    }

    public void UpdateNotes(string? notes)
    {
        Notes = notes;
        LastModifiedAt = DateTime.UtcNow;
    }
}