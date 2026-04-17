using ChecklistApi.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChecklistApi.Data;

public class ChecklistDbContext(DbContextOptions<ChecklistDbContext> options) : DbContext(options)
{
    public DbSet<ChecklistResult> ChecklistResults => Set<ChecklistResult>();
    public DbSet<ChecklistResultDetail> ChecklistResultDetails => Set<ChecklistResultDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChecklistResult>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.ChecklistKey).HasMaxLength(64).IsRequired();
            e.Property(x => x.ChecklistTitle).HasMaxLength(256).IsRequired();
            e.Property(x => x.SubmitterName).HasMaxLength(256).IsRequired();
            e.Property(x => x.SubmitterEmail).HasMaxLength(256).IsRequired();
            e.Property(x => x.ApprovalToken).HasMaxLength(128).IsRequired();
            e.HasIndex(x => new { x.ChecklistKey, x.SubmitterEmail, x.CheckDate }).IsUnique();
            e.HasIndex(x => x.CheckDate);
            e.HasIndex(x => x.CreatedAtUtc);
            e.HasIndex(x => x.ApprovalToken).IsUnique();
            e.HasMany(x => x.Details)
                .WithOne(x => x.ChecklistResult)
                .HasForeignKey(x => x.ChecklistResultId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ChecklistResultDetail>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.ItemKey).HasMaxLength(128).IsRequired();
            e.Property(x => x.GroupTitle).HasMaxLength(256).IsRequired();
            e.Property(x => x.Label).HasMaxLength(512).IsRequired();
            e.Property(x => x.Standard).HasMaxLength(1024).IsRequired();
            e.Property(x => x.Note).HasMaxLength(2000);
        });
    }
}
