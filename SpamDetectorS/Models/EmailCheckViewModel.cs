namespace SpamDetectorS.Models
{
    public class EmailCheckViewModel
    {
        public string RawText { get; set; }
        public bool? IsSpamResult { get; set; }
        public float Probability { get; set; }
    }
}