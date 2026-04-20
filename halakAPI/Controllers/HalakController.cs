using halakAPI.DTOs;
using halakAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace halakAPI.Controllers
{

    [Route("Halak")]
    [ApiController]
    public class HalakController : ControllerBase
    {
        [HttpGet("FajMeretTo")]
        public ActionResult FajMeretTo()
    {
        try
        {
            List<HalakDto> lista = new List<HalakDto>();
            using (var context = new HalakContext())
            {
                var tavak = context.Tavaks.Include(h => h.Halaks).ToList();
                foreach (var to in tavak)
                {
                    foreach (var hal in to.Halaks)
                    {
                        var result = new HalakDto()
                        {
                            Faj = hal.Faj,
                            MeretCm = hal.MeretCm,
                            Nev = to.Nev
                        };
                        lista.Add(result);
                    }
                }

                return StatusCode(200, lista);
            }
        }
        catch (Exception ex)
        {
            return StatusCode(400, new { message = ex.Message });
        }
    }
        [HttpPost]
        public ActionResult AddNewFish(Halak halak)
        {
            try
            {
                using (var context = new HalakContext())
                {
                    var hal = new Halak
                    {
                        Nev = halak.Nev,
                        Faj = halak.Faj,
                        MeretCm = halak.MeretCm,
                        ToId = halak.ToId,
                        Kep = halak.Kep

                    };
                    if (hal != null)
                    {
                        context.Halaks.Add(hal);
                        context.SaveChanges();
                        return StatusCode(200, new { message = "Sikeres rögzítés" });
                    }
                    return StatusCode(400, new { message = "Üres objektum nem rögzíthető!" });
                }
            }
            catch (Exception ex)
            {

               return StatusCode(400, new {message=ex.Message});
            }
        }
        [HttpPut]
        public async Task<ActionResult> UpdateFish(int id,Halak halak)
        {
            try
            {
                using (var context = new HalakContext())
                {
                    var hal = await context.Halaks.FindAsync(id);
                   
                    if (hal != null)
                    {
                        hal.Nev = halak.Nev;
                        hal.Faj = halak.Faj;
                        hal.MeretCm = halak.MeretCm;
                        hal.ToId = halak.ToId;
                        hal.Kep = halak.Kep;

                        context.Halaks.Update(hal);
                     await  context.SaveChangesAsync();
                        return StatusCode(200, new { message = "Sikeres módosítás" });
                    }
                    return StatusCode(404, new { message = "Nincs ilyen azonosítójú hal!" });
                }
            }
            catch (Exception ex)
            {

                return StatusCode(400, new { message = ex.Message });
            }
        }
        [HttpDelete]
        public async Task<ActionResult> DeleteFish(int id)
        {
            try
            {
                using (var context=new HalakContext())
                {
                    var hal=await context.Halaks.FirstOrDefaultAsync(x=>x.Id==id);
                    if (hal != null)
                    {

                        context.Halaks.Remove(hal);
                        await context.SaveChangesAsync();
                        return StatusCode(200, new { message = "Sikeres törlés" });
                    }
                    return StatusCode(404, new { message = "Nincs ilyen azonosítójú hal!" });
                }
            }

            catch (Exception)
            {

                throw;
            }
        }
}
}

