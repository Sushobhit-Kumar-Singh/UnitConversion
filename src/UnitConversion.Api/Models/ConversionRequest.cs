namespace UnitConversion.Api.Models
{
    public sealed class ConversionRequest
    {
        public double Value { get; set; }

        // e.g. "meter", "fahrenheit", "kilogram"
        public string FromUnit { get; set; } = string.Empty;

        // e.g. "foot", "celsius", "pound"
        public string ToUnit { get; set; } = string.Empty;

        // Optional: "length", "temperature", "weight" - service can infer if omitted
        public string? Category { get; set; }
    }
}