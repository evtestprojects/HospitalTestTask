using Hospital.Domain.Entities;
using Hospital.Domain.ValueObjects;

namespace Hospital.Domain.Interfaces;
public interface IPatientRepository
{
    Task<Patient?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Patient patient, CancellationToken ct = default);
    Task UpdateAsync(Patient patient, CancellationToken ct = default);
    Task DeleteAsync(Patient patient, CancellationToken ct = default);
    Task<IReadOnlyList<Patient>> SearchByBirthDateAsync(
        IEnumerable<DateSearchParam> filters,
        CancellationToken ct = default);
}
