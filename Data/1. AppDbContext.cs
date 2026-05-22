using Microsoft.EntityFrameworkCore;
using DaycareManagementApi.Models;

namespace DaycareManagementApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Child> Children { get; set; }

        public DbSet<Parent> Parents { get; set; }

        public DbSet<Classroom> Classrooms { get; set; }

        public DbSet<Educator> Educators { get; set; }

        public DbSet<Attendance> Attendances { get; set; }

        public DbSet<Activity> Activities { get; set; }

        public DbSet<Meal> Meals { get; set; }

        public DbSet<Payment> Payments { get; set; }

        public DbSet<Incident> Incidents { get; set; }

        public DbSet<DailyReport> DailyReports { get; set; }
    }
}