namespace Hospital.Api.Models;

public class PatientDto
{
    public Guid Id { get; set; }
    public HumanNameDto Name { get; set; } = null!;
    public string Gender { get; set; } = "unknown";
    public DateTime BirthDate { get; set; }
    public bool Active { get; set; }
}