using EDW_TP5.Data;
using EDW_TP5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EDW_TP5.Pages.Caixa;

public class IndexModel(EdwDbContext context) : PageModel
{
    [BindProperty]
    public decimal SaldoInicial { get; set; }

    public CarteiraDigital? CarteiraCriada { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (SaldoInicial <= 0)
        {
            ModelState.AddModelError(
                nameof(SaldoInicial),
                "O saldo inicial deve ser maior que zero."
            );

            return Page();
        }

        var evento = await context.Eventos
            .SingleOrDefaultAsync(evento => evento.EventoId == 1);

        if (evento is null)
        {
            ModelState.AddModelError(
                string.Empty,
                "O evento não foi encontrado."
            );

            return Page();
        }

        CarteiraCriada = new CarteiraDigital
        {
            QrCode = Guid.NewGuid().ToString("N"),
            Saldo = SaldoInicial,
            EventoId = evento.EventoId
        };

        context.CarteirasDigitais.Add(CarteiraCriada);
        await context.SaveChangesAsync();

        return Page();
    }
}