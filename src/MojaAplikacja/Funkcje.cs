namespace MojaAplikacja;

public partial class Program
{
    public static string UtworzPowitanie(string? imie)
    {
        if (string.IsNullOrWhiteSpace(imie)) return "Witaj, świecie!";

        return $"Witaj, {imie.Trim()}!";
    }
}
