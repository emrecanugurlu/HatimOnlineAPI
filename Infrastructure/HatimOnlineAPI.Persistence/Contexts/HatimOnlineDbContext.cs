using HatimOnlineAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HatimOnlineAPI.Persistence.Contexts
{
    public class HatimOnlineDbContext : DbContext
    {
        public HatimOnlineDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Hatim> Hatims { get; set; }
        public DbSet<Juz> Juzs { get; set; }

    }
}
