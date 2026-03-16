using Hospital.Api.Models;
using Hospital.Domain.Entities;
using Hospital.Domain.Entities.Enums;

namespace Hospital.Api.Mappers;

public static class PatientMapper
{
    public static PatientDto ToDto(Patient p)
    {
        return new PatientDto
        {
            Id = p.Id,
            Name = new HumanNameDto
            {
                Family = p.Name.Family,
                Given = p.Name.Given
            },
            Gender = p.Gender.ToString().ToLower(),
            BirthDate = p.BirthDate,
            Active = p.Active
        };
    }

    public static Patient FromDto(PatientDto dto)
    {
        return new Patient
        {
            Name = new HumanName
            {
                Family = dto.Name.Family,
                Given = dto.Name.Given
            },
            Gender = ParseGender(dto.Gender),
            BirthDate = dto.BirthDate,
            Active = dto.Active
        };
    }

    private static Gender ParseGender(string? gender)
    {
        return gender?.ToLower() switch
        {
            "male" => Gender.Male,
            "female" => Gender.Female,
            "other" => Gender.Other,
            "unknown" or null or "" => Gender.Unknown,
            _ => throw new ArgumentException($"Invalid gender: {gender}")
        };
    }
}
