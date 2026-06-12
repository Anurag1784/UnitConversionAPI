using UnitConversionAPI.Models;

namespace UnitConversionAPI.Services
{
    public class ConversionService : IConversionService
    {
        public ConversionResponse Convert(ConversionRequest request)
        {
            if (request == null)
                throw new Exception("Request cannot be null.");

            if (string.IsNullOrWhiteSpace(request.FromUnit) ||
                string.IsNullOrWhiteSpace(request.ToUnit))
            {
                throw new Exception("FromUnit and ToUnit are required.");
            }

            string from = request.FromUnit.Trim().ToLower();
            string to = request.ToUnit.Trim().ToLower();

            double result;

            // Length Conversions
            if (from == "meter" && to == "feet")
                result = request.Value * 3.28084;

            else if (from == "feet" && to == "meter")
                result = request.Value / 3.28084;

            else if (from == "meter" && to == "kilometer")
                result = request.Value / 1000;

            else if (from == "kilometer" && to == "meter")
                result = request.Value * 1000;

            else if (from == "meter" && to == "centimeter")
                result = request.Value * 100;

            else if (from == "centimeter" && to == "meter")
                result = request.Value / 100;

            // Temperature Conversions
            else if (from == "celsius" && to == "fahrenheit")
                result = (request.Value * 9 / 5) + 32;

            else if (from == "fahrenheit" && to == "celsius")
                result = (request.Value - 32) * 5 / 9;

            else if (from == "celsius" && to == "kelvin")
                result = request.Value + 273.15;

            else if (from == "kelvin" && to == "celsius")
                result = request.Value - 273.15;

            // Weight Conversions
            else if (from == "kg" && to == "pound")
                result = request.Value * 2.20462;

            else if (from == "pound" && to == "kg")
                result = request.Value / 2.20462;

            else if (from == "kg" && to == "gram")
                result = request.Value * 1000;

            else if (from == "gram" && to == "kg")
                result = request.Value / 1000;

            // Same Unit
            else if (from == to)
                result = request.Value;

            else
                throw new Exception(
                    $"Conversion from '{request.FromUnit}' to '{request.ToUnit}' is not supported.");

            return new ConversionResponse
            {
                OriginalValue = request.Value,
                FromUnit = request.FromUnit,
                ToUnit = request.ToUnit,
                ConvertedValue = Math.Round(result, 4)
            };
        }
    }
}