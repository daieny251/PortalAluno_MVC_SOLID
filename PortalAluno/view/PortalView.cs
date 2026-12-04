using PortalAluno.model;
using System;
using System.Collections.Generic;

namespace PortalAluno.view
{
    public class PortalView
    {
        public void MostrarAluno(Aluno aluno)
        {
            Console.WriteLine("\n===== PORTAL DE " + aluno.Nome.ToUpper() + " =====");
            Console.WriteLine("E-mail: " + aluno.Email);
        }

        public void MostrarAulas(List<Aula> aulas)
        {
            Console.WriteLine("\n--- PRÓXIMAS AULAS ---");
            if (aulas.Count == 0) { Console.WriteLine("Nenhuma aula cadastrada para suas turmas."); return; }
            foreach (Aula a in aulas)
                Console.WriteLine("{0:dd/MM/yyyy HH:mm} às {1:HH:mm} | {2} | Professor: {3} | Sala: {4}",
                    a.Inicio, a.Fim, a.Materia, a.Professor, a.Sala);
        }

        public void MostrarPendencias(List<AtividadePendente> atividades)
        {
            Console.WriteLine("\n--- ATIVIDADES PENDENTES ---");
            if (atividades.Count == 0) { Console.WriteLine("Você não possui atividades pendentes."); return; }
            foreach (AtividadePendente a in atividades)
                Console.WriteLine("ID {0} | {1} | Turma: {2} | Prazo: {3:dd/MM/yyyy HH:mm}\n   {4}",
                    a.Id, a.Titulo, a.Turma, a.Prazo, a.Descricao);
        }

        public void Mensagem(string mensagem) { Console.WriteLine(mensagem); }
    }
}
