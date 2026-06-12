using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.Models;
using UnitConversion.Services;

namespace UnitConversion.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConversionsController : ControllerBase
    {
        private readonly IUnitConversionService _conversionService;

        public ConversionsController(IUnitConversionService conversionService)
        {
            _conversionService = conversionService;
        }

        [HttpPost]
        public IActionResult Convert([FromBody] ConversionRequest request)
        {
            try
            {
                var response = _conversionService.Convert(request);
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
