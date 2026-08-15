using System;

namespace SpamDetectorS.Models
{
    public class EmailCheckRecord
    {
        public int Id { get; set; }
        public string RawTextSnippet { get; set; }
        public bool IsSpam { get; set; }
        public float ConfidenceScore { get; set; }
        public DateTime CheckDate { get; set; }

        // Foreign Key
        public int RiskCategoryId { get; set; }
        public RiskCategory RiskCategory { get; set; }
    }
}