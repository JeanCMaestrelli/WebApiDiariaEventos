using Dapper;
using Oracle.ManagedDataAccess.Client;
using WebApiDiariaEventos.Context;
using WebApiDiariaEventos.Interfaces.Lookups;
using WebApiDiariaEventos.DTOs;

namespace WebApiDiariaEventos.Repository.Lookups
{
    public class LookupsRepository : LookupsInterface
    {
        private readonly DapperContext _context;

        public LookupsRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<CCustoDto> GetAllCCusto(string codColigada)
        {
            var query = "SELECT codcoligada, codccusto, nome " +
                "FROM rm.GCCUSTO " +
                $"WHERE PERMITELANC = 'T' AND ATIVO = 'T' and codcoligada = '{codColigada}' order by codccusto";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<CCustoDto>(query);

                    connection.Close();

                    return new ResponseDtoWithData<CCustoDto>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<CCustoDto>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDto GetPermissoesTelas(string codperfil, string tela, string tipoacesso)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    bool permitido = false;
                    string query = $"select * from CPARAMTELAS where codperfil = '{codperfil}' and tela = '{tela.ToUpper()}'";
                    var result = connection.Query<TelasDTO>(query);

                    if (result.Count() == 0)
                    {
                        connection.Close();
                        connection.Dispose();
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = "Verifique suas permissões de acesso com o administrador do sistema.",
                        };
                    }

                    if(tipoacesso == "LER" && result.ToList()[0].LER == "1")
                    {
                        permitido = true;
                    }
                    else if (tipoacesso == "SALVAR" && result.ToList()[0].SALVAR == "1")
                    {
                        permitido = true;
                    }
                    else if (tipoacesso == "EDITAR" && result.ToList()[0].EDITAR == "1")
                    {
                        permitido = true;
                    }
                    else if (tipoacesso == "EXCLUIR" && result.ToList()[0].EXCLUIR == "1")
                    {
                        permitido = true;
                    }

                    return new ResponseDto
                    {
                        IsOk = permitido,
                        Error = "",
                    };
                }
                catch (OracleException e)
                {
                    connection.Close();
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                    };
                }
            }
        }
    }
}
