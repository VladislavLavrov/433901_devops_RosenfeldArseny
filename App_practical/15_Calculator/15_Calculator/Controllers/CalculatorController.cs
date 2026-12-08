using System.Diagnostics.Metrics;
using Calculator15.Models;
using Microsoft.AspNetCore.Mvc;

namespace Calculator15.Controllers;

public sealed class CalculatorController : Controller
{
    private static readonly Meter Meter = new("Calculator15");
    private static readonly Counter<long> Calculations = Meter.CreateCounter<long>("calculator.operations");

    [HttpGet]
    public IActionResult Index() => View(new CalculatorViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(CalculatorViewModel model)
    {
        model.Result = null;
        if (!ModelState.IsValid || model.A is null || model.B is null)
            return View(model);
        var a = model.A.Value;
        var b = model.B.Value;
        if (model.Operation is not ("add" or "subtract" or "multiply" or "divide"))
        {
            ModelState.AddModelError(nameof(model.Operation), "Выберите допустимую операцию.");
            return View(model);
        }
        if (model.Operation == "divide" && b == 0)
        {
            ModelState.AddModelError(nameof(model.B), "Деление на ноль невозможно.");
            return View(model);
        }
        try
        {
            model.Result = model.Operation switch
            {
                "add" => a + b,
                "subtract" => a - b,
                "multiply" => a * b,
                "divide" => a / b,
                _ => throw new InvalidOperationException()
            };
            Calculations.Add(1, new KeyValuePair<string, object?>("operation", model.Operation));
        }
        catch (OverflowException)
        {
            ModelState.AddModelError(string.Empty, "Результат выходит за допустимый диапазон.");
        }
        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => StatusCode(500, "Внутренняя ошибка приложения.");
}
