namespace ResumeAnalyzer.Domain.Enums
{
    public enum AnalysisStatus : byte
    {
        Unknown = 0,
        Pending = 1,
        Processing = 2,
        Completed = 3,
        Failed = 4,
    }
}
