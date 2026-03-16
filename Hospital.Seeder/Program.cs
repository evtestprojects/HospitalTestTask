using System.Net.Http.Json;
using Hospital.Seeder.Models;

var baseUrl = Environment.GetEnvironmentVariable("API_BASE_URL")
              ?? "http://localhost:62538";

Console.WriteLine($"Using API: {baseUrl}");

var client = new HttpClient { BaseAddress = new Uri(baseUrl) };

var rnd = new Random();

var genders = new[] { "male", "female", "other", "unknown" };
var families = new[] { "Иванов", "Петров", "Сидоров", "Смирнов", "Кузнецов" };
var names = new[] { "Иван", "Пётр", "Алексей", "Анна", "Мария", "Сергей", "Ольга" };

for (int i = 0; i < 100; i++)
{
    var patient = new PatientDto
    {
        Name = new HumanNameDto
        {
            Family = families[rnd.Next(families.Length)],
            Given = new List<string>
            {
                names[rnd.Next(names.Length)],
                names[rnd.Next(names.Length)]
            }
        },
        Gender = genders[rnd.Next(genders.Length)],
        BirthDate = DateTime.UtcNow.AddDays(-rnd.Next(0, 365)),
        Active = rnd.Next(0, 2) == 0
    };

    var response = await client.PostAsJsonAsync("/api/patients", patient);

    if (response.IsSuccessStatusCode)
    {
        Console.WriteLine($"{i}/100 — OK");
    }
    else
    {
        Console.WriteLine($"{i}/100 — FAIL: {response.StatusCode}");
    }

}

Console.WriteLine("Done!");