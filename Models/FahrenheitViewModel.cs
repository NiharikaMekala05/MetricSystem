using System.ComponentModel.DataAnnotations;

namespace MetricSystem.Models
{
    public class FahrenheitViewModel
    {
        [Required(ErrorMessage = "Fahrenheit value is required")]
        [Range(1, 1000, ErrorMessage =
               "Fahrenheit value is required")]
        public double? Fahrenheit { get; set; }

        public double? Celsius { get; set; }

        


        public double ConvertTemperature()
        {

            return (Fahrenheit!.Value - 32) * 5.0 / 9.0;
        }
    }
}