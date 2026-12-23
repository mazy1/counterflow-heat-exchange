using System.Globalization;
using HeatExchange.Services;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews(options =>
{
    var messages = options.ModelBindingMessageProvider;
    messages.SetMissingBindRequiredValueAccessor(_ => "Заполните это поле.");
    messages.SetValueMustNotBeNullAccessor(_ => "Заполните это поле.");
    messages.SetAttemptedValueIsInvalidAccessor((_, _) => "Укажите целое число.");
});
builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
builder.Services.AddSingleton<HeatCalculator>();
builder.Services.AddSingleton<CalculationStore>();

var app = builder.Build();
var culture = CultureInfo.GetCultureInfo("ru-RU");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(culture),
    SupportedCultures = [culture],
    SupportedUICultures = [culture]
});
if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Error");

app.UseStaticFiles();
app.MapControllerRoute("default", "{controller=Calculator}/{action=Index}/{id?}");
app.Run();
