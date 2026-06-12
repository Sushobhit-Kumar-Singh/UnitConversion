using System;
using System.Collections.Generic;
using System.Globalization;
using UnitConversion.Api.Models;

namespace UnitConversion.Api.Services
{
    public class UnitConversionService : IUnitConversionService
    {
        private static readonly Dictionary<string, double> LengthToMeters = new(StringComparer.OrdinalIgnoreCase)
        {
            { "meter", 1.0 },
            { "meters", 1.0 },
            { "m", 1.0 },
            { "kilometer", 1000.0 },
            { "kilometers", 1000.0 },
            { "km", 1000.0 },
            { "centimeter", 0.01 },
            { "centimeters", 0.01 },
            { "cm", 0.01 },
            { "millimeter", 0.001 },
            { "millimeters", 0.001 },
            { "mm", 0.001 },
            { "inch", 0.0254 },
            { "inches", 0.0254 },
            { "in", 0.0254 },
            { "foot", 0.3048 },
            { "feet", 0.3048 },
            { "ft", 0.3048 },
            { "yard", 0.9144 },
            { "yards", 0.9144 },
            { "yd", 0.9144 },
            { "mile", 1609.344 },
            { "miles", 1609.344 },
            { "mi", 1609.344 }
        };

        private static readonly Dictionary<string, double> WeightToKilograms = new(StringComparer.OrdinalIgnoreCase)
        {
            { "kilogram", 1.0 },
            { "kilograms", 1.0 },
            { "kg", 1.0 },
            { "gram", 0.001 },
            { "grams", 0.001 },
            { "g", 0.001 },
            { "milligram", 0.000001 },
            { "milligrams", 0.000001 },
            { "mg", 0.000001 },
            { "pound", 0.45359237 },
            { "pounds", 0.45359237 },
            { "lb", 0.45359237 },
            { "ounce", 0.028349523125 },
            { "ounces", 0.028349523125 },
            { "oz", 0.028349523125 }
        };

        private static readonly HashSet<string> TemperatureUnits = new(StringComparer.OrdinalIgnoreCase)
        {
            "celsius", "c", "fahrenheit", "f", "kelvin", "k"
        };

        public ConversionResponse Convert(ConversionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FromUnit) || string.IsNullOrWhiteSpace(request.ToUnit))
            {
                throw new ArgumentException("Both FromUnit and ToUnit must be specified.");
            }

            var from = request.FromUnit.Trim();
            var to = request.ToUnit.Trim();

            var category = DetermineCategory(request.Category, from, to)
                ?? throw new ArgumentException($"Unable to determine category for units '{from}' and '{to}'.");

            double convertedValue = category switch
            {
                "length" => ConvertLength(request.Value, from, to),
                "weight" => ConvertWeight(request.Value, from, to),
                "temperature" => ConvertTemperature(request.Value, from, to),
                _ => throw new ArgumentException($"Unsupported category: {category}")
            };

            return new ConversionResponse
            {
                OriginalValue = request.Value,
                FromUnit = from,
                ToUnit = to,
                ConvertedValue = convertedValue,
                Category = category
            };
        }

        private static string? DetermineCategory(string? explicitCategory, string from, string to)
        {
            if (!string.IsNullOrWhiteSpace(explicitCategory))
            {
                return explicitCategory.Trim().ToLowerInvariant();
            }

            var fromIsLength = LengthToMeters.ContainsKey(from);
            var toIsLength = LengthToMeters.ContainsKey(to);
            if (fromIsLength || toIsLength)
            {
                if (fromIsLength && toIsLength) return "length";
                throw new ArgumentException("Mismatched units: one of the units is a length unit while the other is not.");
            }

            var fromIsWeight = WeightToKilograms.ContainsKey(from);
            var toIsWeight = WeightToKilograms.ContainsKey(to);
            if (fromIsWeight || toIsWeight)
            {
                if (fromIsWeight && toIsWeight) return "weight";
                throw new ArgumentException("Mismatched units: one of the units is a weight unit while the other is not.");
            }

            var fromIsTemp = TemperatureUnits.Contains(from);
            var toIsTemp = TemperatureUnits.Contains(to);
            if (fromIsTemp || toIsTemp)
            {
                if (fromIsTemp && toIsTemp) return "temperature";
                throw new ArgumentException("Mismatched units: one of the units is a temperature unit while the other is not.");
            }

            return null;
        }

        private static double ConvertLength(double value, string from, string to)
        {
            if (!LengthToMeters.TryGetValue(from, out var fromFactor))
                throw new ArgumentException($"Unknown length unit '{from}'.");

            if (!LengthToMeters.TryGetValue(to, out var toFactor))
                throw new ArgumentException($"Unknown length unit '{to}'.");

            // value (in 'from' units) -> meters -> target units
            var meters = value * fromFactor;
            return meters / toFactor;
        }

        private static double ConvertWeight(double value, string from, string to)
        {
            if (!WeightToKilograms.TryGetValue(from, out var fromFactor))
                throw new ArgumentException($"Unknown weight unit '{from}'.");

            if (!WeightToKilograms.TryGetValue(to, out var toFactor))
                throw new ArgumentException($"Unknown weight unit '{to}'.");

            var kilos = value * fromFactor;
            return kilos / toFactor;
        }

        private static double ConvertTemperature(double value, string from, string to)
        {
            // Normalize unit tokens
            string Normalize(string u) => u.Trim().ToLowerInvariant() switch
            {
                "c" => "celsius",
                "f" => "fahrenheit",
                "k" => "kelvin",
                _ => u.ToLowerInvariant()
            };

            var f = Normalize(from);
            var t = Normalize(to);

            // convert input to celsius
            double valueInCelsius = f switch
            {
                "celsius" => value,
                "fahrenheit" => (value - 32.0) * 5.0 / 9.0,
                "kelvin" => value - 273.15,
                _ => throw new ArgumentException($"Unknown temperature unit '{from}'.")
            };

            // convert celsius to target
            return t switch
            {
                "celsius" => valueInCelsius,
                "fahrenheit" => (valueInCelsius * 9.0 / 5.0) + 32.0,
                "kelvin" => valueInCelsius + 273.15,
                _ => throw new ArgumentException($"Unknown temperature unit '{to}'.")
            };
        }
    }
}