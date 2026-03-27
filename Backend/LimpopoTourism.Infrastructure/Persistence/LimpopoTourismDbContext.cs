using LimpopoTourism.Domain.Common;
using LimpopoTourism.Domain.Entities.Attractions;
using LimpopoTourism.Domain.Entities.Destinations;
using LimpopoTourism.Domain.Entities.Media;
using LimpopoTourism.Domain.Entities.Reviews;
using LimpopoTourism.Domain.Entities.Tours;
using Microsoft.EntityFrameworkCore;

namespace LimpopoTourism.Infrastructure.Persistence;

public class LimpopoTourismDbContext : DbContext
{
    public LimpopoTourismDbContext(DbContextOptions<LimpopoTourismDbContext> options)
        : base(options)
    {
    }

    public DbSet<Destination> Destinations => Set<Destination>();
    public DbSet<Attraction> Attractions => Set<Attraction>();
    public DbSet<TourPackage> TourPackages => Set<TourPackage>();
    public DbSet<TourPackageStop> TourPackageStops => Set<TourPackageStop>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<MediaResource> MediaResources => Set<MediaResource>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply configurations if you create separate configuration classes
        // modelBuilder.ApplyConfigurationsFromAssembly(typeof(LimpopoTourismDbContext).Assembly);

        // Global query filter for soft-delete
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = System.Linq.Expressions.Expression.Parameter(entityType.ClrType, "e");
                var prop = System.Linq.Expressions.Expression.Property(parameter, nameof(ISoftDelete.IsDeleted));
                var compare = System.Linq.Expressions.Expression.Equal(
                    prop,
                    System.Linq.Expressions.Expression.Constant(false)
                );

                var lambda = System.Linq.Expressions.Expression.Lambda(compare, parameter);
                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
            }
        }
    }
}