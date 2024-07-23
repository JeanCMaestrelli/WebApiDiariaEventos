using Oracle.ManagedDataAccess.Client;
using System.Data;
using WebApiDiariaEventos.DTOs;
using WebApiDiariaEventos.Interfaces.Login;
using WebApiDiariaEventos.Context;
using Dapper;
using System.Collections.Generic;
using WebApiDiariaEventos.Interfaces.Cadastros;


namespace WebApiDiariaEventos.Repository.Login
{
    public class EventosRepository : EventosInterface
    {
        private readonly DapperContext _context;
        public EventosRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AtualizarEventos(EventosDTO eventos)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update CEVENTOS set " +
                        "EVENTO = :EVENTO, " +
                        "DESCRICAO = :DESCRICAO, " +
                        "DTEVENTO = :DTEVENTO, " +
                        "CODCCUSTO = :CODCCUSTO, " +
                        "ATIVO = :ATIVO, " +
                        "CODUSUARIOALT = :CODUSUARIOALT, " +
                        "DTALTERACAO = :DTALTERACAO " +
                        "where CODEVENTO = :CODEVENTO";

                    var eve = new
                    {
                        EVENTO = eventos.EVENTO,
                        DESCRICAO = eventos.DESCRICAO,
                        DTEVENTO = eventos.DTEVENTO,
                        CODCCUSTO = eventos.CODCCUSTO,
                        ATIVO = eventos.ATIVO,
                        CODUSUARIOALT = eventos.CODUSUARIOALT,
                        DTALTERACAO = eventos.DTALTERACAO,
                        CODEVENTO = eventos.CODEVENTO
                    };

                    var result = connection.Execute(query, eve);

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDto
                    {
                        IsOk = true,
                        Error = ""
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

        public ResponseDto CadastrarEventos(EventosDTO eventos)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into CEVENTOS " +
                        "(EVENTO,DESCRICAO,DTEVENTO,CODCCUSTO,ATIVO,CODUSUARIOCAD,CODUSUARIOALT,DTCRIACAO,DTALTERACAO) " +
                        "values " +
                        "(:EVENTO,:DESCRICAO,:DTEVENTO,:CODCCUSTO,:ATIVO,:CODUSUARIOCAD,:CODUSUARIOALT,:DTCRIACAO,:DTALTERACAO)";

                    var eve = new
                    {
                        EVENTO = eventos.EVENTO,
                        DESCRICAO = eventos.DESCRICAO,
                        DTEVENTO = eventos.DTEVENTO,
                        CODCCUSTO = eventos.CODCCUSTO,
                        ATIVO = eventos.ATIVO,
                        CODUSUARIOCAD = eventos.CODUSUARIOCAD,
                        CODUSUARIOALT = eventos.CODUSUARIOALT,
                        DTCRIACAO = eventos.DTCRIACAO,
                        DTALTERACAO = eventos.DTALTERACAO
                    };

                    var result = connection.Execute(query, eve);

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDto
                    {
                        IsOk = true,
                        Error = ""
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

        public ResponseDto DeletarEventos(string codevento)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete CEVENTOS where CODEVENTO = {codevento}";

                    var result = connection.Execute(query);

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDto
                    {
                        IsOk = true,
                        Error = ""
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

        public ResponseDtoWithData<EventosDTO> GetAllEventos()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = "select CODEVENTO,EVENTO,DESCRICAO,TO_CHAR(DTEVENTO, 'dd/mm/yyyy') as DTEVENTO,CODCCUSTO,ATIVO,CODUSUARIOCAD,CODUSUARIOALT,DTCRIACAO,DTALTERACAO from CEVENTOS where rownum < 500 order by codevento";
                    var result = connection.Query<EventosDTO>(query);
                    connection.Close();
                    connection.Dispose();

                    if (result.Count() == 0)
                    {
                        return new ResponseDtoWithData<EventosDTO>
                        {
                            IsOk = false,
                            Error = "",
                            Data = new List<EventosDTO>()
                        };
                    }

                    return new ResponseDtoWithData<EventosDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (OracleException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<EventosDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }

            }
        }
    }
}
