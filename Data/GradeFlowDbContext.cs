using Microsoft.EntityFrameworkCore;
using GradeFlow.Models;

namespace GradeFlow.Data
{
    public class GradeFlowDbContext : DbContext
    {
        public GradeFlowDbContext(DbContextOptions<GradeFlowDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<AcademicProgram> Programs { get; set; }
        public DbSet<SchoolYear> SchoolYears { get; set; }
        public DbSet<Term> Terms { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Admin User
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Username = "admin",
                Password = "admin123", // In a real app, hash this
                FullName = "System Administrator",
                Role = "Admin"
            });
        }
    }
}
