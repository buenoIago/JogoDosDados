using System.Security.Cryptography;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        const int LinhaChegada = 30;
        const int avancoExtra = 3;
        const int PenalidadeRecuo = 2;

        ExecutarPartida(LinhaChegada, avancoExtra, PenalidadeRecuo);
    }
    static void ExecutarPartida(
        int LinhaChegada,
        int avancoExtra,
        int PenalidadeRecuo
    )
    {
        while (true)
        {
            int posicaoJogador = 0;
            int posicaoComputador = 0;
            while (true)
            {
                posicaoJogador = TurnoJogador( 
                    posicaoJogador, 
                    LinhaChegada,
                    avancoExtra,
                    PenalidadeRecuo
                );

                if (posicaoJogador >= LinhaChegada)
                    break;

                posicaoComputador = TurnoComputador(
                    posicaoComputador,
                    LinhaChegada,
                    avancoExtra,
                    PenalidadeRecuo
                );

                if (posicaoComputador >= LinhaChegada)
                    break;
            }
            if (!JogadorDesejaContinuar())
            {
                break;
            }
        }
    }
    static int TurnoJogador(
        int posicaoJogador,
        int LinhaChegada,
        int avancoExtra,
        int PenalidadeRecuo)
    {
        do
        {
            ExibirCabeçalho("jogador");

            Console.Write("Pressione ENTER para lançar o dado... ");
            Console.ReadLine();

            int resultadoJogador = RandomNumberGenerator.GetInt32(1, 7);

            Console.WriteLine("------------------------------");
            Console.WriteLine($"O número sorteado foi {resultadoJogador}");
            Console.WriteLine("------------------------------");

            posicaoJogador += resultadoJogador;

            Console.WriteLine($"Você está na posição {posicaoJogador} de {LinhaChegada}");

            if (posicaoJogador == 5 || posicaoJogador == 10 || posicaoJogador == 15 || posicaoJogador == 25)
            {
                Console.WriteLine($"\nQUE SORTE! Ganhou um avanço de {avancoExtra} casas");
                posicaoJogador += avancoExtra;
                Console.WriteLine($"\nVocê está na posição {posicaoJogador} de {LinhaChegada}");
                Console.WriteLine("------------------------------");
            }
            else if (posicaoJogador == 7 || posicaoJogador == 13 || posicaoJogador == 10)
            {
                Console.WriteLine($"\nQUE AZAR :( Você recebeu uma penalidade de {PenalidadeRecuo} casas");
                posicaoJogador -= PenalidadeRecuo;
                Console.WriteLine($"\nVocê está na posição {posicaoJogador} de {LinhaChegada}");
                Console.WriteLine("------------------------------");
            }

            if (posicaoJogador >= LinhaChegada)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nChegou a posição {posicaoJogador}, Parabéns você ganhou!");
                Console.ResetColor();


                Console.Write("\nPressione ENTER para continuar... ");
                Console.ReadLine();
                break;
            }

            if (resultadoJogador == 6)
            {
                Console.WriteLine("RODADA EXTRA!");
                Console.WriteLine("Pressione ENTER para jogar o dado novamente");
                Console.WriteLine("------------------------------");
                Console.ReadLine();

                continue;
            }

            else
            {
                Console.Write("\nPressione ENTER para continuar... ");
                Console.ReadLine();

                break;
            }


        } while (true);

        return posicaoJogador;
    }
    static int TurnoComputador(
        int posicaoComputador,
        int LinhaChegada,
        int avancoExtra,
        int PenalidadeRecuo
    )
    {
        do
        {
            ExibirCabeçalho("Computador");

            int resultadoComputador = RandomNumberGenerator.GetInt32(1, 7);

            Console.WriteLine($"O número sorteado foi {resultadoComputador}");
            Console.WriteLine("------------------------------");

            posicaoComputador += resultadoComputador;

            Console.WriteLine($"O computador está na posição {posicaoComputador} de {LinhaChegada}");

            if (posicaoComputador == 5 || posicaoComputador == 10 || posicaoComputador == 15 || posicaoComputador == 25)
            {
                Console.WriteLine($"\nComputador ganhou um avanço de {avancoExtra} casas");
                posicaoComputador += avancoExtra;
                Console.WriteLine($"\nComputador está na posição {posicaoComputador} de {LinhaChegada}");
                Console.WriteLine("------------------------------");
                Thread.Sleep(2500);
            }
            else if (posicaoComputador == 7 || posicaoComputador == 13 || posicaoComputador == 10)
            {
                Console.WriteLine($"\nComputador recebeu uma penalidade de {PenalidadeRecuo} casas");
                posicaoComputador -= PenalidadeRecuo;
                Console.WriteLine($"\nComputador está na posição {posicaoComputador} de {LinhaChegada}");
                Console.WriteLine("------------------------------");
                Thread.Sleep(2500);
            }
            Thread.Sleep(2000);

            if (posicaoComputador >= LinhaChegada)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nQUE PENA! O Computador Chegou a posição {posicaoComputador}, o computador ganhou!");
                Console.ResetColor();
                Console.WriteLine("------------------------------");
                break;

            }

            if (resultadoComputador == 6)
            {
                Console.WriteLine("RODADA EXTRA!");
                Console.WriteLine("Jogando o dado novamente");
                Console.WriteLine("------------------------------");
                Thread.Sleep(2500);

                continue;
            }

            else
            {
                Console.Write("\nFinalizando rodada do computador");
                Thread.Sleep(2500);
                break;
            }

        } while (true);

        return posicaoComputador;
    }
    static void ExibirCabeçalho(string nomeJogador)
    {
        Console.Clear();
        Console.WriteLine("------------------------------");
        Console.WriteLine("Jogo dos Dados");
        Console.WriteLine("Carregando o jogo...");
        Thread.Sleep(1000);
        Console.WriteLine("------------------------------");
        Console.WriteLine($"Rodada do {nomeJogador}");
        Console.WriteLine("------------------------------");
    }
    static bool JogadorDesejaContinuar()
    {

        Console.WriteLine("Deseja continuar? (s/N)");
        string? opcaoContinuar = Console.ReadLine()?.ToUpper();

        if (opcaoContinuar != "S")
            return false;

        else
            return true;

    }
}
