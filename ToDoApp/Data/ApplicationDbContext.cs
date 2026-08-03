using Microsoft.EntityFrameworkCore;
using ToDoApp.Models;

namespace ToDoApp.Data {
    public class ApplicationDbContext : DbContext {

        public DbSet<ToDo> ToDos { get; set; } = null!;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options) { }
        
    }
}