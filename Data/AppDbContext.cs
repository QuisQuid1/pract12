using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Pract12.Model;

namespace Pract12.Data
{
    public class AppDbContext : DbContext
    {

        public DbSet<User>? Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder
        optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=KATANA; Initial Catalog=SchoolDB; Integrated Security=True; TrustServerCertificate=True");
        }
    }
}
