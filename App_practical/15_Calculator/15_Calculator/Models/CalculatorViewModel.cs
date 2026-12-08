using System.ComponentModel.DataAnnotations;

namespace Calculator15.Models;

public sealed class CalculatorViewModel
{
    [Required(ErrorMessage = "Введите первое число.")]
    public decimal? A { get; set; }
    [Required(ErrorMessage = "Введите второе число.")]
    public decimal? B { get; set; }
    [Required]
    public string Operation { get; set; } = "add";
    public decimal? Result { get; set; }
}
