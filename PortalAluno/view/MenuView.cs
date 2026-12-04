using System;

namespace PortalAluno.view
{
    public class MenuView
    {
        public int Exibir()
        {
            Console.WriteLine("========== PORTAL DO ALUNO ==========");
            Console.WriteLine("1 - Consultar portal do aluno");
            Console.WriteLine("2 - Cadastrar aluno");
            Console.WriteLine("3 - Cadastrar turma");
            Console.WriteLine("4 - Matricular aluno em turma");
            Console.WriteLine("5 - Cadastrar aula");
            Console.WriteLine("6 - Cadastrar atividade");
            Console.WriteLine("7 - Registrar entrega de atividade");
            Console.WriteLine("0 - Sair");
            Console.Write("Opção: ");
            int opcao;
            return int.TryParse(Console.ReadLine(), out opcao) ? opcao : -1;
        }

        public int LerInteiro(string mensagem)
        {
            int valor;
            Console.Write(mensagem);
            if (!int.TryParse(Console.ReadLine(), out valor)) throw new ArgumentException("Informe um número válido.");
            return valor;
        }

        public DateTime LerDataHora(string mensagem)
        {
            DateTime valor;
            Console.Write(mensagem + " (dd/MM/yyyy HH:mm): ");
            if (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy HH:mm",
                System.Globalization.CultureInfo.GetCultureInfo("pt-BR"),
                System.Globalization.DateTimeStyles.None, out valor))
                throw new ArgumentException("Data inválida. Use dd/MM/aaaa HH:mm.");
            return valor;
        }

        public string LerTexto(string mensagem)
        {
            Console.Write(mensagem);
            return Console.ReadLine();
        }
    }
}
