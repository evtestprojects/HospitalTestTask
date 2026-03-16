namespace Hospital.Seeder.Models;
public class HumanNameDto
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Use { get; set; } = "official";
    public string Family { get; set; } = null!;
    public List<string> Given { get; set; } = new();
}