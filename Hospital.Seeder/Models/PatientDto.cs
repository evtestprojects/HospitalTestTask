namespace Hospital.Seeder.Models;
public class PatientDto
{
    public HumanNameDto Name { get; set; } = null!;
    public string Gender { get; set; } = "unknown";
    public DateTime BirthDate { get; set; }
    public bool Active { get; set; }
}
