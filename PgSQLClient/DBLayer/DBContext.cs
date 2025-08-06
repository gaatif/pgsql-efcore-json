using Microsoft.EntityFrameworkCore;
using PgSQLClient.DBLayer.Models;
using PgSQLClient.Util;

namespace PgSQLClient.DBLayer
{
    public class DBContext : DbContext
    {
        public DbSet<User> user  { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseNpgsql(Constants.PgDBConnectionString);

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasKey("id"); //may not be required
            
            modelBuilder.Entity<User>().OwnsOne(o => o.address, sa =>
            {
                sa.ToJson(); // Maps address to a JSON column
            });

            modelBuilder.Entity<User>().OwnsOne(o => o.addressb, sa =>
            {
                sa.ToJson(); // Maps addressb to a JSON column
            });
            
        }
    }//class
}//namespace
