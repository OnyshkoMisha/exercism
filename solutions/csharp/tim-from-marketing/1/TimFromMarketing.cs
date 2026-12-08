using System;

static class Badge
{
    public static string Print(int? id, string name, string? department)
    {
        string dept = department?.ToUpper() ?? "OWNER";
        string prefix = id.HasValue ? $"[{id}] - " : "";
        return $"{prefix}{name} - {dept}";
    }
}
