using System.Configuration;
using System.Data.SqlClient;

namespace PortalAluno.dados
{
    public static class Database
    {
        public static SqlConnection AbrirConexao()
        {
            string cs = ConfigurationManager.ConnectionStrings["PortalAluno"].ConnectionString;
            SqlConnection conexao = new SqlConnection(cs);
            conexao.Open();
            return conexao;
        }

        public static void Inicializar()
        {
            const string masterCs = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True";
            using (SqlConnection master = new SqlConnection(masterCs))
            {
                master.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "IF DB_ID('PortalAluno') IS NULL CREATE DATABASE PortalAluno;", master))
                    cmd.ExecuteNonQuery();
            }

            using (SqlConnection db = AbrirConexao())
            using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID('dbo.Alunos','U') IS NULL
CREATE TABLE Alunos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(120) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE
);

IF OBJECT_ID('dbo.Turmas','U') IS NULL
CREATE TABLE Turmas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(80) NOT NULL,
    Curso NVARCHAR(100) NOT NULL
);

IF OBJECT_ID('dbo.Matriculas','U') IS NULL
CREATE TABLE Matriculas (
    AlunoId INT NOT NULL,
    TurmaId INT NOT NULL,
    DataMatricula DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_Matriculas PRIMARY KEY (AlunoId, TurmaId),
    CONSTRAINT FK_Matriculas_Alunos FOREIGN KEY (AlunoId) REFERENCES Alunos(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Matriculas_Turmas FOREIGN KEY (TurmaId) REFERENCES Turmas(Id) ON DELETE CASCADE
);

IF OBJECT_ID('dbo.Aulas','U') IS NULL
CREATE TABLE Aulas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TurmaId INT NOT NULL,
    Materia NVARCHAR(100) NOT NULL,
    Professor NVARCHAR(120) NOT NULL,
    Inicio DATETIME2 NOT NULL,
    Fim DATETIME2 NOT NULL,
    Sala NVARCHAR(40) NULL,
    CONSTRAINT FK_Aulas_Turmas FOREIGN KEY (TurmaId) REFERENCES Turmas(Id) ON DELETE CASCADE
);

IF OBJECT_ID('dbo.Atividades','U') IS NULL
CREATE TABLE Atividades (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TurmaId INT NOT NULL,
    Titulo NVARCHAR(150) NOT NULL,
    Descricao NVARCHAR(500) NULL,
    Prazo DATETIME2 NOT NULL,
    CONSTRAINT FK_Atividades_Turmas FOREIGN KEY (TurmaId) REFERENCES Turmas(Id) ON DELETE CASCADE
);

IF OBJECT_ID('dbo.Entregas','U') IS NULL
CREATE TABLE Entregas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AlunoId INT NOT NULL,
    AtividadeId INT NOT NULL,
    DataEntrega DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_Entregas_Aluno_Atividade UNIQUE (AlunoId, AtividadeId),
    CONSTRAINT FK_Entregas_Alunos FOREIGN KEY (AlunoId) REFERENCES Alunos(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Entregas_Atividades FOREIGN KEY (AtividadeId) REFERENCES Atividades(Id) ON DELETE CASCADE
);", db))
                cmd.ExecuteNonQuery();
        }
    }
}
