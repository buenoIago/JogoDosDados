using System.Security.Cryptography;

static class Computador
{
    public static int posicao = 0;
    private const int LinhaChegada = 30;
    private const int avancoExtra = 3;
    private const int PenalidadeRecuo = 2;

    public static int TurnoComputador()
    {
        do
        {
            ExibirCabecalho();

            int resultadoComputador = RandomNumberGenerator.GetInt32(1, 7);

            Console.WriteLine($"O número sorteado foi {resultadoComputador}");
            Console.WriteLine("------------------------------");

            posicao += resultadoComputador;

            Console.WriteLine($"O computador está na posição {posicao} de {LinhaChegada}");

            if (posicao == 5 || posicao == 10 || posicao == 15 || posicao == 25)
            {
                Console.WriteLine($"\nComputador ganhou um avanço de {avancoExtra} casas");
                posicao += avancoExtra;
                Console.WriteLine($"\nComputador está na posição {posicao} de {LinhaChegada}");
                Console.WriteLine("------------------------------");
                Thread.Sleep(1000);
            }
            else if (posicao == 7 || posicao == 13 || posicao == 10)
            {
                Console.WriteLine($"\nComputador recebeu uma penalidade de {PenalidadeRecuo} casas");
                posicao -= PenalidadeRecuo;
                Console.WriteLine($"\nComputador está na posição {posicao} de {LinhaChegada}");
                Console.WriteLine("------------------------------");
                Thread.Sleep(2500);
            }
            Thread.Sleep(2000);

            if (posicao >= LinhaChegada)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nQUE PENA! O Computador Chegou a posição {posicao}, o computador ganhou!");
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

        return posicao;
    }

    public static bool Venceu()
    {
        return posicao >= LinhaChegada;
    }
    private static void ExibirCabecalho()
    {
        Console.Clear();
        Console.WriteLine("------------------------------");
        Console.WriteLine("Jogo dos Dados");
        Console.WriteLine("Carregando o jogo...");
        Thread.Sleep(1000);
        Console.WriteLine("------------------------------");
        Console.WriteLine($"Rodada do computador");
        Console.WriteLine("------------------------------");
    }
}
