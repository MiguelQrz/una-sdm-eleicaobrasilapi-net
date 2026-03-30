using Microsoft.AspNetCore.Mvc;
using EleicaoBrasilApi.Data;
using EleicaoBrasilApi.Models;
namespace EleicaoBrasilApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CandidatosController : ControllerBase
{

    private readonly AppDbContext context;   
    public CandidatosController(AppDbContext ctx){
        context = ctx;
    }
    [HttpDelete("(id)")]
    public ActionResult Delete(int id){
        var candidato = context.Candidatos.Find(id);
        if (candidato == null){
            return NotFound();
        }
        context.Candidatos.Remove(candidato);
        context.SaveChanges();
        return NoContent();
    }
    [HttpGet]
    public ActionResult Get(){
        var candidatos = context.Candidatos.ToList();
        return Ok(candidatos);
    }
    [HttpPost]
    public ActionResult Post(Candidato candidato){
        context.Add(candidato);
        context.SaveChanges();
        return CreatedAtAction(nameof(Get), candidato);
    }
    [HttpPut("(id)")]
    public ActionResult Put(int id, Candidato candidato){
        if (id != candidato.id){
            return BadRequest();
        }
        context.Candidatos.Update(candidato);
        context.SaveChanges();
        return NoContent();
    }
}
