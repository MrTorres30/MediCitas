using Microsoft.Playwright;

namespace MediCitas.Tests;

public class MediCitasE2ETests
{
    private const string BaseUrl = "http://localhost:5150";

    [Fact(Skip = "Ejecutar manualmente con la app corriendo en http://localhost:5150 para demostración")]
    public async Task FlujoCompleto_NavegarYRegistrarPaciente_DebeMostrarEnLista()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false,
            SlowMo = 400
        });

        var page = await browser.NewPageAsync();
        await page.GotoAsync(BaseUrl);

        await page.ClickAsync("text=Pacientes");
        await page.ClickAsync("text=+ Registrar Paciente");

        var cedulaUnica = $"001-{DateTime.Now:HHmmss}-9";
        await page.FillAsync("#NombreCompleto", "Ana Rodríguez");
        await page.FillAsync("#Cedula", cedulaUnica);
        await page.FillAsync("#Telefono", "809-555-9988");
        await page.FillAsync("#Email", "ana.rodriguez@email.com");
        await page.ClickAsync("button:has-text('Guardar')");

        await page.WaitForSelectorAsync($"text={cedulaUnica}");
        Assert.True(await page.IsVisibleAsync($"text={cedulaUnica}"));
    }
}
