namespace ResumeAnalyzer.Domain.Entities
{
    public class Resume
    {
        public int Id { get; set; }
        public string FileName { get; set; } = default!;
        public string FilePath { get; set; } = default!;
        public string ExtractedText { get; set; } = default!;
        public string CandidateName { get; set; } = default!;
        public DateTime UploadedAt { get; set; }

        public List<ResumeAnalysis> Analysis { get; set; } = [];
    }
}
