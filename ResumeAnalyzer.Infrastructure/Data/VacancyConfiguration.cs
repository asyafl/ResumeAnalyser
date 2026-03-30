using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ResumeAnalyzer.Domain.Entities;

namespace ResumeAnalyzer.Infrastructure.Data
{
    public class VacancyConfiguration : IEntityTypeConfiguration<Vacancy>
    {
        public void Configure(EntityTypeBuilder<Vacancy> builder)
        {
            builder.ToTable("Vacancies");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Url).IsRequired();

            builder.Property(x => x.Title).HasMaxLength(1000);

            builder.Property(x => x.CompanyName).HasMaxLength(500);

            builder.Property(x => x.ExtractedText).IsRequired();

            builder.Property(x => x.CreatedAt).IsRequired();

            builder.HasMany(x => x.Analyses)
                .WithOne(x => x.Vacancy)
                .HasForeignKey(x => x.VacancyId);

        }
    }
}
