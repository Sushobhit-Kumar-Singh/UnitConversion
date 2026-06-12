using UnitConversion.Api.Models;

namespace UnitConversion.Api.Services
{
    public interface IUnitConversionService
    {
        ConversionResponse Convert(ConversionRequest request);
    }
}