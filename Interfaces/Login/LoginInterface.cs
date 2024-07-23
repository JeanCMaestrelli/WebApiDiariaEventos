using WebApiDiariaEventos.DTOs;

namespace WebApiDiariaEventos.Interfaces.Login
{
    public interface LoginInterface
    {
        public ResponseDtoWithData<UsuarioDTO> Logar(string USUARIO, string SENHA);
    }
}
