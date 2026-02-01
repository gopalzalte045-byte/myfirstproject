using Microsoft.EntityFrameworkCore;
using TaskEntity = TaskManagement.Models.Task;

namespace TaskManagement.DataContext
{
    public class TaskDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaskEntity> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaskEntity>().ToTable("Tasks");

            modelBuilder.Entity<TaskEntity>()
                .Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<TaskEntity>()
                .Property(t => t.Description)
                .HasMaxLength(500);

            modelBuilder.Entity<TaskEntity>()
                .Property(t => t.CreatedDate)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
