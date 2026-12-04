using PortalAluno.model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace PortalAluno.dados
{
    // Consultas específicas do portal: matrícula, calendário, atividades e entregas.
    public class PortalRepository : IPortalRepository
    {
        public void Matricular(int alunoId, int turmaId)
        {
            using (SqlConnection db = Database.AbrirConexao())
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO Matriculas(AlunoId,TurmaId) VALUES(@AlunoId,@TurmaId)", db))
            {
                cmd.Parameters.AddWithValue("@AlunoId", alunoId);
                cmd.Parameters.AddWithValue("@TurmaId", turmaId);
                cmd.ExecuteNonQuery();
            }
        }

        public void AdicionarAula(Aula a)
        {
            using (SqlConnection db = Database.AbrirConexao())
            using (SqlCommand cmd = new SqlCommand(@"INSERT INTO Aulas(TurmaId,Materia,Professor,Inicio,Fim,Sala)
VALUES(@TurmaId,@Materia,@Professor,@Inicio,@Fim,@Sala)", db))
            {
                cmd.Parameters.AddWithValue("@TurmaId", a.TurmaId);
                cmd.Parameters.AddWithValue("@Materia", a.Materia);
                cmd.Parameters.AddWithValue("@Professor", a.Professor);
                cmd.Parameters.AddWithValue("@Inicio", a.Inicio);
                cmd.Parameters.AddWithValue("@Fim", a.Fim);
                cmd.Parameters.AddWithValue("@Sala", (object)a.Sala ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void AdicionarAtividade(Atividade a)
        {
            using (SqlConnection db = Database.AbrirConexao())
            using (SqlCommand cmd = new SqlCommand(@"INSERT INTO Atividades(TurmaId,Titulo,Descricao,Prazo)
VALUES(@TurmaId,@Titulo,@Descricao,@Prazo)", db))
            {
                cmd.Parameters.AddWithValue("@TurmaId", a.TurmaId);
                cmd.Parameters.AddWithValue("@Titulo", a.Titulo);
                cmd.Parameters.AddWithValue("@Descricao", (object)a.Descricao ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Prazo", a.Prazo);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Aula> ListarAulasDoAluno(int alunoId)
        {
            var lista = new List<Aula>();
            using (SqlConnection db = Database.AbrirConexao())
            using (SqlCommand cmd = new SqlCommand(@"
SELECT a.Id,a.TurmaId,a.Materia,a.Professor,a.Inicio,a.Fim,a.Sala
FROM Aulas a INNER JOIN Matriculas m ON m.TurmaId=a.TurmaId
WHERE m.AlunoId=@AlunoId AND a.Inicio >= DATEADD(day,-1,GETDATE())
ORDER BY a.Inicio", db))
            {
                cmd.Parameters.AddWithValue("@AlunoId", alunoId);
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read())
                        lista.Add(new Aula {
                            Id=Convert.ToInt32(r["Id"]), TurmaId=Convert.ToInt32(r["TurmaId"]),
                            Materia=Convert.ToString(r["Materia"]), Professor=Convert.ToString(r["Professor"]),
                            Inicio=Convert.ToDateTime(r["Inicio"]), Fim=Convert.ToDateTime(r["Fim"]),
                            Sala=r["Sala"] == DBNull.Value ? "" : Convert.ToString(r["Sala"])
                        });
            }
            return lista;
        }

        public List<AtividadePendente> ListarAtividadesPendentes(int alunoId)
        {
            var lista = new List<AtividadePendente>();
            using (SqlConnection db = Database.AbrirConexao())
            using (SqlCommand cmd = new SqlCommand(@"
SELECT at.Id,t.Nome AS Turma,at.Titulo,at.Descricao,at.Prazo
FROM Atividades at
INNER JOIN Matriculas m ON m.TurmaId=at.TurmaId
INNER JOIN Turmas t ON t.Id=at.TurmaId
LEFT JOIN Entregas e ON e.AtividadeId=at.Id AND e.AlunoId=m.AlunoId
WHERE m.AlunoId=@AlunoId AND e.Id IS NULL
ORDER BY at.Prazo", db))
            {
                cmd.Parameters.AddWithValue("@AlunoId", alunoId);
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read())
                        lista.Add(new AtividadePendente {
                            Id=Convert.ToInt32(r["Id"]), Turma=Convert.ToString(r["Turma"]),
                            Titulo=Convert.ToString(r["Titulo"]),
                            Descricao=r["Descricao"] == DBNull.Value ? "" : Convert.ToString(r["Descricao"]),
                            Prazo=Convert.ToDateTime(r["Prazo"])
                        });
            }
            return lista;
        }

        public void RegistrarEntrega(int alunoId, int atividadeId)
        {
            using (SqlConnection db = Database.AbrirConexao())
            using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO Entregas(AlunoId,AtividadeId)
SELECT @AlunoId,@AtividadeId
WHERE EXISTS (
    SELECT 1 FROM Atividades a
    INNER JOIN Matriculas m ON m.TurmaId=a.TurmaId
    WHERE a.Id=@AtividadeId AND m.AlunoId=@AlunoId
)", db))
            {
                cmd.Parameters.AddWithValue("@AlunoId", alunoId);
                cmd.Parameters.AddWithValue("@AtividadeId", atividadeId);
                if (cmd.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("Atividade não encontrada ou aluno não matriculado na turma.");
            }
        }

        public bool AlunoMatriculado(int alunoId, int turmaId)
        {
            using (SqlConnection db = Database.AbrirConexao())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Matriculas WHERE AlunoId=@A AND TurmaId=@T", db))
            {
                cmd.Parameters.AddWithValue("@A", alunoId);
                cmd.Parameters.AddWithValue("@T", turmaId);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
    }
}
