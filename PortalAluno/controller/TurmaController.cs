using PortalAluno.dados;
using PortalAluno.model;
using System.Collections.Generic;

namespace PortalAluno.controller
{
    public class TurmaController
    {
        private readonly IRepository<Turma> repositorio;
        public TurmaController(IRepository<Turma> repositorio) { this.repositorio = repositorio; }
        public void Cadastrar(Turma turma) { turma.Validar(); repositorio.Adicionar(turma); }
        public Turma Buscar(int id) { return repositorio.BuscarPorId(id); }
        public List<Turma> Listar() { return repositorio.ListarTodos(); }
    }
}
