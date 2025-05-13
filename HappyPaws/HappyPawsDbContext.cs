using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

namespace HappyPaws
{
    public class HappyPawsDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(@"Data Source=C:\Temp\HappyPaws.db");
        }

        // Ensure the database and schema are created when the context is first used
        public HappyPawsDbContext()
        {
            Database.EnsureCreated();
        }
    }
}
