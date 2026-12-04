namespace PortalAluno.model
{
    public class Aluno
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }

        public Aluno() { }

        public Aluno(int id, string nome, string email)
        {
            Id = id;
            Nome = nome;
            Email = email;
        }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Nome))
                throw new System.ArgumentException("O nome do aluno é obrigatório.");
            if (string.IsNullOrWhiteSpace(Email))
                throw new System.ArgumentException("O e-mail do aluno é obrigatório.");
        }
    }
}
