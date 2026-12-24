namespace MojaAplikacja;

public partial class Program
{
    public static string UtworzPowitanie(string? imie)
    {
        if (string.IsNullOrWhiteSpace(imie)) return "Witaj, świecie!";

        string[] imiona = imie.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string pelneImie = string.Join(" ", imiona);
        return $"Witaj, {pelneImie}!";
    }
}
