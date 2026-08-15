using System.Collections.Generic;

namespace SpamDetectorS.Models
{
    public class RiskCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } // "Safe", "Likely Spam", "Definite Spam"
        public string Description { get; set; }

        // Navigation property for the one-to-many relationship
        public List<EmailCheckRecord> EmailCheckRecords { get; set; } = new();
    }
}