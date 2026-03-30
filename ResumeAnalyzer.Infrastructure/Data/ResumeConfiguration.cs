using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ResumeAnalyzer.Domain.Entities;

namespace ResumeAnalyzer.Infrastructure.Data
{
    public class ResumeConfiguration : IEntityTypeConfiguration<Resume>
    {
        public void Configure(EntityTypeBuilder<Resume> builder)
        {
            builder.ToTable("Resumes");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.FileName)
                .IsRequired().HasMaxLength(255);

            builder.Property(x => x.FilePath)
                .IsRequired();

            builder.Property(x => x.ExtractedText)
                .IsRequired();

            builder.Property(x => x.CandidateName)
                .IsRequired().HasMaxLength(255);

            builder.Property(x => x.UploadedAt)
                .IsRequired();

            builder.HasMany(x => x.Analysis)
                .WithOne(x => x.Resume)
                .HasForeignKey(x => x.ResumeId);
        }
    }
}
