

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiDiariaEventos.DTOs;
using WebApiDiariaEventos.Interfaces;
using WebApiDiariaEventos.Interfaces.Cadastros;
using WebApiDiariaEventos.Service;

namespace WebApiDiariaEventos.Controllers
{
    [ApiController]
    [Route("DiariasEventos")]
    public class EventosController : ControllerBase
    {
        private readonly EventosInterface _CadEventos;
        public EventosController(EventosInterface CadEventosInterface)
        {
            _CadEventos = CadEventosInterface;
        }

        [HttpGet]
        [Route("getalleventos")]
        [Authorize]
        public ActionResult<EventosDTO> GetAllEventosAsync()
        {

            var eventos = _CadEventos.GetAllEventos();

            if (eventos.IsOk)
            {
                return Ok(new { eventos = eventos.Data });
            }
            else
            {
                return BadRequest(new { message = eventos.Error });
            }
        }

        [HttpPost]
        [Route("cadeventos")]
        [Authorize]
        public ActionResult<EventosDTO> CadastrarEventosAsync([FromBody] EventosDTO Eventos)
        {
            if (Eventos == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadEventos.CadastrarEventos(Eventos);

            if (retorno.IsOk)
            {
                return Ok(retorno);
            }
            else 
            {
                return BadRequest(new { message = retorno.Error });
            }
        }

        [HttpPost]
        [Route("updateeventos")]
        [Authorize]
        public ActionResult<EventosDTO> UpdateEventosAsync([FromBody] EventosDTO Eventos)
        {
            if (Eventos == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadEventos.AtualizarEventos(Eventos);

            if (retorno.IsOk)
            {
                return Ok(retorno);
            }
            else
            {
                return BadRequest(new { message = retorno.Error });
            }
        }

        [HttpDelete]
        [Route("deleteeventos")]
        [Authorize]
        public ActionResult DeleteEventosAsync(string codevento)
        {
            if (codevento == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadEventos.DeletarEventos(codevento);

            if (retorno.IsOk)
            {
                return Ok(retorno);
            }
            else
            {
                return BadRequest(new { message = retorno.Error });
            }
        }
    }
}
