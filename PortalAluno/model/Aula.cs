using System;

namespace PortalAluno.model
{
    public class Aula
    {
        public int Id { get; set; }
        public int TurmaId { get; set; }
        public string Materia { get; set; }
        public string Professor { get; set; }
        public DateTime Inicio { get; set; }
        public DateTime Fim { get; set; }
        public string Sala { get; set; }
    }
}
