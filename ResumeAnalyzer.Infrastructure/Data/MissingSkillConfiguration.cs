using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ResumeAnalyzer.Domain.Entities;

namespace ResumeAnalyzer.Infrastructure.Data
{
    public class MissingSkillConfiguration : IEntityTypeConfiguration<MissingSkill>
    {
        public void Configure(EntityTypeBuilder<MissingSkill> builder)
        {
            builder.ToTable("MissingSkills");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name).IsRequired();

            builder.Property(x => x.ResumeAnalysisId).IsRequired();

            builder.HasOne(x => x.ResumeAnalysis)
                .WithMany(x => x.MissingSkills)
                .HasForeignKey(x => x.ResumeAnalysisId);
        }
    }
}
