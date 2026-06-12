using UnitConversion.Models;
namespace UnitConversion.Services

{

    public class UnitConversionService : IUnitConversionService
    {
        private readonly Dictionary<string, Dictionary<string, double>> _conversionFactors =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["length"] = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["meter"] = 1,
                    ["kilometer"] = 1000,
                    ["centimeter"] = 0.01,
                    ["millimeter"] = 0.001,
                    ["foot"] = 0.3048,
                    ["inch"] = 0.0254,
                    ["mile"] = 1609.344
                },
                ["weight"] = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["kilogram"] = 1,
                    ["gram"] = 0.001,
                    ["milligram"] = 0.000001,
                    ["pound"] = 0.45359237,
                    ["ounce"] = 0.0283495231
                }
            };

        public ConversionResponse Convert(ConversionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Category))
                throw new ArgumentException("Category is required.");

            if (string.IsNullOrWhiteSpace(request.FromUnit))
                throw new ArgumentException("FromUnit is required.");

            if (string.IsNullOrWhiteSpace(request.ToUnit))
                throw new ArgumentException("ToUnit is required.");

            double result = request.Category.Equals("temperature", StringComparison.OrdinalIgnoreCase)
                ? ConvertTemperature(request.Value, request.FromUnit, request.ToUnit)
                : ConvertUsingFactor(request.Category, request.Value, request.FromUnit, request.ToUnit);

            return new ConversionResponse
            {
                Category = request.Category,
                FromUnit = request.FromUnit,
                ToUnit = request.ToUnit,
                InputValue = request.Value,
                ConvertedValue = Math.Round(result, 4)
            };
        }

        private double ConvertUsingFactor(string category, double value, string fromUnit, string toUnit)
        {
            if (!_conversionFactors.ContainsKey(category))
                throw new ArgumentException($"Unsupported category: {category}");

            var units = _conversionFactors[category];

            if (!units.ContainsKey(fromUnit))
                throw new ArgumentException($"Unsupported from unit: {fromUnit}");

            if (!units.ContainsKey(toUnit))
                throw new ArgumentException($"Unsupported to unit: {toUnit}");

            double baseValue = value * units[fromUnit];
            return baseValue / units[toUnit];
        }

        private double ConvertTemperature(double value, string fromUnit, string toUnit)
        {
            double celsius = fromUnit.ToLower() switch
            {
                "celsius" => value,
                "fahrenheit" => (value - 32) * 5 / 9,
                "kelvin" => value - 273.15,
                _ => throw new ArgumentException($"Unsupported from unit: {fromUnit}")
            };

            return toUnit.ToLower() switch
            {
                "celsius" => celsius,
                "fahrenheit" => celsius * 9 / 5 + 32,
                "kelvin" => celsius + 273.15,
                _ => throw new ArgumentException($"Unsupported to unit: {toUnit}")
            };
        }
    }
}
