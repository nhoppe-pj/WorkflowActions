Console.WriteLine(Funkcje.UtworzPowitanie("World"));

public static class Funkcje
{
    public static string UtworzPowitanie(string imie)
    {
        string[] imiona = imie.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return "Hello, " + string.Join(" ", imiona) + "!";
    }
}
