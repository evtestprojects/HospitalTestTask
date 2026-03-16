namespace Hospital.Domain.Entities;

public class HumanName
{
    public Guid Id { get; set; }
    public string Use { get; set; } = "official";
    public string Family { get; set; } = null!;
    public string[] Given { get; set; } = Array.Empty<string>();
}