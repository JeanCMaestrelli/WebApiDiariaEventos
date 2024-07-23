using WebApiDiariaEventos.DTOs;

namespace WebApiDiariaEventos.Interfaces.Lookups
{
    public interface LookupsInterface
    {
        public ResponseDtoWithData<CCustoDto> GetAllCCusto(string codColigada);
        public ResponseDto GetPermissoesTelas(string codperfil, string tela, string tipoacesso);
    }
}
