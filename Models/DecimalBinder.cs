using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace HeatExchange.Models;

public sealed class DecimalBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext context)
    {
        var value = context.ValueProvider.GetValue(context.ModelName);
        if (value != ValueProviderResult.None)
            context.ModelState.SetModelValue(context.ModelName, value);

        var text = value.FirstValue?.Trim().Replace(',', '.');
        const NumberStyles style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
        if (double.TryParse(text, style, CultureInfo.InvariantCulture, out var number)
            && double.IsFinite(number))
        {
            context.Result = ModelBindingResult.Success(number);
        }
        else
        {
            context.ModelState.TryAddModelError(context.ModelName,
                "Введите число. Дробную часть можно отделить точкой или запятой.");
        }

        return Task.CompletedTask;
    }
}
