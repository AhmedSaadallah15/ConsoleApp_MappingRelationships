using ConsoleApp_MappingRelationships.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_MappingRelationships
{
    public class AirLineContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(connectionString: "Server=DESKTOP-5EA9HJU ; Database=AirLineDbEFCore ; Trusted_Connection=True;TrustServerCertificate=True ;");

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            // one to one 
            modelBuilder.Entity<AirCraft>()
                .HasOne(a => a.Crew)
                .WithOne(c => c.AirCraft)
                .HasForeignKey<Crew>(a => a.AirCraftId);

            // Many to many 
            modelBuilder.Entity<AircraftRoute>()
                    .HasOne(ar => ar.Aircraft)
                    .WithMany(a => a.AircraftRoute)
                    .HasForeignKey(ar => ar.AircraftId);

            modelBuilder.Entity<AircraftRoute>()
                .HasOne(ar => ar.Route)
                .WithMany(r => r.AircraftRoute)
                .HasForeignKey(ar => ar.RouteId);


            modelBuilder.Entity<AircraftRoute>()
                    .HasKey(ar => new { ar.AircraftId, ar.RouteId });


        }



        public DbSet<AirLine> AirLine { get; set; }
        public DbSet<AirCraft> AirCraft { get; set; }
        public DbSet<Employee> Employee { get; set; }
        public DbSet<Crew> Crew { get; set; }
        public DbSet<Route> Route { get; set; }
        public DbSet<Qualifcations> Qualifcations { get; set; }
        public DbSet<AirLinePhones> AirLinePhones { get; set; }
        public DbSet<Transaction> Transaction { get; set; }
        public DbSet<AircraftRoute> AircraftRoute { get; set; }

    }
}
