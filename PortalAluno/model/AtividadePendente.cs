using System;

namespace PortalAluno.model
{
    public class AtividadePendente
    {
        public int Id { get; set; }
        public string Turma { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public DateTime Prazo { get; set; }
    }
}
