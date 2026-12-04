namespace PortalAluno.model
{
    public class Turma
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Curso { get; set; }

        public Turma() { }

        public Turma(int id, string nome, string curso)
        {
            Id = id;
            Nome = nome;
            Curso = curso;
        }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Nome))
                throw new System.ArgumentException("O nome da turma é obrigatório.");
            if (string.IsNullOrWhiteSpace(Curso))
                throw new System.ArgumentException("O curso é obrigatório.");
        }
    }
}
