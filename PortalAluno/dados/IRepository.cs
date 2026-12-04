using System.Collections.Generic;

namespace PortalAluno.dados
{
    public interface IRepository<T>
    {
        void Adicionar(T entidade);
        List<T> ListarTodos();
        T BuscarPorId(int id);
    }
}
