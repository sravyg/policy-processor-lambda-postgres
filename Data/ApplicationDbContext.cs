using Microsoft.EntityFrameworkCore;
using PolicyRegisterLambda.Data.Entities;

namespace PolicyRegisterLambda.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Policy> Policies => Set<Policy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Policy>(entity =>
        {
            entity.ToTable("policies");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                  .HasColumnName("id");

            entity.Property(x => x.PolicyNumber)
                  .HasColumnName("policy_number")
                  .IsRequired()
                  .HasMaxLength(50);

            entity.Property(x => x.CustomerName)
                  .HasColumnName("customer_name")
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(x => x.PolicyType)
                  .HasColumnName("policy_type")
                  .IsRequired()
                  .HasMaxLength(50);

            entity.Property(x => x.CoverageAmount)
                  .HasColumnName("coverage_amount")
                  .HasColumnType("numeric(18,2)");

            entity.Property(x => x.PremiumAmount)
                  .HasColumnName("premium_amount")
                  .HasColumnType("numeric(18,2)");

            entity.Property(x => x.EffectiveDate)
                  .HasColumnName("effective_date");

            entity.Property(x => x.ExpiryDate)
                  .HasColumnName("expiry_date");

            entity.Property(x => x.CreatedAtUtc)
                  .HasColumnName("created_at_utc");

            entity.HasIndex(x => x.PolicyNumber)
                  .IsUnique();
        });
    }
}