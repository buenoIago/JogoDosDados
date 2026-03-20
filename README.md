# 🎲 Jogo dos dados 🎲

   ![](./.docs/WindowsTerminal_LyjB61ofBS.gif)

   Este jogo de dados foi desenvolvido em C# e executado no Console, proporcionando uma experiência simples e interativa. O jogador compete contra o computador em uma corrida até a linha de chegada com elementos de sorte como bônus, penalidades e rodadas extras.

   Desenvolvido por Iago, na Academia do Programador

## Funcionalidades

   * Sistema de turnos entre jogador e computador
   * Geração aleatória de números com dado (1 a 6)
   * Avanço de posição conforme o resultado do dado
   * Casas especiais com bônus de avanço
   * Casas especiais com penalidade de recuo
   * Rodada extra ao tirar o número máximo (6)
   * Exibição da posição atual de cada jogador
   * Verificação automática de vitória ao atingir a linha de chegada
   * Interface interativa via Console com entrada do usuário
   * Opção de continuar ou encerrar o jogo após cada rodada

## Como jogar

   1. Execute o programa
   2. Pressione ENTER para lançar o dado
   3. Avance conforme o número sorteado
   4. Evite penalidades e aproveite os bônus
   5. Chegue primeiro à linha de chegada para vencer

## Como utilizar o programa

1. Clone o repositório ou baixe o código comprimido em .zip. 
2. Abra o emulador de terminal e navegue até a pasta raiz.
3. Utilize o comando abaixo para restaurar as dependências do projeto.

     ```
     dotnet restore
     ```

4. Em seguida compile e execute o projeto com o comando: 

    ```
    dotnet run --project JogoDosDados.Console.App
    ```

## Requistitos

* .NET SDK 10.0