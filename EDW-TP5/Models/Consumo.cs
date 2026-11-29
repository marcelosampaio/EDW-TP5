namespace EDW_TP5.Models;

public class Consumo
{
    public int ConsumoId { get; set; }
    public DateTime DataHora { get; set; }
    public int Quantidade { get; set; }
    public decimal Valor { get; set; }

    public int CarteiraDigitalId { get; set; }
    public CarteiraDigital CarteiraDigital { get; set; } = null!;

    public int ProdutoId { get; set; }
    public Produto Produto { get; set; } = null!;

    public int VendedorId { get; set; }
    public Vendedor Vendedor { get; set; } = null!;
}