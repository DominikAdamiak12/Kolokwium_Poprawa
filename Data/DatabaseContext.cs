using Kolokwium_Poprawa.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kolokwium_Poprawa.Data;

public class DatabaseContext : DbContext
{
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients { get; set; }
    public DbSet<Mechanic> Mechanics { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Visit> Visits { get; set; }
    public DbSet<VisitService> VisitServices { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VisitService>()
            .HasKey(vs => new { vs.VisitId, vs.ServiceId });

        modelBuilder.Entity<Visit>()
            .HasOne(v => v.Client)
            .WithMany(c => c.Visits)
            .HasForeignKey(v => v.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Visit>()
            .HasOne(v => v.Mechanic)
            .WithMany(m => m.Visits)
            .HasForeignKey(v => v.MechanicId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<VisitService>()
            .HasOne(vs => vs.Visit)
            .WithMany(v => v.VisitServices)
            .HasForeignKey(vs => vs.VisitId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VisitService>()
            .HasOne(vs => vs.Service)
            .WithMany(s => s.VisitServices)
            .HasForeignKey(vs => vs.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Client>().HasData(
            new Client { ClientId = 1, FirstName = "Adam", LastName = "Kowal", DateOfBirth = new DateTime(1980, 2, 15) }
        );

        modelBuilder.Entity<Mechanic>().HasData(
            new Mechanic { MechanicId = 1, FirstName = "Jan", LastName = "Nowak", LicenceNumber = "MECH-20230001" }
        );

        modelBuilder.Entity<Service>().HasData(
            new Service { ServiceId = 1, Name = "Oil Change", BaseFee = 120.0m },
            new Service { ServiceId = 2, Name = "Battery Check", BaseFee = 80.0m },
            new Service { ServiceId = 3, Name = "Brake Repair", BaseFee = 300.0m }
        );

        modelBuilder.Entity<Visit>().HasData(
            new Visit { VisitId = 1, ClientId = 1, MechanicId = 1, Date = new DateTime(2024, 4, 10, 9, 0, 0) }
        );

        modelBuilder.Entity<VisitService>().HasData(
            new VisitService { VisitId = 1, ServiceId = 1, ServiceFee = 120.0m },
            new VisitService { VisitId = 1, ServiceId = 2, ServiceFee = 80.0m }
        );
    }
}
