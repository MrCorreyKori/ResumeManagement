using backend.Cores.Entity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace backend.Cores.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected ApplicationDbContext()
        {
        }

        public DbSet<Company> Companies { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Candidate> Candidates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Job>()
                      .HasOne(job => job.Company)                 // Job has one Company navigation
                      .WithMany(company => company.Jobs)         // Company has many Jobs navigation
                      .HasForeignKey(job => job.CompanyId);      // CompanyId is the FK on Jobs table

            modelBuilder.Entity<Candidate>()
                    .HasOne(candidate => candidate.Job)        // Candidate has one Job navigation
                    .WithMany(job => job.Candidates)           // Job has many Candidates navigation
                    .HasForeignKey(candidate => candidate.JobId); // JobId is the FK on Candidate table

            modelBuilder.Entity<Company>()
                .Property(company => company.Size)
                .HasConversion<string>();

            modelBuilder.Entity<Job>()
                .Property(job => job.Level)
                .HasConversion<string>();


        }
    }
}
