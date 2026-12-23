namespace HeatExchange.Models;

public sealed record TemperaturePoint(double Depth, double Solid, double Gas)
{
    public double Difference => Solid - Gas;
}

public sealed record HeatResult(
    double Area,
    double SolidCapacityRate,
    double GasCapacityRate,
    double Ntu,
    double Effectiveness,
    double DutyWatts,
    double BalanceErrorWatts,
    IReadOnlyList<TemperaturePoint> Points)
{
    public double SolidOutlet => Points[^1].Solid;
    public double GasOutlet => Points[0].Gas;
}
