using PortalAluno.model;
using System.Collections.Generic;

namespace PortalAluno.dados
{
    public interface IPortalRepository
    {
        void Matricular(int alunoId, int turmaId);
        void AdicionarAula(Aula aula);
        void AdicionarAtividade(Atividade atividade);
        List<Aula> ListarAulasDoAluno(int alunoId);
        List<AtividadePendente> ListarAtividadesPendentes(int alunoId);
        void RegistrarEntrega(int alunoId, int atividadeId);
    }
}
