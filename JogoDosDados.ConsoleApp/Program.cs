using System.Security.Cryptography;

class Program
{
    static void Main(string[] args)
    {
        const int LinhaChegada = 30;
        const int avancoExtra = 3;
        const int PenalidadeRecuo = 2;
        while (true)
        {
            int posicaoJogador = 0;
            int posicaoComputador = 0;
            bool jogoEstaEmAndamento = true;

            while (jogoEstaEmAndamento)
            {
                Console.Clear();
                Console.WriteLine("------------------------------");
                Console.WriteLine("Jogo dos Dados");
                Thread.Sleep(1000);
                Console.WriteLine("Carregando o jogo...");  
                Thread.Sleep(2000);
                Console.WriteLine("------------------------------");
                Console.WriteLine("Rodada do Jogador");
                Console.WriteLine("------------------------------");

                Console.Write("Pressione ENTER para lançar o dado... ");
                Console.ReadLine();

                int resultadoJogador = RandomNumberGenerator.GetInt32(1,7);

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

                Console.WriteLine("------------------------------");
                Console.WriteLine($"Rodada do Computador");
                Console.WriteLine("------------------------------");

                int resultadoComputador = RandomNumberGenerator.GetInt32(1,7);

                Console.WriteLine("------------------------------");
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
            }
 
            Console.WriteLine("Deseja continuar? (s/N)");
            string? opcaoContinuar = Console.ReadLine()?.ToUpper();

            if (opcaoContinuar != "S")
            break;
        }
    }
}