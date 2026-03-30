namespace ResumeAnalyzer.Domain.Entities
{
    public class Vacancy
    {
        public int Id { get; set; }
        public string Url { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string CompanyName { get; set; } = default!;
        public string ExtractedText { get; set; } = default!;
        public DateTime CreatedAt { get; set; }

        public List<ResumeAnalysis> Analyses { get; set; } = [];
    }
}
