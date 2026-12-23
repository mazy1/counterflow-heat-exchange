using HeatExchange.Models;

namespace HeatExchange.Services;

public sealed class HeatCalculator
{
    public HeatResult Calculate(HeatInput input)
    {
        var area = Math.PI * input.Diameter * input.Diameter / 4;
        var solidRate = 1000 * input.SolidFlow * input.SolidHeatCapacity;
        var gasRate = 1000 * input.GasVelocity * area * input.GasVolumetricHeatCapacity;
        var minRate = Math.Min(solidRate, gasRate);
        var maxRate = Math.Max(solidRate, gasRate);
        var rateGap = (maxRate - minRate) / maxRate;
        var ntu = input.VolumetricCoefficient * area * input.Height / minRate;

        var exponentMagnitude = ntu * rateGap;
        var attenuation = OneMinusExp(exponentMagnitude);
        var effectiveness = rateGap == 0
            ? ntu / (1 + ntu)
            : attenuation / (rateGap + (minRate / maxRate) * attenuation);
        var duty = effectiveness * minRate * (input.SolidInlet - input.GasInlet);
        var exponent = solidRate >= gasRate ? exponentMagnitude : -exponentMagnitude;

        var points = new TemperaturePoint[input.Intervals + 1];
        for (var index = 0; index <= input.Intervals; index++)
        {
            var fraction = (double)index / input.Intervals;
            var solid = input.SolidInlet - duty / solidRate * TransferredFraction(fraction, exponent);
            var gas = input.GasInlet + duty / gasRate * TransferredFraction(1 - fraction, -exponent);
            points[index] = new TemperaturePoint(input.Height * fraction, solid, gas);
        }

        var solidDuty = solidRate * (input.SolidInlet - points[^1].Solid);
        var gasDuty = gasRate * (points[0].Gas - input.GasInlet);
        return new HeatResult(area, solidRate, gasRate, ntu, effectiveness, duty,
            Math.Abs(solidDuty - gasDuty), points);
    }

    // Fraction of the total heat exchanged between the top and the selected depth.
    private static double TransferredFraction(double fraction, double exponent)
    {
        if (exponent == 0)
            return fraction;
        if (exponent < 0)
            return OneMinusExp(-exponent * fraction) / OneMinusExp(-exponent);

        // Factoring out exp(exponent) keeps all exponential arguments nonpositive.
        return Math.Exp(-exponent * (1 - fraction))
            * OneMinusExp(exponent * fraction) / OneMinusExp(exponent);
    }

    private static double OneMinusExp(double x)
    {
        // Taylor expansion avoids cancellation when x is close to zero.
        return x < 1e-4
            ? x * (1 - x / 2 + x * x / 6 - x * x * x / 24)
            : 1 - Math.Exp(-x);
    }
}
