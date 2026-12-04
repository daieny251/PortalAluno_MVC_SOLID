using PortalAluno.dados;
using PortalAluno.model;
using System;
using System.Collections.Generic;

namespace PortalAluno.controller
{
    public class PortalController
    {
        private readonly IPortalRepository repositorio;
        private readonly AlunoController alunos;
        private readonly TurmaController turmas;

        public PortalController(IPortalRepository repositorio, AlunoController alunos, TurmaController turmas)
        {
            this.repositorio = repositorio;
            this.alunos = alunos;
            this.turmas = turmas;
        }

        public void Matricular(int alunoId, int turmaId)
        {
            if (alunos.Buscar(alunoId) == null) throw new ArgumentException("Aluno não encontrado.");
            if (turmas.Buscar(turmaId) == null) throw new ArgumentException("Turma não encontrada.");
            repositorio.Matricular(alunoId, turmaId);
        }

        public void CadastrarAula(Aula aula)
        {
            if (turmas.Buscar(aula.TurmaId) == null) throw new ArgumentException("Turma não encontrada.");
            if (aula.Fim <= aula.Inicio) throw new ArgumentException("O horário final deve ser posterior ao inicial.");
            repositorio.AdicionarAula(aula);
        }

        public void CadastrarAtividade(Atividade atividade)
        {
            if (turmas.Buscar(atividade.TurmaId) == null) throw new ArgumentException("Turma não encontrada.");
            if (string.IsNullOrWhiteSpace(atividade.Titulo)) throw new ArgumentException("O título é obrigatório.");
            repositorio.AdicionarAtividade(atividade);
        }

        public Aluno BuscarAluno(int id) { return alunos.Buscar(id); }
        public List<Aula> AulasDoAluno(int id) { return repositorio.ListarAulasDoAluno(id); }
        public List<AtividadePendente> PendenciasDoAluno(int id) { return repositorio.ListarAtividadesPendentes(id); }
        public void EntregarAtividade(int alunoId, int atividadeId) { repositorio.RegistrarEntrega(alunoId, atividadeId); }
    }
}
