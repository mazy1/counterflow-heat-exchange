using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace HeatExchange.Models;

public sealed class HeatInput
{
    [Display(Name = "Высота слоя")]
    [ModelBinder(typeof(DecimalBinder))]
    [Range(0.01, 100, ErrorMessage = "Допустимый диапазон: 0,01–100 м.")]
    public double Height { get; set; }

    [Display(Name = "Диаметр аппарата")]
    [ModelBinder(typeof(DecimalBinder))]
    [Range(0.01, 100, ErrorMessage = "Допустимый диапазон: 0,01–100 м.")]
    public double Diameter { get; set; }

    [Display(Name = "Материал на входе")]
    [ModelBinder(typeof(DecimalBinder))]
    [Range(-273.15, 3000, ErrorMessage = "Допустимый диапазон: −273,15–3000 °C.")]
    public double SolidInlet { get; set; }

    [Display(Name = "Газ на входе")]
    [ModelBinder(typeof(DecimalBinder))]
    [Range(-273.15, 3000, ErrorMessage = "Допустимый диапазон: −273,15–3000 °C.")]
    public double GasInlet { get; set; }

    [Display(Name = "Массовый расход материала")]
    [ModelBinder(typeof(DecimalBinder))]
    [Range(0.001, 10000, ErrorMessage = "Допустимый диапазон: 0,001–10 000 кг/с.")]
    public double SolidFlow { get; set; }

    [Display(Name = "Скорость газа")]
    [ModelBinder(typeof(DecimalBinder))]
    [Range(0.001, 100, ErrorMessage = "Допустимый диапазон: 0,001–100 м/с.")]
    public double GasVelocity { get; set; }

    [Display(Name = "Теплоёмкость материала")]
    [ModelBinder(typeof(DecimalBinder))]
    [Range(0.01, 100, ErrorMessage = "Допустимый диапазон: 0,01–100 кДж/(кг·К).")]
    public double SolidHeatCapacity { get; set; }

    [Display(Name = "Объёмная теплоёмкость газа")]
    [ModelBinder(typeof(DecimalBinder))]
    [Range(0.01, 100, ErrorMessage = "Допустимый диапазон: 0,01–100 кДж/(м³·К).")]
    public double GasVolumetricHeatCapacity { get; set; }

    [Display(Name = "Объёмный коэффициент теплообмена")]
    [ModelBinder(typeof(DecimalBinder))]
    [Range(0, 1000000, ErrorMessage = "Допустимый диапазон: 0–1 000 000 Вт/(м³·К).")]
    public double VolumetricCoefficient { get; set; }

    [Display(Name = "Число интервалов")]
    [BindRequired]
    [Range(1, 1000, ErrorMessage = "Укажите от 1 до 1000 интервалов.")]
    public int Intervals { get; set; }

    public static HeatInput ControlCase() => new()
    {
        Height = 5,
        Diameter = 2.2,
        SolidInlet = 700,
        GasInlet = 20,
        SolidFlow = 1.72,
        GasVelocity = 0.78,
        SolidHeatCapacity = 1.49,
        GasVolumetricHeatCapacity = 1.32,
        VolumetricCoefficient = 2460,
        Intervals = 50
    };
}
