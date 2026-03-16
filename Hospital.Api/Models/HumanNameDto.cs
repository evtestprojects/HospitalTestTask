namespace Hospital.Api.Models;

public class HumanNameDto
{
    public string Family { get; set; } = null!;
    public string[] Given { get; set; } = Array.Empty<string>();
}
