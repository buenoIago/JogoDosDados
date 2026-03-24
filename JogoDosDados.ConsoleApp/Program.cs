using System.Threading;
class Program
{
    static void Main(string[] args)
    {

        while (true)
        {
            InicializarPartida();

            while (true)
            {
                Jogador.TurnoJogador();

                if (Jogador.Venceu())
                    break;

                Computador.TurnoComputador();

                if (Computador.Venceu())
                    break;
            }

            if (!JogadorDesejaContinuar())
            {
                break;
            }
    }
    static void InicializarPartida()
        {
           Jogador.posicao = 0;
           Computador.posicao = 0;
        }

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
