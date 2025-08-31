
namespace ApiDbSqlite.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        IPessoaRepository PessoaRepository { get; }
        void Commit();
    }
}