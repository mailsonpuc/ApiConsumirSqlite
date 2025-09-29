using System.Text.Json;
using ApiDbSqlite.Models;
using ApiDbSqlite.Pagination;
using ApiDbSqlite.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiDbSqlite.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PessoasController : ControllerBase
    {
        private readonly IUnitOfWork _uof;
        private readonly ILogger<PessoasController> _logger;

        public PessoasController(IUnitOfWork uof, ILogger<PessoasController> logger)
        {
            _uof = uof;
            _logger = logger;
        }

        /// <summary>
        /// Retorna todas as pessoas com paginação.
        /// </summary>
        /// <param name="parameters">Parâmetros de paginação (número da página e tamanho da página).</param>
        /// <returns>Lista paginada de pessoas.</returns>
        /// <response code="200">Retorna a lista paginada de pessoas.</response>
        [HttpGet("pagination")]
        public async Task<ActionResult<IEnumerable<Pessoa>>> GetPessoas([FromQuery] QueryStringParameters parameters)
        {
            var pessoas = await _uof.PessoaRepository.GetPessoasAsync(parameters);

            var metadata = new
            {
                pessoas.TotalCount,
                pessoas.PageSize,
                pessoas.CurrentPage,
                pessoas.TotalPages,
                pessoas.HasNext,
                pessoas.HasPrevious
            };

            Response.Headers.Append("X-Pagination-Info", JsonSerializer.Serialize(metadata));
            return Ok(pessoas);
        }

        /// <summary>
        /// Retorna as pessoas filtrando pelo nome, com suporte a paginação.
        /// </summary>
        /// <param name="pessoaFiltroNome">Objeto que contém o nome a ser filtrado e parâmetros de paginação.</param>
        /// <returns>Lista de pessoas que contêm o nome informado, paginada.</returns>
        /// <response code="200">Retorna a lista de pessoas filtradas.</response>
        [HttpGet("filter/nome/pagination")]
        public async Task<ActionResult<IEnumerable<Pessoa>>> GetPessoaFiltroNome([FromQuery] PessoaFiltroNome pessoaFiltroNome)
        {
            var nomeFiltrado = await _uof.PessoaRepository.GetPessoaFiltroNomeAsync(pessoaFiltroNome);

            var metadata = new
            {
                nomeFiltrado.TotalCount,
                nomeFiltrado.PageSize,
                nomeFiltrado.CurrentPage,
                nomeFiltrado.TotalPages,
                nomeFiltrado.HasNext,
                nomeFiltrado.HasPrevious
            };

            Response.Headers.Append("X-Pagination-Info", JsonSerializer.Serialize(metadata));

            return Ok(nomeFiltrado);
        }

        /// <summary>
        /// Busca uma pessoa diretamente pelo CPF (sem paginação).
        /// </summary>
        /// <param name="cpf">CPF da pessoa a ser buscada.</param>
        /// <returns>Retorna a pessoa correspondente ao CPF informado.</returns>
        /// <response code="200">Retorna a pessoa encontrada.</response>
        /// <response code="404">Se não encontrar nenhuma pessoa com o CPF informado.</response>
        [HttpGet("{cpf}")]
        public ActionResult<Pessoa> GetPessoaByCpf(string cpf)
        {
            var pessoa = _uof.PessoaRepository
                             .GetAll()
                             .FirstOrDefault(p => p.Cpf == cpf);

            if (pessoa == null)
            {
                return NotFound(new { Message = $"Pessoa com CPF {cpf} não encontrada." });
            }

            return Ok(pessoa);
        }
    }
}
