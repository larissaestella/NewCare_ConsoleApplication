using System;

namespace HealthTracker
{
    /// <summary>
    /// representa um único registro de atividade, contendo tipo, data e valor.
    /// </summary>
    class Registro
    {
        public string Tipo { get; set; }
        public DateTime Data { get; set; }
        public double Valor { get; set; }
    }

    class Program
    {
        // arrays para armazenar os registros
        static string[] tipos = new string[100];
        static DateTime[] datas = new DateTime[100];
        static double[] valores = new double[100];

        // controla quantos registros foram adicionados
        static int contador = 0;

        // main metodo para iniciar o programa
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                MostrarMenuPrincipal();
                int opcao = LerInteiro("Escolha uma opção: ");

                switch (opcao)
                {
                    case 1:
                        AdicionarRegistro();
                        break;
                    case 2:
                        ListarRegistros();
                        break;
                    case 3:
                        ExibirEstatisticas();
                        break;
                    case 4:
                        Console.WriteLine("Encerrando o programa...");
                        return;

                    default:
                        Console.WriteLine("Opção inválida!");
                        Pausar();
                        break;
                }
            }
        }

        // menus
        /// <summary>
        /// Exibe o menu principal com todas as opções disponíveis
        /// </summary>
        static void MostrarMenuPrincipal()
        {
            Console.WriteLine("SISTEMA NEW CARE\n");
            Console.WriteLine("1 - Registrar atividade");
            Console.WriteLine("2 - Listar registros");
            Console.WriteLine("3 - Exibir estatísticas");
            Console.WriteLine("4 - Sair");
        }

        /// <summary>
        /// Exibe o menu com os tipos de atividade disponíveis para registro
        /// </summary>
        static void MostrarMenuAtividades()
        {
            Console.WriteLine("TIPOS DE ATIVIDADES\n");
            Console.WriteLine("1 - Exercícios Físicos");
            Console.WriteLine("2 - Hidratação");
            Console.WriteLine("3 - Horas de Sono");
            Console.WriteLine("4 - Voltar ao Menu Principal");
        }

        // funções auxiliares para entrada e validação de dados

        /// <summary>
        /// Lê e valida a entrada de um número inteiro informado pelo usuário
        /// </summary>
        /// <param name="mensagem">Mensagem exibida solicitando a entrada</param>
        /// <returns>um valor inteiro válido</returns>
        static int LerInteiro(string mensagem)
        {
            int numero;
            Console.Write(mensagem);

            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Entrada inválida! Digite um número inteiro: ");
            }
            return numero;
        }

        /// <summary>
        /// Lê e valida a entrada de um número real positivo informado pelo usuário
        /// </summary>
        /// <param name="mensagem">Mensagem exibida solicitando o valor</param>
        /// <returns>Um número real positivo válido</returns>
        static double LerDoublePositivo(string mensagem)
        {
            double numero;
            Console.Write(mensagem);

            while (!double.TryParse(Console.ReadLine(), out numero) || numero < 0)
            {
                Console.Write("Valor inválido! Insira um número positivo: ");
            }
            return numero;
        }

        /// <summary>
        /// Lê e valida uma data informada pelo usuário
        /// </summary>
        /// <param name="mensagem">Mensagem exibida solicitando a data</param>
        /// <returns>Uma data válida</returns>
        static DateTime LerData(string mensagem)
        {
            DateTime data;
            Console.Write(mensagem);

            while (!DateTime.TryParse(Console.ReadLine(), out data))
            {
                Console.Write("Data inválida! Digite no formato DD/MM/AAAA: ");
            }
            return data;
        }

        static void Pausar()
        {
            Console.Write("\nPressione Enter para continuar...");
            Console.ReadLine();
        }

        /// <summary>
        /// permite ao usuário adicionar um novo registro ao sistema
        /// solicita tipo, data e valor, validando as entradas
        /// </summary>
        static void AdicionarRegistro()
        {
            Console.Clear();
            Console.WriteLine("NOVO REGISTRO\n");

            while (true)
            {
                MostrarMenuAtividades();
                int tipoEscolhido = LerInteiro("\nSelecione o tipo de atividade: ");

                string tipo = "";
                string pergunta = "";

                // Seleciona o tipo de atividade
                switch (tipoEscolhido)
                {
                    case 1:
                        tipo = "Exercícios Físicos";
                        pergunta = "Quantos minutos de exercício você fez? ";
                        break;

                    case 2:
                        tipo = "Hidratação";
                        pergunta = "Quantos litros de água você ingeriu? ";
                        break;

                    case 3:
                        tipo = "Horas de Sono";
                        pergunta = "Quantas horas você dormiu? ";
                        break;

                    case 4:
                        Console.WriteLine("\nVoltando ao menu principal...");
                        Pausar();
                        return;

                    default:
                        Console.WriteLine("Opção inválida! Tente novamente.\n");
                        continue;
                }

                // coleta os dados
                DateTime data = LerData("Data da atividade (DD/MM/AAAA): ");
                double valor = LerDoublePositivo(pergunta);

                // salva nos arrays internos
                tipos[contador] = tipo;
                datas[contador] = data;
                valores[contador] = valor;
                contador++;

                Console.WriteLine("\nRegistro adicionado com sucesso!");
                Pausar();
                return;
            }
        }

        /// <summary>
        /// lista todos os registros cadastrados no sistema, exibindo tipo, data e valor
        /// </summary>
        static void ListarRegistros()
        {
            Console.Clear();
            Console.WriteLine("REGISTROS CADASTRADOS\n");

            if (contador == 0)
            {
                Console.WriteLine("Nenhum registro encontrado.");
                Pausar();
                return;
            }

            for (int i = 0; i < contador; i++)
            {
                string unidade = tipos[i] switch
                {
                    "Exercícios Físicos" => "minutos",
                    "Hidratação" => "litros",
                    "Horas de Sono" => "horas",
                    _ => ""
                };

                Console.WriteLine($"{i + 1}. {tipos[i]} | Data: {datas[i]:dd/MM/yyyy} | Quantidade: {valores[i]} {unidade}");
            }

            Pausar();
        }

        /// <summary>
        /// exibe estatísticas gerais e por tipo de atividade
        /// </summary>
        static void ExibirEstatisticas()
        {
            Console.Clear();
            Console.WriteLine("ESTATÍSTICAS\n");

            if (contador == 0)
            {
                Console.WriteLine("Nenhum registro cadastrado.");
                Pausar();
                return;
            }

            double somaTotal = 0;

            for (int i = 0; i < contador; i++)
            {
                somaTotal += valores[i];
            }

            Console.WriteLine($"Total de registros: {contador}");
            Console.WriteLine($"Soma total dos valores: {somaTotal}");
            Console.WriteLine($"Média geral: {somaTotal / contador:F2}\n");

            Console.WriteLine("Estatísticas por atividade:");

            string[] categorias = { "Exercícios Físicos", "Hidratação", "Horas de Sono" };

            foreach (var categoria in categorias)
            {
                double soma = 0;
                int qtd = 0;

                for (int i = 0; i < contador; i++)
                {
                    if (tipos[i] == categoria)
                    {
                        soma += valores[i];
                        qtd++;
                    }
                }

                if (qtd > 0)
                    Console.WriteLine($"{categoria}: Soma = {soma}, Média = {soma / qtd:F2}");
            }

            Pausar();
        }
    }
}
