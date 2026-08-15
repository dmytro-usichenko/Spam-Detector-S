using Microsoft.EntityFrameworkCore;
using SpamDetectorS.Models;

namespace SpamDetectorS.Data
{
    public class SpamDbContext : DbContext
    {
        public SpamDbContext(DbContextOptions<SpamDbContext> options) : base(options) { }

        public DbSet<RiskCategory> RiskCategories { get; set; }
        public DbSet<EmailCheckRecord> EmailCheckRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed initial data for the RiskCategory table
            modelBuilder.Entity<RiskCategory>().HasData(
                new RiskCategory { Id = 1, Name = "Safe", Description = "The email does not contain spam indicators." },
                new RiskCategory { Id = 2, Name = "Likely Spam", Description = "Suspicious email, but model confidence is below 90%." },
                new RiskCategory { Id = 3, Name = "Definite Spam", Description = "The email is classified as spam with high confidence." }
            );
        }
    }
}