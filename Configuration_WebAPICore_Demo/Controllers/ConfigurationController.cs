using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Configuration_WebAPICore_Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigurationController : ControllerBase
    {
        private readonly AppSettings _appSettings;
        public ConfigurationController(IOptions<AppSettings>options)
        {
            _appSettings = options.Value;
        }
        [HttpGet("settings")]
        public IActionResult GetSettings()
        {
            return Ok(_appSettings);
        }
    }
}
