using System.Drawing;
using System.Security.Cryptography;

class Program
{
    static void Main(string[] args)
    {
        const int LinhaChegada = 30;
        const int avancoExtra = 3;
        const int PenalidadeRecuo = 2;
        bool jogoEstaEmAndamento = true;

        Console.Clear();
        Console.WriteLine("------------------------------");
        Console.WriteLine("Jogo dos Dados");
        Thread.Sleep(1000);
        Console.WriteLine("Carregando o jogo...");
        Thread.Sleep(2000);

        while (true)
        {
            if (jogoEstaEmAndamento)
            {
                turnoJogador();
                turnoComputador();
            }
            else
                desejaContinuar();
        }

        static void turnoJogador(int posicaoJogador = 0, bool jogoEstaEmAndamento = true)
        {
            while (jogoEstaEmAndamento)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("------------------------------");
                Console.WriteLine("Rodada do Jogador");
                Console.WriteLine("------------------------------");
                Console.ResetColor();

                Console.Write("Pressione ENTER para lançar o dado... ");
                Console.ReadLine();

                int resultadoJogador = RandomNumberGenerator.GetInt32(1, 7);

                Console.WriteLine("------------------------------");
                Console.WriteLine($"O número sorteado foi {resultadoJogador}");
                Console.WriteLine("------------------------------");

                posicaoJogador += resultadoJogador;

                if (posicaoJogador == 5 || posicaoJogador == 10 || posicaoJogador == 15 || posicaoJogador == 25)
                {
                    Console.WriteLine($"\nQUE SORTE! Ganhou um avanço de {avancoExtra} casas");
                    posicaoJogador += avancoExtra;
                    Console.WriteLine($"\nVocê está na posição {posicaoJogador} de {LinhaChegada}");
                }
                else if (posicaoJogador == 7 || posicaoJogador == 13 || posicaoJogador == 10)
                {
                    Console.WriteLine($"\nQUE AZAR :( Você recebeu uma penalidade de {PenalidadeRecuo} casas");
                    posicaoJogador -= PenalidadeRecuo;
                    Console.WriteLine($"\nVocê está na posição {posicaoJogador} de {LinhaChegada}");
                }

                if (posicaoJogador >= LinhaChegada)
                {
                    Console.WriteLine($"\nChegou a posição {posicaoJogador}, Parabéns você ganhou!");

                    jogoEstaEmAndamento = false;

                    Console.Write("\nPressione ENTER para continuar... ");
                    Console.ReadLine();
                    continue;
                }

                Console.Write("\nPressione ENTER para continuar... ");
                Console.ReadLine();

                Console.Clear();
                jogoEstaEmAndamento = false;
            }
        }

        static void turnoComputador(int posicaoComputador = 0, bool jogoEstaEmAndamento = true)
        {
            while (jogoEstaEmAndamento)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("------------------------------");
                Console.WriteLine($"Rodada do Computador");
                Console.WriteLine("------------------------------");
                Console.ResetColor();

                int resultadoComputador = RandomNumberGenerator.GetInt32(1, 7);

                Console.WriteLine("\n------------------------------");
                Console.WriteLine($"O número sorteado foi {resultadoComputador}");
                Console.WriteLine("------------------------------");

                posicaoComputador += resultadoComputador;

                Console.WriteLine($"\nO computador está na posição {posicaoComputador} de {LinhaChegada}");

                if (posicaoComputador == 5 || posicaoComputador == 10 || posicaoComputador == 15 || posicaoComputador == 25)
                {
                    Console.WriteLine($"\nQUE SORTE! Ganhou um avanço de {avancoExtra} casas");
                    posicaoComputador += avancoExtra;
                    Console.WriteLine($"\nVocê está na posição {posicaoComputador} de {LinhaChegada}");
                }
                else if (posicaoComputador == 7 || posicaoComputador == 13 || posicaoComputador == 10)
                {
                    Console.WriteLine($"\nQUE AZAR :( Você recebeu uma penalidade de {PenalidadeRecuo} casas");
                    posicaoComputador -= PenalidadeRecuo;
                    Console.WriteLine($"\nVocê está na posição {posicaoComputador} de {LinhaChegada}");
                }

                if (posicaoComputador >= LinhaChegada)
                {
                    Console.WriteLine($"\nChegou a posição {posicaoComputador}, Parabéns você ganhou!");

                    jogoEstaEmAndamento = false;
                }

                Console.Write("\nPressione ENTER para continuar... ");
                Console.ReadLine();
                jogoEstaEmAndamento = false;
            }
        }

        static bool desejaContinuar()
        {
            Console.WriteLine("Deseja jogar novamente? (s/n)");
            string? opcaoContinuar = Console.ReadLine();

            if (opcaoContinuar?.ToUpper() != "S")
            {
                Thread.Sleep(750);
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("Encerrando o programa. Até mais...");
                Console.WriteLine("--------------------------------------------------");
                return false;
            }

            return true;
        }
    }
}