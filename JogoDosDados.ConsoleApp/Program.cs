using System.Security.Cryptography;

class Program
{
    static void Main(string[] args)
    {
        const int LinhaChegada = 30;
        while (true)
        {
            int posicaoJogador = 0;
            bool jogoEstaEmAndamento = true;

            while (jogoEstaEmAndamento)
            {
                Console.Clear();
                Console.WriteLine("------------------------------");
                Console.WriteLine("Jogo dos Dados:");
                Console.WriteLine("------------------------------");

                Console.Write("Pressione ENTER para lançar o dado... ");
                Console.ReadLine();

                int resultado = RandomNumberGenerator.GetInt32(1,7);

                Console.WriteLine("------------------------------");
                Console.WriteLine($"O número sorteado foi {resultado}");
                Console.WriteLine("------------------------------");

                posicaoJogador += resultado;

                if (posicaoJogador < LinhaChegada)
                    Console.WriteLine($"Você está na posição {posicaoJogador} de {LinhaChegada}");
                else
                {
                    Console.WriteLine($"Chegou a posição {posicaoJogador},Parabéns você ganhou!");

                    jogoEstaEmAndamento = false;
                }
                
                Console.Write("Pressione ENTER para continuar... ");
                Console.ReadLine();
            }
 
            Console.WriteLine("Deseja continuar? (s/N)");
            string? opcaoContinuar = Console.ReadLine()?.ToUpper();

            if (opcaoContinuar != "S")
            break;
        }
    }
}