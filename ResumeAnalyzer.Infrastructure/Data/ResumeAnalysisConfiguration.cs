using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ResumeAnalyzer.Domain.Entities;

namespace ResumeAnalyzer.Infrastructure.Data
{
    public class ResumeAnalysisConfiguration : IEntityTypeConfiguration<ResumeAnalysis>
    {
        public void Configure(EntityTypeBuilder<ResumeAnalysis> builder)
        {
            builder.ToTable("ResumeAnalysis");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ResumeId).IsRequired();

            builder.Property(x => x.VacancyId).IsRequired();

            builder.Property(x => x.Status)
                .IsRequired().HasConversion<byte>();

            builder.Property(x => x.CompatibilityScore);

            builder.Property(x => x.Summary);

            builder.Property(x => x.Recomendation);

            builder.Property(x => x.CreatedAt).IsRequired();

            builder.Property(x => x.ProcessedAt);

            builder.HasOne(x => x.Resume)
                .WithMany(x => x.Analysis)
                .HasForeignKey(x => x.ResumeId);

            builder.HasOne(x => x.Vacancy)
                .WithMany(x => x.Analyses)
                .HasForeignKey(x => x.VacancyId);

            builder.HasMany(x => x.MatchedSkills)
                .WithOne(x => x.ResumeAnalysis)
                .HasForeignKey(x => x.ResumeAnalysisId);

            builder.HasMany(x => x.MissingSkills)
                .WithOne(x => x.ResumeAnalysis)
                .HasForeignKey(x => x.ResumeAnalysisId);

        }
    }
}
