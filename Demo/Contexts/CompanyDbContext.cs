using Demo.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Contexts
{
    public class CompanyDbContext:DbContext
    {
        //protected CompanyDbContext():base()
        //{
        //}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //integrited security =>trusted_connection
            //server=>Data_Source
            //database=>Initial Catalog
            optionsBuilder.UseSqlServer(
                "server=.;" +
                "database=CompanyDbG01; " +
                "trusted_connection=true;" +
                "TrustServerCertificate=true");
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
