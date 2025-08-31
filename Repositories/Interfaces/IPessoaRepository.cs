using ApiDbSqlite.Models;
using ApiDbSqlite.Pagination;

namespace ApiDbSqlite.Repositories.Interfaces
{
    public interface IPessoaRepository : IRepository<Pessoa>
    {
        // paginação simples (sem filtro)
        Task<PagedList<Pessoa>> GetPessoasAsync(QueryStringParameters parameters);

        // filtro por CPF apenas
        Task<PagedList<Pessoa>> GetPessoaFiltroCpfAsync(PessoaFiltroCpf pessoaFiltroCpf);

        // filtro por Nome + paginação
        Task<PagedList<Pessoa>> GetPessoaFiltroNomeAsync(PessoaFiltroNome pessoaFiltroNome);
    }
}
