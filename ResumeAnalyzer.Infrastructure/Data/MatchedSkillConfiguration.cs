using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ResumeAnalyzer.Domain.Entities;

namespace ResumeAnalyzer.Infrastructure.Data
{
    public class MatchedSkillConfiguration : IEntityTypeConfiguration<MatchedSkill>
    {
        public void Configure(EntityTypeBuilder<MatchedSkill> builder)
        {
            builder.ToTable("MatchedSkills");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name).IsRequired();

            builder.Property(x => x.ResumeAnalysisId).IsRequired();

            builder.HasOne(x => x.ResumeAnalysis)
                .WithMany(x => x.MatchedSkills)
                .HasForeignKey(x => x.ResumeAnalysisId);
        }
    }
}
