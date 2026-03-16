using Hospital.Application.Common;
using Hospital.Domain.Entities;
using Hospital.Domain.Interfaces;
using Hospital.Domain.ValueObjects;

namespace Hospital.Application.Services;
public class PatientService : IPatientService
{
    private readonly IPatientRepository _repo;

    public PatientService(IPatientRepository repo) => _repo = repo;

    public Task<Patient?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _repo.GetByIdAsync(id, ct);

    public async Task<Patient> CreateAsync(Patient patient, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(patient.Name?.Family))
        {
            throw new ArgumentException("name.family is required");
        }

        if (patient.BirthDate == default)
        {
            throw new ArgumentException("birthDate is required");
        }

        patient.Id = Guid.NewGuid();
        patient.Name.Id = Guid.NewGuid();

        await _repo.AddAsync(patient, ct);
        return patient;
    }

    public async Task UpdateAsync(Guid id, Patient patient, CancellationToken ct = default)
    {
        var existing = await _repo.GetByIdAsync(id, ct)
                      ?? throw new KeyNotFoundException("Patient not found");

        if (string.IsNullOrWhiteSpace(patient.Name?.Family))
        {
            throw new ArgumentException("name.family is required");
        }


        if (patient.BirthDate == default)
        {
            throw new ArgumentException("birthDate is required");
        }

        existing.Name = patient.Name;
        existing.Gender = patient.Gender;
        existing.BirthDate = patient.BirthDate;
        existing.Active = patient.Active;

        await _repo.UpdateAsync(existing, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var existing = await _repo.GetByIdAsync(id, ct)
                      ?? throw new KeyNotFoundException("Patient not found");

        await _repo.DeleteAsync(existing, ct);
    }

    public async Task<IReadOnlyList<Patient>> SearchByBirthDateAsync(
        IEnumerable<string> birthDateParams,
        CancellationToken ct = default)
    {
        var filters = new List<DateSearchParam>();

        foreach (var birthDateParam in birthDateParams)
        {
            if (!FhirDateParser.TryParse(birthDateParam, out var param))
            {
                throw new ArgumentException($"Invalid birthDate parameter: {birthDateParam}");
            }

            filters.Add(param!);
        }

        return await _repo.SearchByBirthDateAsync(filters, ct);
    }
}
