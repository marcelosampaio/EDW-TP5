
using EDW_TP5.Data;
using EDW_TP5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VendedorModel = EDW_TP5.Models.Vendedor;

namespace EDW_TP5.Pages.Vendedor;

public class IndexModel(EdwDbContext context) : PageModel
{
    public IList<VendedorModel> Vendedores { get; set; } = [];

    public IList<Produto> Produtos { get; set; } = [];

    [BindProperty]
    public int? VendedorId { get; set; }

    [BindProperty]
    public string QrCode { get; set; } = string.Empty;

    [BindProperty]
    public int? ProdutoId { get; set; }

    [BindProperty]
    public int Quantidade { get; set; } = 1;

    public CarteiraDigital? Carteira { get; set; }

    public string? Mensagem { get; set; }

    public bool ConsumoRegistrado { get; set; }

    public decimal? ValorSolicitado { get; set; }

    public decimal? SaldoAnterior { get; set; }

    public decimal? SaldoAtualizado { get; set; }

    public string? ProdutoConsumido { get; set; }

    public int QuantidadeConsumida { get; set; }

    public async Task OnGetAsync()
    {
        await CarregarVendedoresAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await CarregarVendedoresAsync();

        var vendedor = await CarregarVendedorAsync();

        if (vendedor is null)
        {
            Mensagem = "Vendedor não encontrado.";
            return Page();
        }

        Produtos = vendedor.PontoDeVenda.Produtos
            .OrderBy(produto => produto.Nome)
            .ToList();

        if (string.IsNullOrWhiteSpace(QrCode))
        {
            Mensagem = "Informe o QR Code da carteira.";
            return Page();
        }

        Carteira = await context.CarteirasDigitais
            .SingleOrDefaultAsync(carteira =>
                carteira.QrCode == QrCode.Trim() &&
                carteira.EventoId == 1);

        if (Carteira is null)
        {
            Mensagem = "Carteira não encontrada.";
            return Page();
        }

        if (ProdutoId is null)
        {
            return Page();
        }

        if (Quantidade <= 0)
        {
            Mensagem = "A quantidade deve ser maior que zero.";
            return Page();
        }

        var produto = Produtos.SingleOrDefault(
            produto => produto.ProdutoId == ProdutoId);

        if (produto is null)
        {
            Mensagem = "Produto não disponível neste ponto de venda.";
            return Page();
        }

        var valorTotal = produto.Preco * Quantidade;

        SaldoAnterior = Carteira.Saldo;
        ValorSolicitado = valorTotal;

        if (Carteira.Saldo < valorTotal)
        {
            Mensagem = "Saldo insuficiente para realizar o consumo.";
            return Page();
        }

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        Carteira.Saldo -= valorTotal;

        context.Consumos.Add(new Consumo
        {
            DataHora = DateTime.Now,
            Quantidade = Quantidade,
            Valor = valorTotal,
            CarteiraDigitalId = Carteira.CarteiraDigitalId,
            ProdutoId = produto.ProdutoId,
            VendedorId = vendedor.FuncionarioId
        });

        await context.SaveChangesAsync();
        await transaction.CommitAsync();

        ConsumoRegistrado = true;
        Mensagem = "Consumo registrado com sucesso!";

        ProdutoConsumido = produto.Nome;
        QuantidadeConsumida = Quantidade;
        SaldoAtualizado = Carteira.Saldo;

        ProdutoId = null;
        Quantidade = 1;

        return Page();
    }

    private async Task<VendedorModel?> CarregarVendedorAsync()
    {
        if (VendedorId is null)
        {
            return null;
        }

        return await context.Set<VendedorModel>()
            .Include(vendedor => vendedor.PontoDeVenda)
                .ThenInclude(ponto => ponto.Produtos)
            .SingleOrDefaultAsync(
                vendedor => vendedor.FuncionarioId == VendedorId);
    }

    private async Task CarregarVendedoresAsync()
    {
        Vendedores = await context.Set<VendedorModel>()
            .Include(vendedor => vendedor.PontoDeVenda)
            .OrderBy(vendedor => vendedor.Nome)
            .AsNoTracking()
            .ToListAsync();
    }
}
