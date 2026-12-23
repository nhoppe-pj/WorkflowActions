namespace MojaAplikacja;

public partial class Program
{
    static void Main(string[] args)
    {
        string? imie = args.Length > 0 ? args[0] : null;
        Console.WriteLine(UtworzPowitanie(imie));
    }
}
