using ApiDbSqlite.Context;
using ApiDbSqlite.Models;
using ApiDbSqlite.Pagination;
using ApiDbSqlite.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiDbSqlite.Repositories
{
    public class PessoaRepository : Repository<Pessoa>, IPessoaRepository
    {
        public PessoaRepository(AppDbContext context) : base(context) { }

        // Paginação simples
        public async Task<PagedList<Pessoa>> GetPessoasAsync(QueryStringParameters parameters)
        {
            var pessoas = _context.Pessoas.AsNoTracking();
            return await PagedList<Pessoa>.ToPagedListAsync(
                pessoas, parameters.PageNumber, parameters.PageSize);
        }

        // Filtro por CPF + paginação
        public async Task<PagedList<Pessoa>> GetPessoaFiltroCpfAsync(PessoaFiltroCpf pessoaFiltroCpf)
        {
            var pessoas = _context.Pessoas.AsNoTracking();

            if (!string.IsNullOrEmpty(pessoaFiltroCpf.Cpf))
            {
                pessoas = pessoas.Where(c => c.Cpf.Contains(pessoaFiltroCpf.Cpf));
            }

            return await PagedList<Pessoa>.ToPagedListAsync(
                pessoas, pessoaFiltroCpf.PageNumber, pessoaFiltroCpf.PageSize);
        }

        // Filtro por Nome + paginação
        public async Task<PagedList<Pessoa>> GetPessoaFiltroNomeAsync(PessoaFiltroNome pessoaFiltroNome)
        {
            var pessoas = _context.Pessoas.AsNoTracking();

            if (!string.IsNullOrEmpty(pessoaFiltroNome.Nome))
            {
                pessoas = pessoas.Where(c => c.Nome.Contains(pessoaFiltroNome.Nome));
            }

            return await PagedList<Pessoa>.ToPagedListAsync(
                pessoas, pessoaFiltroNome.PageNumber, pessoaFiltroNome.PageSize);
        }
    }
}
