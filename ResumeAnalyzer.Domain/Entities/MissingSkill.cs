namespace ResumeAnalyzer.Domain.Entities
{
    public class MissingSkill
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public int ResumeAnalysisId { get; set; }

        public ResumeAnalysis ResumeAnalysis { get; set; } = default!;
    }
}
