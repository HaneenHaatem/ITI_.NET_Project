using FinalProject.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Context
{
    public class MyContext :DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=laptop-39g40s99;Database=FinalProject;Trusted_Connection=True;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
        public virtual DbSet<User> Users { get; set; }

        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Category> Categories { get; set; }

    }
}
