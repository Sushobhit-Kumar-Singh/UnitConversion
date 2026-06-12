using UnitConversion.Models;

namespace UnitConversion.Services
{
    public interface IUnitConversionService
    {
        ConversionResponse Convert(ConversionRequest request);
    }
}
