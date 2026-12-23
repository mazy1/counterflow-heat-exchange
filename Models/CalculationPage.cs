namespace HeatExchange.Models;

public sealed record CalculationPage(HeatInput Input, HeatResult? Result, string? VariantName = null);
