
using EDW_TP5.Models;
using EDW_TP5.Pages.Caixa;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VendedorModel = EDW_TP5.Pages.Vendedor.IndexModel;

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

    [Fact]
    public async Task CarteiraDigital_DeveSerCriadaComSaldoValido()
    {
        using var database = new TestDatabase();
        var context = database.Context;
        var page = new IndexModel(context)
        {
            SaldoInicial = 50.00m
        };

        var result = await page.OnPostAsync();

        Assert.IsType<PageResult>(result);
        Assert.NotNull(page.CarteiraCriada);
        Assert.Equal(32, page.CarteiraCriada.QrCode.Length);
        Assert.Equal(50.00m, page.CarteiraCriada.Saldo);
        Assert.Equal(1, page.CarteiraCriada.EventoId);

        var carteiraSalva = Assert.Single(context.CarteirasDigitais);
        Assert.Equal(page.CarteiraCriada.QrCode, carteiraSalva.QrCode);
        Assert.Equal(50.00m, carteiraSalva.Saldo);
    }

    [Fact]
    public async Task CarteiraDigital_NaoDeveSerCriadaComSaldoZero()
    {
        using var database = new TestDatabase();
        var context = database.Context;
        var page = new IndexModel(context)
        {
            SaldoInicial = 0m
        };

        var result = await page.OnPostAsync();

        Assert.IsType<PageResult>(result);
        Assert.Null(page.CarteiraCriada);
        Assert.True(page.ModelState.ContainsKey(nameof(page.SaldoInicial)));
        Assert.Empty(context.CarteirasDigitais);
    }

    [Fact]
    public async Task CarteiraDigital_NaoDeveSerCriadaComSaldoNegativo()
    {
        using var database = new TestDatabase();
        var context = database.Context;
        var page = new IndexModel(context)
        {
            SaldoInicial = -10.00m
        };

        var result = await page.OnPostAsync();

        Assert.IsType<PageResult>(result);
        Assert.Null(page.CarteiraCriada);
        Assert.True(page.ModelState.ContainsKey(nameof(page.SaldoInicial)));
        Assert.Empty(context.CarteirasDigitais);
    }

    [Fact]
    public async Task CarteiraDigital_NaoDeveSerCriadaQuandoEventoNaoExiste()
    {
        using var database = new TestDatabase();
        var context = database.Context;

        var evento = context.Eventos.Single();
        context.Eventos.Remove(evento);
        await context.SaveChangesAsync();

        var page = new IndexModel(context)
        {
            SaldoInicial = 50.00m
        };

        var result = await page.OnPostAsync();

        Assert.IsType<PageResult>(result);
        Assert.Null(page.CarteiraCriada);
        Assert.True(page.ModelState.ContainsKey(string.Empty));
        Assert.Empty(context.CarteirasDigitais);
    }

    [Fact]
    public async Task Consumo_DeveSerRegistradoComSaldoSuficiente()
    {
        using var database = new TestDatabase();
        var context = database.Context;

        var carteira = new CarteiraDigital
        {
            QrCode = Guid.NewGuid().ToString("N"),
            Saldo = 50.00m,
            EventoId = 1
        };

        context.CarteirasDigitais.Add(carteira);
        await context.SaveChangesAsync();

        var page = new VendedorModel(context)
        {
            VendedorId = 3,
            QrCode = carteira.QrCode,
            ProdutoId = 1,
            Quantidade = 2
        };

        var result = await page.OnPostAsync();

        Assert.IsType<PageResult>(result);
        Assert.True(page.ConsumoRegistrado);
        Assert.Equal(20.00m, page.ValorSolicitado);
        Assert.Equal(50.00m, page.SaldoAnterior);
        Assert.Equal(30.00m, page.SaldoAtualizado);

        var consumo = Assert.Single(context.Consumos);
        Assert.Equal(2, consumo.Quantidade);
        Assert.Equal(20.00m, consumo.Valor);
        Assert.Equal(carteira.CarteiraDigitalId, consumo.CarteiraDigitalId);

        Assert.Equal(30.00m, carteira.Saldo);
    }

    [Fact]
    public async Task Consumo_NaoDeveSerRegistradoComSaldoInsuficiente()
    {
        using var database = new TestDatabase();
        var context = database.Context;

        var carteira = new CarteiraDigital
        {
            QrCode = Guid.NewGuid().ToString("N"),
            Saldo = 5.00m,
            EventoId = 1
        };

        context.CarteirasDigitais.Add(carteira);
        await context.SaveChangesAsync();

        var page = new VendedorModel(context)
        {
            VendedorId = 3,
            QrCode = carteira.QrCode,
            ProdutoId = 1,
            Quantidade = 1
        };

        var result = await page.OnPostAsync();

        Assert.IsType<PageResult>(result);
        Assert.False(page.ConsumoRegistrado);
        Assert.Equal(5.00m, page.SaldoAnterior);
        Assert.Equal(10.00m, page.ValorSolicitado);
        Assert.Equal(5.00m, carteira.Saldo);
        Assert.Empty(context.Consumos);
    }

    [Fact]
    public async Task Consumo_NaoDeveSerRegistradoComQuantidadeInvalida()
    {
        using var database = new TestDatabase();
        var context = database.Context;

        var carteira = new CarteiraDigital
        {
            QrCode = Guid.NewGuid().ToString("N"),
            Saldo = 50.00m,
            EventoId = 1
        };

        context.CarteirasDigitais.Add(carteira);
        await context.SaveChangesAsync();

        var page = new VendedorModel(context)
        {
            VendedorId = 3,
            QrCode = carteira.QrCode,
            ProdutoId = 1,
            Quantidade = 0
        };

        var result = await page.OnPostAsync();

        Assert.IsType<PageResult>(result);
        Assert.False(page.ConsumoRegistrado);
        Assert.Equal(50.00m, carteira.Saldo);
        Assert.Empty(context.Consumos);
    }

    [Fact]
    public async Task Consumo_NaoDeveAceitarProdutoDeOutroPontoDeVenda()
    {
        using var database = new TestDatabase();
        var context = database.Context;

        var carteira = new CarteiraDigital
        {
            QrCode = Guid.NewGuid().ToString("N"),
            Saldo = 50.00m,
            EventoId = 1
        };

        context.CarteirasDigitais.Add(carteira);
        await context.SaveChangesAsync();

        var page = new VendedorModel(context)
        {
            VendedorId = 3,
            QrCode = carteira.QrCode,
            ProdutoId = 4,
            Quantidade = 1
        };

        var result = await page.OnPostAsync();

        Assert.IsType<PageResult>(result);
        Assert.False(page.ConsumoRegistrado);
        Assert.Equal(50.00m, carteira.Saldo);
        Assert.Empty(context.Consumos);
    }

    [Fact]
    public async Task Consumo_NaoDeveSerRegistradoComQrCodeInexistente()
    {
        using var database = new TestDatabase();
        var context = database.Context;

        var page = new VendedorModel(context)
        {
            VendedorId = 3,
            QrCode = Guid.NewGuid().ToString("N"),
            ProdutoId = 1,
            Quantidade = 1
        };

        var result = await page.OnPostAsync();

        Assert.IsType<PageResult>(result);
        Assert.False(page.ConsumoRegistrado);
        Assert.Empty(context.Consumos);
        Assert.Empty(context.CarteirasDigitais);
    }
}
