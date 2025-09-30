using CadastroTarefas2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CadastroTarefas2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TarefasController : ControllerBase
    {
        //Classe global
        private readonly ApplicationDbContext _context;

        //Cie uma instância de ÎConfiguration para ler o arquivo de configuração appsettings.json
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();
        
        public TarefasController(ApplicationDbContext context)
        {
            _context = context;
        }
           
        


        [HttpPost("Salvar")]
        public IActionResult Salvar([FromBody] Tarefas cadastro)
        {
            try
            {
                _context.Tarefas.Add(cadastro);
                _context.SaveChanges();

            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
            return Ok(cadastro);


        }

       

        [HttpGet("Listar")]
        
        
        public IActionResult Listar()
            
        {
            

            try
            {
                var ListTarefas = _context.Tarefas.ToList();
                return Ok(ListTarefas);
                
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
            return Ok();

        }

        [HttpDelete("Excluir")]
        public IActionResult Excluir(int IdTarefa)
        {
            
            try
            {   
                var tarefa = _context.Tarefas.Find(IdTarefa);

                if (tarefa == null)
                {
                    return NotFound();
                }
                else
                {
                    _context.Tarefas.Remove(tarefa);
                    _context.SaveChanges();
                    return Ok();
                }

            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
            return StatusCode(500);
        }
    }
}
