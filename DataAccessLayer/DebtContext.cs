using Domain;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    public class DebtContext : DbContext
    {
        private readonly string _connectionString;

        public DebtContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_connectionString);
        }

        public DbSet<Debt> Debts { get; set; }
    }
}