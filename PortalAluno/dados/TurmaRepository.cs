using PortalAluno.model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace PortalAluno.dados
{
    public class TurmaRepository : IRepository<Turma>
    {
        public void Adicionar(Turma t)
        {
            t.Validar();
            using (SqlConnection db = Database.AbrirConexao())
            using (SqlCommand cmd = new SqlCommand("INSERT INTO Turmas(Nome,Curso) VALUES(@Nome,@Curso)", db))
            {
                cmd.Parameters.AddWithValue("@Nome", t.Nome.Trim());
                cmd.Parameters.AddWithValue("@Curso", t.Curso.Trim());
                cmd.ExecuteNonQuery();
            }
        }

        public List<Turma> ListarTodos()
        {
            var lista = new List<Turma>();
            using (SqlConnection db = Database.AbrirConexao())
            using (SqlCommand cmd = new SqlCommand("SELECT Id,Nome,Curso FROM Turmas ORDER BY Nome", db))
            using (SqlDataReader r = cmd.ExecuteReader())
                while (r.Read()) lista.Add(Mapear(r));
            return lista;
        }

        public Turma BuscarPorId(int id)
        {
            using (SqlConnection db = Database.AbrirConexao())
            using (SqlCommand cmd = new SqlCommand("SELECT Id,Nome,Curso FROM Turmas WHERE Id=@Id", db))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (SqlDataReader r = cmd.ExecuteReader())
                    return r.Read() ? Mapear(r) : null;
            }
        }

        private Turma Mapear(SqlDataReader r)
        {
            return new Turma(Convert.ToInt32(r["Id"]), Convert.ToString(r["Nome"]), Convert.ToString(r["Curso"]));
        }
    }
}
