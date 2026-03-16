using System.Text.Encodings.Web;
using System.Text.Json;
using Hospital.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hospital.Infrastructure;
public class AppDbContext : DbContext
{
    public DbSet<Patient> Patients => Set<Patient>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var jsonOptions = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            WriteIndented = false
        };

        modelBuilder.Entity<Patient>(e =>
        {
            e.HasKey(p => p.Id);

            e.OwnsOne(p => p.Name, n =>
            {
                n.Property(x => x.Family).IsRequired();
                n.Property(x => x.Given)
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, jsonOptions),
                        v => JsonSerializer.Deserialize<string[]>(v, jsonOptions)!);
            });

            e.Property(p => p.BirthDate).IsRequired();
            e.Property(p => p.Gender).HasConversion<string>().IsRequired();
            e.Property(p => p.Active).IsRequired();
        });
    }
}
