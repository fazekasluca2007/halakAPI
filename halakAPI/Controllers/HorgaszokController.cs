using halakAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace halakAPI.Controllers
{
    [Route("Horgaszok")]
    [ApiController]
    public class HorgaszokController : ControllerBase
    {
        Exception ex = new Exception();
        [HttpGet("All")]
        public ActionResult GetAll()
        {

            using (var context= new HalakContext()) 
                { 
                var horgaszok=context.Horgaszoks.ToList();
                if (horgaszok != null)
                {
                    return Ok(horgaszok);
                }
                return StatusCode(400, new {message=ex.InnerException});
            }
           
        }
        [HttpGet("ById")]
        public ActionResult GetById(int id)
        {

            using (var context = new HalakContext())
            {
                var horgasz = context.Horgaszoks.Find(id);
                if (horgasz != null)
                {
                    return Ok(horgasz);
                }
                return StatusCode(404, new { message = "Nincs ilyen azonosítójú horgász!" });
            }

        }




    }
}
