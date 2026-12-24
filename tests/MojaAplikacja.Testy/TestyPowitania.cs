using Xunit;

namespace MojaAplikacja.Testy;

public class TestyPowitania
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  \t ")]
    public void PowitanieBezImienia(string? imie)
    {
        Assert.Equal("Witaj, świecie!", Program.UtworzPowitanie(imie));
    }

    [Fact]
    public void PowitaniePoImieniu()
    {
        Assert.Equal("Witaj, Łucja!", Program.UtworzPowitanie("Łucja"));
    }

    [Fact]
    public void UsuwanieSkrajnychSpacji()
    {
        Assert.Equal("Witaj, Anna Maria!", Program.UtworzPowitanie("  Anna Maria  "));
    }

    [Fact]
    public void JednaSpacjaMiedzyImionami()
    {
        Assert.Equal("Witaj, Anna Maria!", Program.UtworzPowitanie("Anna   Maria"));
    }
}
