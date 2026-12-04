using PortalAluno.controller;
using PortalAluno.dados;
using PortalAluno.model;
using PortalAluno.view;
using System;

namespace PortalAluno
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            try
            {
                Database.Inicializar();

                var alunoRepo = new AlunoRepository();
                var turmaRepo = new TurmaRepository();
                var portalRepo = new PortalRepository();

                var alunoController = new AlunoController(alunoRepo);
                var turmaController = new TurmaController(turmaRepo);
                var portalController = new PortalController(portalRepo, alunoController, turmaController);

                var menu = new MenuView();
                var view = new PortalView();

                int opcao;
                do
                {
                    Console.Clear();
                    opcao = menu.Exibir();
                    Console.WriteLine();

                    try
                    {
                        switch (opcao)
                        {
                            case 1:
                                int idAluno = menu.LerInteiro("ID do aluno: ");
                                Aluno aluno = portalController.BuscarAluno(idAluno);
                                if (aluno == null) { view.Mensagem("Aluno não encontrado."); break; }
                                view.MostrarAluno(aluno);
                                view.MostrarAulas(portalController.AulasDoAluno(idAluno));
                                view.MostrarPendencias(portalController.PendenciasDoAluno(idAluno));
                                break;

                            case 2:
                                var novoAluno = new Aluno(0, menu.LerTexto("Nome: "), menu.LerTexto("E-mail: "));
                                alunoController.Cadastrar(novoAluno);
                                view.Mensagem("Aluno cadastrado com sucesso.");
                                break;

                            case 3:
                                var novaTurma = new Turma(0, menu.LerTexto("Nome da turma: "), menu.LerTexto("Curso: "));
                                turmaController.Cadastrar(novaTurma);
                                view.Mensagem("Turma cadastrada com sucesso.");
                                break;

                            case 4:
                                portalController.Matricular(menu.LerInteiro("ID do aluno: "), menu.LerInteiro("ID da turma: "));
                                view.Mensagem("Matrícula realizada com sucesso.");
                                break;

                            case 5:
                                var aula = new Aula();
                                aula.TurmaId = menu.LerInteiro("ID da turma: ");
                                aula.Materia = menu.LerTexto("Matéria: ");
                                aula.Professor = menu.LerTexto("Professor: ");
                                aula.Inicio = menu.LerDataHora("Início");
                                aula.Fim = menu.LerDataHora("Fim");
                                aula.Sala = menu.LerTexto("Sala: ");
                                portalController.CadastrarAula(aula);
                                view.Mensagem("Aula cadastrada com sucesso.");
                                break;

                            case 6:
                                var atividade = new Atividade();
                                atividade.TurmaId = menu.LerInteiro("ID da turma: ");
                                atividade.Titulo = menu.LerTexto("Título: ");
                                atividade.Descricao = menu.LerTexto("Descrição: ");
                                atividade.Prazo = menu.LerDataHora("Prazo de entrega");
                                portalController.CadastrarAtividade(atividade);
                                view.Mensagem("Atividade cadastrada com sucesso.");
                                break;

                            case 7:
                                int alunoEntrega = menu.LerInteiro("ID do aluno: ");
                                int atividadeEntrega = menu.LerInteiro("ID da atividade: ");
                                portalController.EntregarAtividade(alunoEntrega, atividadeEntrega);
                                view.Mensagem("Entrega registrada. A atividade não aparecerá mais como pendente.");
                                break;

                            case 0:
                                Console.WriteLine("Encerrando o sistema...");
                                break;

                            default:
                                view.Mensagem("Opção inválida.");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        view.Mensagem("Não foi possível realizar a operação: " + ex.Message);
                    }

                    if (opcao != 0)
                    {
                        Console.WriteLine("\nPressione uma tecla para continuar...");
                        Console.ReadKey();
                    }
                } while (opcao != 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao iniciar o sistema: " + ex.Message);
                Console.WriteLine("Verifique se o SQL Server LocalDB está instalado.");
                Console.ReadKey();
            }
        }
    }
}
