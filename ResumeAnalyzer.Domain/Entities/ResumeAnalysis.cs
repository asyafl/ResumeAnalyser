using ResumeAnalyzer.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ResumeAnalyzer.Domain.Entities
{
    public class ResumeAnalysis
    {
        public int Id { get; set; }
        public int ResumeId { get; set; }
        public int VacancyId { get; set; }
        public AnalysisStatus Status { get; set; }

        [Range(0, 100)]
        public byte CompatibilityScore { get; set; }
        public string? Summary { get; set; }
        public string? Recomendation { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }

        public Vacancy Vacancy { get; set; } = default!;
        public Resume Resume { get; set; } = default!;

        public List<MatchedSkill> MatchedSkills { get; set; } = [];
        public List<MissingSkill> MissingSkills { get; set; } = [];

    }
}
