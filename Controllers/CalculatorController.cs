using HeatExchange.Models;
using HeatExchange.Services;
using Microsoft.AspNetCore.Mvc;

namespace HeatExchange.Controllers;

public sealed class CalculatorController(HeatCalculator calculator) : Controller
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

    [Route("/Error")]
    public IActionResult Error()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return View();
    }
}
