using PortalAluno.model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace PortalAluno.dados
{
    public class AlunoRepository : IRepository<Aluno>
    {
        public void Adicionar(Aluno a)
        {
            a.Validar();
            using (SqlConnection db = Database.AbrirConexao())
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO Alunos(Nome,Email) VALUES(@Nome,@Email)", db))
            {
                cmd.Parameters.AddWithValue("@Nome", a.Nome.Trim());
                cmd.Parameters.AddWithValue("@Email", a.Email.Trim());
                cmd.ExecuteNonQuery();
            }
        }

        public List<Aluno> ListarTodos()
        {
            var lista = new List<Aluno>();
            using (SqlConnection db = Database.AbrirConexao())
            using (SqlCommand cmd = new SqlCommand("SELECT Id,Nome,Email FROM Alunos ORDER BY Nome", db))
            using (SqlDataReader r = cmd.ExecuteReader())
                while (r.Read()) lista.Add(Mapear(r));
            return lista;
        }

        public Aluno BuscarPorId(int id)
        {
            using (SqlConnection db = Database.AbrirConexao())
            using (SqlCommand cmd = new SqlCommand("SELECT Id,Nome,Email FROM Alunos WHERE Id=@Id", db))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (SqlDataReader r = cmd.ExecuteReader())
                    return r.Read() ? Mapear(r) : null;
            }
        }

        private Aluno Mapear(SqlDataReader r)
        {
            return new Aluno(Convert.ToInt32(r["Id"]), Convert.ToString(r["Nome"]), Convert.ToString(r["Email"]));
        }
    }
}
