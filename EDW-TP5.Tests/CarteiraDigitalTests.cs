using EDW_TP5.Models;

namespace EDW_TP5.Tests;

public class CarteiraDigitalTests
{
    [Fact]
    public void Database_DeveCarregarDadosIniciais()
    {
        using var database = new TestDatabase();
        var context = database.Context;

        Assert.Single(context.Eventos);
        Assert.Equal("Dezembro Junino", context.Eventos.Single().Nome);

        Assert.Equal(2, context.PontosDeVenda.Count());
        Assert.Equal(4, context.Produtos.Count());
        Assert.Equal(4, context.Set<Funcionario>().Count());
        
    }
}