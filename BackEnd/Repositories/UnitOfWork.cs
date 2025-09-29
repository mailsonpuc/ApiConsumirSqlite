using ApiDbSqlite.Context;
using ApiDbSqlite.Repositories.Interfaces;

namespace ApiDbSqlite.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IPessoaRepository _pessoaRepository;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IPessoaRepository PessoaRepository
        {
            get
            {
                if (_pessoaRepository == null)
                {
                    _pessoaRepository = new PessoaRepository(_context);
                }
                return _pessoaRepository;
            }
        }

        public void Commit()
        {
            _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
