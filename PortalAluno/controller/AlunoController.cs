using PortalAluno.dados;
using PortalAluno.model;
using System.Collections.Generic;

namespace PortalAluno.controller
{
    public class AlunoController
    {
        private readonly IRepository<Aluno> repositorio;
        public AlunoController(IRepository<Aluno> repositorio) { this.repositorio = repositorio; }
        public void Cadastrar(Aluno aluno) { aluno.Validar(); repositorio.Adicionar(aluno); }
        public Aluno Buscar(int id) { return repositorio.BuscarPorId(id); }
        public List<Aluno> Listar() { return repositorio.ListarTodos(); }
    }
}
