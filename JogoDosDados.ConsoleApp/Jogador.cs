using System.Security.Cryptography;

static class Jogador
{      
    public static int TurnoJogador(
        int posicaoJogador,
        int LinhaChegada,
        int avancoExtra,
        int PenalidadeRecuo)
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
