using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using WebApiDiariaEventos.DTOs;
using WebApiDiariaEventos.Service;
using WebApiDiariaEventos.Interfaces;
using static System.Net.Mime.MediaTypeNames;
using WebApiDiariaEventos.Interfaces.Login;
using Microsoft.Extensions.Logging;
using WebApiDiariaEventos.Interfaces.Cadastros;

namespace WebApiDiariaEventos.Controllers
{
    [ApiController]
    [Route("DiariasEventos")]
    public class MOD_Controller : ControllerBase
    {
        private readonly TokenService _tokenService;
        private readonly IConfiguration _config;
        private readonly EventosInterface _CadEventos;
        public MOD_Controller(TokenService tokenService,IConfiguration config, EventosInterface CadEventosInterface)
        {
            _tokenService = tokenService;
            _config = config;
            _CadEventos = CadEventosInterface;
        }

        //[HttpPost]
        //[Route("cadeventos")]
        //public async Task<ActionResult<UsuarioDTO>> CadastrarEventosAsync([FromBody] EventosDTO Eventos)
        //{
        //}

        //[HttpPost]
        //[Route("updatecadeventos")]
        //public async Task<ActionResult<UsuarioDTO>> UpdateEventosAsync([FromBody] EventosDTO Eventos)
        //{
        //}

        //[HttpGet]
        //[Route("alleventos")]
        //public async Task<ActionResult<List<EventosDTO>> GetAllEventosAsync([FromBody] EventosDTO Eventos)
        //{
        //}

        //[HttpGet]
        //[Route("evento")]
        //public async Task<ActionResult<UsuarioDTO>> GetEventosAsync([FromBody] EventosDTO Eventos)
        //{
        //}

        //[HttpDelete]
        //[Route("deleteeventos")]
        //public async Task<ActionResult<UsuarioDTO>> DeletarEventosAsync([FromBody] EventosDTO Eventos)
        //{
        //}
    }
}
