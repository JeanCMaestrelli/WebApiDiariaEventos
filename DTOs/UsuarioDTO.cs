namespace WebApiDiariaEventos.DTOs
{
    public class UsuarioDTO
    {
        public string? CODUSUARIOS { get; set; }
        public string? CODPERFIL { get; set; }
        public string? NOME { get; set; }
        public string? WHATS { get; set; }
        public string? EMAIL { get; set; }
        public string? LOGIN { get; set; }
        public string? SENHA { get; set; }
        public string? APROVADOR { get; set; }
        public PerfilAcessoDTO? PERFILACESSO { get; set; }
    }
}
