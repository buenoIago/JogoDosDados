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
                posicaoJogador = Jogador.TurnoJogador(
                    posicaoJogador, 
                    LinhaChegada,
                    avancoExtra,
                    PenalidadeRecuo
                );

                if (posicaoJogador >= LinhaChegada)
                    break;

                posicaoComputador = Computador.TurnoComputador(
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
