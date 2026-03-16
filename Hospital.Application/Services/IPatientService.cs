using Hospital.Domain.Entities;

namespace Hospital.Application.Services;
public interface IPatientService
{
    Task<Patient?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Patient> CreateAsync(Patient patient, CancellationToken ct = default);
    Task UpdateAsync(Guid id, Patient patient, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Patient>> SearchByBirthDateAsync(
        IEnumerable<string> birthDateParams,
        CancellationToken ct = default);
}
