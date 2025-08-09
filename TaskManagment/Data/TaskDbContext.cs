using Microsoft.EntityFrameworkCore;
using TaskManagment.Models;

namespace TaskManagment.Data
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options) { }

        public DbSet<TaskModel> Tasks { get; set; }
    }
}
