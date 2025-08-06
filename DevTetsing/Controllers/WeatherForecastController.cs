using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace DevTetsing.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherForecastController : ControllerBase
    {
     
   

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(true);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int a, int b)
        {

            int hasil = a + b;

            return Ok(hasil);
        }


     
    }
}
