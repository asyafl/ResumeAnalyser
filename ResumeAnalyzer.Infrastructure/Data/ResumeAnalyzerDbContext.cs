using Microsoft.EntityFrameworkCore;
using ResumeAnalyzer.Domain.Entities;

namespace ResumeAnalyzer.Infrastructure.Data
{
    public class ResumeAnalyzerDbContext : DbContext
    {
        public ResumeAnalyzerDbContext(DbContextOptions<ResumeAnalyzerDbContext> options) : base(options)
        {

        }
        public DbSet<Resume> Resumes { get; set; }
        public DbSet<Vacancy> Vacancies { get; set; }
        public DbSet<ResumeAnalysis> ResumeAnalysis { get; set; }
        public DbSet<MissingSkill> MissingSkills { get; set; }
        public DbSet<MatchedSkill> MatchedSkills { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ResumeAnalyzerDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

    }
}

