using CLJ_AirportOps.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace CLJ_AirportOps.Data
{
    public class AirportDbContext : DbContext
    {
        public AirportDbContext(DbContextOptions<AirportDbContext> options)
            : base(options)
        {
        }

        public DbSet<Airline> Airlines { get; set; }
        public DbSet<Aircraft> Aircraft { get; set; }
        public DbSet<Terminal> Terminals { get; set; }
        public DbSet<Gate> Gates { get; set; }
        public DbSet<Flight> Flights { get; set; }
    }
}
