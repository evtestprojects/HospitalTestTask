using Hospital.Domain.Entities;
using Hospital.Domain.Interfaces;
using Hospital.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Hospital.Infrastructure.Repositories;
public class PatientRepository : IPatientRepository
{
    private readonly AppDbContext _db;

    public PatientRepository(AppDbContext db) => _db = db;

    public Task<Patient?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Patients.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task AddAsync(Patient patient, CancellationToken ct = default)
    {
        _db.Patients.Add(patient);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Patient patient, CancellationToken ct = default)
    {
        _db.Patients.Update(patient);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Patient patient, CancellationToken ct = default)
    {
        _db.Patients.Remove(patient);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Patient>> SearchByBirthDateAsync(
        IEnumerable<DateSearchParam> filters,
        CancellationToken ct = default)
    {
        IQueryable<Patient> query = _db.Patients;

        foreach (var filter in filters)
        {
            query = filter.Prefix switch
            {
                "eq" or "ap" => query.Where(p => p.BirthDate.Date == filter.Value.Date),
                "ne" => query.Where(p => p.BirthDate.Date != filter.Value.Date),
                "gt" => query.Where(p => p.BirthDate > filter.Value),
                "lt" => query.Where(p => p.BirthDate < filter.Value),
                "ge" or "sa" => query.Where(p => p.BirthDate >= filter.Value),
                "le" or "eb" => query.Where(p => p.BirthDate <= filter.Value),
                _ => query
            };
        }

        return await query.ToListAsync(ct);
    }
}
