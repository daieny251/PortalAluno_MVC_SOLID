using System;

namespace PortalAluno.model
{
    public class Atividade
    {
        public int Id { get; set; }
        public int TurmaId { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public DateTime Prazo { get; set; }
    }
}
