using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiDiariaEventos.DTOs;
using WebApiDiariaEventos.Interfaces.Lookups;

namespace WebApiDiariaEventos.Controllers.Lookups
{
    [ApiController]
    [Route("DiariasEventos")]
    public class LookupsController : ControllerBase
    {
        private readonly LookupsInterface _Lookups;
        public LookupsController(LookupsInterface Lookups)
        {
            _Lookups = Lookups;
        }

        [HttpGet]
        [Route("GetPermissoesTelas")]
        [Authorize]
        public ActionResult GetPermissoesTelas(string codperfil, string tela, string tipoacesso)
        {
            if (codperfil == null || tela == null || tipoacesso == null )
            {
                return BadRequest(new { message = "Não foi possivel Permissões de Telas. Erro post codperfil = null" });
            }

            var _permissoes = _Lookups.GetPermissoesTelas(codperfil,tela,tipoacesso);

            return Ok(new { permissao = _permissoes.IsOk });

        }

        [HttpGet]
        [Route("getCcustoFillObject")]
        [Authorize]
        public ActionResult GetCcustoFillObject(string CodColigada)
        {
            if (CodColigada == null) 
            {
                return BadRequest(new { message = "Não foi possivel carregar os centros de custo. Erro post codcoligada = null" });
            }

            var _ccusto = _Lookups.GetAllCCusto(CodColigada);

            if (_ccusto.IsOk)
            {
                var cntro = new List<string>();
                foreach (var ccusto in _ccusto.Data)
                {
                    cntro.Add($"{ccusto.CodcCusto}, {ccusto.Nome}");
                }

                var retorno = new ResponseDtoWithData<string>
                {
                    IsOk = true,
                    Error = "",
                    Data = cntro
                };

                return Ok(new { ccusto = retorno });
            }
            else 
            {
                return BadRequest(new { message = _ccusto.Error });
            }
        }

        [HttpGet]
        [Route("getallccusto")]
        [Authorize]
        public ActionResult GetAllCCusto(string CodColigada)
        {
            if (CodColigada == null)
            {
                return BadRequest(new { message = "Não foi possivel carregar os centros de custo. Erro post codcoligada = null" });
            }

            var _ccusto = _Lookups.GetAllCCusto(CodColigada);

            if (_ccusto.IsOk)
            {
                return Ok(new { ccusto = _ccusto.Data });
            }
            else
            {
                return BadRequest(new { message = _ccusto.Error });
            }
        }

        [HttpGet]
        [Route("verificarToken")]
        [Authorize]
        public ActionResult verificarToken()
        {
            return Ok();
        }
    }
}
