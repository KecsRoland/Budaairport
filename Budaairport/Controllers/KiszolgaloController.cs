using Budaairport.Models;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Budaairport.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KiszolgaloController : ControllerBase
    {
        [HttpPost("Ujkiszolgalo")]
        public async Task<IActionResult> Ujkiszolgalo(Kiszolgalo kiszolgalo)
        {
            using(var cx = new BudaairportContext())
            {
                try
                {
                    await cx.Kiszolgalos.AddAsync(kiszolgalo);
                    await cx.SaveChangesAsync();
                    return Ok("Sikeres adatfelvétel");
                }
                catch (Exception ex)
                {
                    return StatusCode(400, "Hiba rögzítés közben");
                }
            }
        }
        [HttpDelete("KiszolgaloTorles/{Id}")]
        public IActionResult Kiszolgalotorles(int Id)
        {
            using(var cx = new BudaairportContext())
            {
                try
                {
                    var torlendo = cx.Kiszolgalos.Where(k => k.Kod ==  Id).FirstOrDefault();
                    if (torlendo == null)
                    {
                        return StatusCode(404, $"Nem található ilyen azonosítójú kiszolgáló:{Id}");
                    }
                    else
                    {
                        cx.Kiszolgalos.Remove(torlendo);
                        cx.SaveChanges();
                        return Ok("sikeres törlés");
                    }
                }
                catch (Exception ex)
                {
                    return StatusCode(400, "Hiba törlés közben");
                }
            }
        }
    }
}
