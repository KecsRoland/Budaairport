using Budaairport.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Budaairport.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TarsasagController : ControllerBase
    {
        [HttpGet("GetAll")]
        public IActionResult GetAllTarsassag()
        {
            using(var cx = new BudaairportContext())
            {
                try
                {
                    var osszes = cx.Tarsasags.ToList();
                    return Ok(osszes);
                }
                catch (Exception ex)
                {
                    return StatusCode(400, "Hiba a művelet végrehatjása közben!");
                }
            }
        }
    }
}
