using System.Security.Cryptography;

static class Jogador
{      
    public static int posicao = 0;
    private const int LinhaChegada = 30;
    private const int avancoExtra = 3;
    private const int PenalidadeRecuo = 2;

    public static int TurnoJogador()
    {
        do
        {
            ExibirCabecalho();

            Console.Write("Pressione ENTER para lançar o dado... ");
            Console.ReadLine();

            int resultadoJogador = RandomNumberGenerator.GetInt32(1, 7);

            Console.WriteLine("------------------------------");
            Console.WriteLine($"O número sorteado foi {resultadoJogador}");
            Console.WriteLine("------------------------------");

            posicao += resultadoJogador;

            Console.WriteLine($"Você está na posição {posicao} de {LinhaChegada}");

            if (posicao == 5 || posicao == 10 || posicao == 15 || posicao == 25)
            {
                Console.WriteLine($"\nQUE SORTE! Ganhou um avanço de {avancoExtra} casas");
                posicao += avancoExtra;
                Console.WriteLine($"\nVocê está na posição {posicao} de {LinhaChegada}");
                Console.WriteLine("------------------------------");
            }
            else if (posicao == 7 || posicao == 13 || posicao == 10)
            {
                Console.WriteLine($"\nQUE AZAR :( Você recebeu uma penalidade de {PenalidadeRecuo} casas");
                posicao -= PenalidadeRecuo;
                Console.WriteLine($"\nVocê está na posição {posicao} de {LinhaChegada}");
                Console.WriteLine("------------------------------");
            }

            if (posicao >= LinhaChegada)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nChegou a posição {posicao}, Parabéns você ganhou!");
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
        Console.WriteLine($"Rodada do jogador");
        Console.WriteLine("------------------------------");
    }
}
