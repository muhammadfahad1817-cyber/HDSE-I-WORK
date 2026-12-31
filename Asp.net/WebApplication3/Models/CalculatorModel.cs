
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class CalculatorModel
    {
        [Required(ErrorMessage = "First number is required.")]
        public decimal? Number1 { get; set; }

        [Required(ErrorMessage = "Second number is required.")]
        public decimal? Number2 { get; set; }

        [Required(ErrorMessage = "Please select an operation.")]
        public string Operation { get; set; } = "+";

        public decimal? Result { get; set; }

        public string? ErrorMessage { get; set; }

        public string MathFunction { get; set; } = "None";

        public decimal? MathResult { get; set; }
    }
}
