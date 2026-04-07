
namespace ToDoList.Data
{
    public class ApplicationDbContext:DbContext
    {
        public DbSet<Exam> Exams { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;initial Catalog = ToDoList;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }
    }
}
