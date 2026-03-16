using Hospital.Domain.ValueObjects;

namespace Hospital.Application.Common;
public static class FhirDateParser
{
    private static readonly string[] Prefixes = { "eq", "ne", "gt", "lt", "ge", "le", "sa", "eb", "ap" };

    public static bool TryParse(string raw, out DateSearchParam? param)
    {
        param = null;

        var prefix = Prefixes.FirstOrDefault(p => raw.StartsWith(p, StringComparison.OrdinalIgnoreCase));
        if (prefix == null)
        {
            return false;
        }

        var datePart = raw.Substring(prefix.Length);
        if (!DateTime.TryParse(datePart, out var dt))
        {
            return false;
        }

        param = new DateSearchParam(prefix, dt);
        return true;
    }
}
