using Xunit;

public class TestyPowitania
{
    [Fact]
    public void DomyslnePowitanie()
    {
        Assert.Equal("Hello, World!", Funkcje.UtworzPowitanie("World"));
    }

    [Fact]
    public void PowitaniePoImieniu()
    {
        Assert.Equal("Hello, Łucja!", Funkcje.UtworzPowitanie("Łucja"));
    }

    [Fact]
    public void JednaSpacjaMiedzyImionami()
    {
        Assert.Equal("Hello, Anna Maria!", Funkcje.UtworzPowitanie("Anna   Maria"));
    }
}
