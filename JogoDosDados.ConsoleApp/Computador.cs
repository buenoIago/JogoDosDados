using System.Security.Cryptography;

static class Computador
{
    public static int TurnoComputador(
        int posicaoComputador,
        int LinhaChegada,
        int avancoExtra,
        int PenalidadeRecuo
    )
    {
        do
        {
            ExibirCabecalho();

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
