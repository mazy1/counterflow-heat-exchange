using HeatExchange.Models;
using HeatExchange.Services;
using Microsoft.AspNetCore.Mvc;

namespace HeatExchange.Controllers;

public sealed class CalculatorController(HeatCalculator calculator, CalculationStore store) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var input = HeatInput.ControlCase();
        return View(new CalculationPage(input, calculator.Calculate(input)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index([Bind(Prefix = "Input")] HeatInput input, string? variantName)
    {
        return View(new CalculationPage(input,
            ModelState.IsValid ? calculator.Calculate(input) : null, variantName));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(
        [Bind(Prefix = "Input")] HeatInput input,
        string? variantName,
        CancellationToken cancellationToken)
    {
        var name = variantName?.Trim();
        if (string.IsNullOrEmpty(name) || name.Length > 80 || name.Any(char.IsControl))
            ModelState.AddModelError(nameof(CalculationPage.VariantName),
                "Введите название от 1 до 80 символов.");

        if (!ModelState.IsValid)
        {
            var inputIsValid = ModelState
                .Where(entry => entry.Key.StartsWith("Input.", StringComparison.OrdinalIgnoreCase))
                .All(entry => entry.Value?.Errors.Count is not > 0);
            return View("Index", new CalculationPage(input,
                inputIsValid ? calculator.Calculate(input) : null, variantName));
        }

        var saved = await store.SaveAsync(name!, input, cancellationToken);
        TempData["Notice"] = "Вариант сохранён.";
        return RedirectToAction(nameof(Open), new { id = saved.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Saved(CancellationToken cancellationToken)
    {
        return View(await store.ListAsync(cancellationToken));
    }

    [HttpGet("Calculator/Open/{id:guid}")]
    public async Task<IActionResult> Open(Guid id, CancellationToken cancellationToken)
    {
        var saved = await store.FindAsync(id, cancellationToken);
        if (saved is null)
            return NotFound();

        return View("Index", new CalculationPage(saved.Input, calculator.Calculate(saved.Input), saved.Name));
    }

    [Route("/Error")]
    public IActionResult Error()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return View();
    }
}
