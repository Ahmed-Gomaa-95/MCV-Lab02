using Lab01.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab01.Context
{
    public class StudentContext: DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Database=StudentDB;Trusted_Connection=True;Encrypt=False");
        }

        public DbSet<Student> Students { get; set; }
    }
}
