using Hospital.Api.Mappers;
using Hospital.Api.Models;
using Hospital.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _service;

    public PatientsController(IPatientService service) => _service = service;

    /// <summary>
    /// Retrieves a patient by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the patient.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Returns the patient if found, otherwise NotFound.</returns>

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PatientDto>> GetById(Guid id, CancellationToken ct)
    {
        var patient = await _service.GetByIdAsync(id, ct);
        if (patient is null)
        {
            return NotFound();
        }

        return Ok(PatientMapper.ToDto(patient));
    }

    /// <summary>
    /// Creates a new patient record.
    /// </summary>
    /// <param name="dto">The patient data to create.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Returns the created patient with its assigned ID.</returns>

    [HttpPost]
    public async Task<ActionResult<PatientDto>> Create([FromBody] PatientDto dto, CancellationToken ct)
    {
        var patient = PatientMapper.FromDto(dto);
        var createdPatient = await _service.CreateAsync(patient, ct);
        var createdPatientDto = PatientMapper.ToDto(createdPatient);

        return CreatedAtAction(nameof(GetById), new { id = createdPatientDto.Id }, createdPatientDto);
    }

    /// <summary>
    /// Updates an existing patient record.
    /// </summary>
    /// <param name="id">The unique identifier of the patient to update.</param>
    /// <param name="dto">The updated patient data.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>NoContent if the update is successful.</returns>

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] PatientDto dto, CancellationToken ct)
    {
        var patient = PatientMapper.FromDto(dto);
        await _service.UpdateAsync(id, patient, ct);
        return NoContent();
    }

    /// <summary>
    /// Deletes a patient by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the patient to delete.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>NoContent if the deletion is successful.</returns>

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }

    /// <summary>
    /// Searches for patients by birth date using FHIR date search rules.
    /// </summary>
    /// <param name="birthDate">
    /// One or more birthDate filters using FHIR prefixes:
    /// eq | ne | gt | lt | ge | le.
    /// Example: birthDate=ge2024-01-01&birthDate=lt2024-02-01.
    /// </param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A list of patients matching the search criteria.</returns>

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<PatientDto>>> Search(
        [FromQuery] string[] birthDate,
        CancellationToken ct)
    {
        var patients = await _service.SearchByBirthDateAsync(birthDate, ct);
        return Ok(patients.Select(PatientMapper.ToDto));
    }
}
