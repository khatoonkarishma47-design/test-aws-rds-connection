using Microsoft.EntityFrameworkCore;
using MyRdsDemoProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyRdsDemoProject.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<UserDetailsEntity> UserDetails { get; set; }
    }
}
