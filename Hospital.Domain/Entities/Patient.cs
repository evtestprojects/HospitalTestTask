using Hospital.Domain.Entities.Enums;

namespace Hospital.Domain.Entities;
public class Patient
{
    public Guid Id { get; set; }
    public HumanName Name { get; set; } = null!;
    public Gender Gender { get; set; } = Gender.Unknown;
    public DateTime BirthDate { get; set; }
    public bool Active { get; set; } = true;
}
