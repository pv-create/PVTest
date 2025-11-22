using Microsoft.EntityFrameworkCore;
using PlumSail.Api.Features.Submissions.Domain;

namespace PlumSail.Api.Features.Submissions.Infrastructure;

public class SubmissionDbContext : DbContext
{
    public SubmissionDbContext(DbContextOptions<SubmissionDbContext> options)
        : base(options)
    {
    }

    public DbSet<SubmissionRecord> Submissions => Set<SubmissionRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SubmissionRecord>(builder =>
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FormId)
                .IsRequired()
                .HasMaxLength(128);
            builder.Property(x => x.Payload)
                .IsRequired();
            builder.Property(x => x.CreatedAtUtc)
                .IsRequired();
            builder.HasIndex(x => new { x.FormId, x.CreatedAtUtc });
        });
    }
}
