using Budaairport.Models;
using Microsoft.AspNetCore.DataProtection.XmlEncryption;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Budaairport.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JaratController : ControllerBase
    {
        [HttpGet("Jaratarsag/{jaratszam}")]
        public IActionResult GetJarat(string jaratszam)
        {
            using(var cx = new BudaairportContext())
            {
                try
                {   
                    var jarat = cx.Jarats
                        .Where(j => j.Jaratszam == jaratszam)
                        .Include(j => j.TarsasagNavigation)
                        .ThenInclude(t => t.KiszolgalokodNavigation)
                        .Select(j => new 
                        {
                            jaratszam = j.Jaratszam,
                            cel = j.Cel,
                            tarsasagNev = j.TarsasagNavigation.Nev,
                            orszag = j.TarsasagNavigation.Orszag,
                            kiszolgaloNev = j.TarsasagNavigation.KiszolgalokodNavigation.Nev
                        })
                        .ToList();

                    if (!jarat.Any())
                    {
                        return StatusCode(404, $"Nem létező járatszám:{jaratszam}");
                    }
                    else
                    { 
                        return Ok(jarat);
                    }
                }
                catch (Exception ex)
                {
                    return StatusCode(400, "Hiba a kérés teljestése közben");
                }
            }
        }
        [HttpGet("CelDarav/{celallomas}")]
        public IActionResult GetCelallomasSzam(string celallomas)
        {
            using(var cx = new BudaairportContext())
            {
                try
                {
                    int darab = cx.Jarats.Where(j => j.Cel.Contains(celallomas)).Count();
                    if (darab > 0)
                    {
                        return Ok($"{celallomas} állomásra induló járatok száma: {darab}");
                    }
                    else
                    {
                        return StatusCode(204);
                    }
                }
                catch (Exception ex)
                {
                    return StatusCode(400, "Hiba a kérés teljestése közben");
                }
            }
        }
    }
}
