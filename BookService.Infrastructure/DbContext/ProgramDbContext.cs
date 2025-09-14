using Microsoft.EntityFrameworkCore;
using TaskService.Domain.DB.Sql;
using UserService.Domain.DB.Sql;
using Task = TaskService.Domain.DB.Sql.Task;

namespace UserService.Infrastructure.DbContexts
{
    public class ProgramDbContext : DbContext
    {
        public ProgramDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<TaskService.Domain.DB.Sql.Task> Tasks { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Data
            modelBuilder.Entity<Task>().HasData(new Task
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Description = "This is Test",
                Title = "Task Number one",
                DueDate = DateTime.Now,
                UserId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                CreatedAt = new DateTime(2025, 9, 9)
            });

        }
    }
}
