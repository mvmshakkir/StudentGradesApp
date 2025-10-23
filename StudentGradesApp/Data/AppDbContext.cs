namespace StudentGradesApp.Data
{
    using Microsoft.EntityFrameworkCore;
    using StudentGradesApp.Models;

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> mst_student { get; set; }
        public DbSet<Subject> mst_subject { get; set; }

        // Map table names if you want exact names:
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().ToTable("mst_student").HasKey(s => s.StudentKey);
            modelBuilder.Entity<Subject>().ToTable("mst_subject").HasKey(s => s.SubjectKey);
        }
    }

}
