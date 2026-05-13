using System;




namespace Dungeon
{
    class Program
    {
        static void Main(string[] args)
        {
            int [] idJogador = new int[50];
            string [] nomeJogador = new string [50];
            int [] vidaJogador = new int [50];
            int [] ataqueJogador = new int [50];
            int [] defesaJogador = new int [50];
            int [] pontuacaoJogador = new int [50];
            int quantidadeJogadores = 0, opcao = 1, IDtemp = 0, IDcheck = 0, n = 1;
            int jogador = 0, E = 0, I = 0, X = 0, ativar = 0; 
            double calcular = 0.0;
            bool mostrar = false;
            string situacaoVida = "A", situacaoDesempenho = "A";
            char tecla = 'W';
            char[,] mapa = new char[10,10];
            bool[,] pontosVisitadas = new bool[10,10];
            Random random = new Random();
            
            while (opcao != 0)
            {
                Console.WriteLine("===== DUNGEON EXPLORER =====");
                Console.WriteLine("Escolha uma opção: ");
                Console.WriteLine(" 1 - Cadastrar jogador\n 2 - Listar jogador\n 3 - Buscar jogador por ID\n 4 - Remover Jogador\n 5 - Gerar mapa da masmorra\n 6 - Mostrar mapa\n 7 - Movimentar Jogador\n 8 - Exibir relátorio da exploração\n 0 - Sair");
                opcao = int.Parse(Console.ReadLine());
        
                if (opcao == 1)
                {
                    CadastrarJogador(ref quantidadeJogadores,IDtemp,idJogador,nomeJogador,  ataqueJogador,vidaJogador,defesaJogador,pontuacaoJogador);
                }
                if (opcao == 2)
                {
                    ListarJogadores(ref  quantidadeJogadores, idJogador, nomeJogador, vidaJogador, ataqueJogador, defesaJogador, pontuacaoJogador);
                }
                if (opcao == 3)
                {
                    BuscarJogador(ref quantidadeJogadores, ref ativar,  IDcheck,  idJogador,   nomeJogador,   vidaJogador,   ataqueJogador,   defesaJogador,   pontuacaoJogador);
                }
                
                if (opcao == 4)
                {
                   RemoverJogador(ref quantidadeJogadores,IDcheck,idJogador,nomeJogador,  vidaJogador,ataqueJogador,defesaJogador,pontuacaoJogador);
                }
                if (opcao == 5)
                {
                   GerarMapa(ref mostrar, mapa, jogador, random, ref E, ref X , ref I, pontosVisitadas);
                }
                if (opcao == 6)
                {
                   MostrarMapa(ref mostrar,mapa,ref  I, ref  X, ref E);  
                }
                if (opcao == 7)
                {
                    MoverJogador(ref tecla,ref mostrar,ref ativar, mapa, ref quantidadeJogadores, idJogador, pontuacaoJogador, pontosVisitadas);
                }
                if (opcao == 8)
                {
                    ExibirRelatorioExploracao(mapa, E, mostrar, I, X, pontosVisitadas, calcular, idJogador, vidaJogador, pontuacaoJogador, situacaoVida, situacaoDesempenho,ativar, quantidadeJogadores);
                }
            }
        }
        public static void CadastrarJogador(  ref int  quantidadeJogadores , int IDtemp, int [] idJogador, string [] nomeJogador,  int [] ataqueJogador, int [] vidaJogador, int [] defesaJogador, int [] pontuacaoJogador)
        {
            if (quantidadeJogadores == 50)
                    {
                        Console.WriteLine("Limite máximo atingido");
                    }
                    else 
                    {
                        int index = quantidadeJogadores;
                        Console.WriteLine("ID do jogador: ");
                        IDtemp = int.Parse(Console.ReadLine());




                        for (int i = 0; i < quantidadeJogadores+1; i++)
                        {
                            if (IDtemp == idJogador[i])
                            {
                               Console.WriteLine("Esse ID já existe! Digite o ID novamene :");
                               IDtemp = int.Parse(Console.ReadLine());
                               i = -1;
                            }
                        }




                        index = quantidadeJogadores;
                        idJogador [index] = IDtemp;
                        
                        int n = quantidadeJogadores;
                        if(quantidadeJogadores == 0) n = 1;
                                        
                        for (int i = 0; i < n; i++)
                        {
                           Console.WriteLine("Nome do Jogador: ");
                           nomeJogador[index] = Console.ReadLine();




                           Console.WriteLine("Ataque do jogador: ");
                           ataqueJogador[index] = int.Parse(Console.ReadLine());
                                                
                           Console.WriteLine("Vida do jogador: ");
                           vidaJogador[index] =int.Parse(Console.ReadLine());




                           Console.WriteLine("Defesa do jogador: ");
                           defesaJogador[index] = int.Parse(Console.ReadLine());
                       
                           Console.WriteLine("Pontuação do jogador: ");
                           pontuacaoJogador[index] = int.Parse(Console.ReadLine());
                        }
                    
                        quantidadeJogadores++;
                    }
        }
        public static void ListarJogadores(ref int quantidadeJogadores, int []idJogador, string []nomeJogador, int [] vidaJogador, int [] ataqueJogador, int [] defesaJogador, int [] pontuacaoJogador)
        {
            if (quantidadeJogadores == 0) 
            {
                Console.WriteLine("Sem jogadores no momento");
            }
                    
                for (int i = 0; i < quantidadeJogadores; i++)
                {
                    Console.WriteLine("ID:  " + idJogador[i]);
                    Console.WriteLine("Nome:  " + nomeJogador[i]);
                    Console.WriteLine("Vida:  " + vidaJogador[i]);
                    Console.WriteLine("Ataque: " + ataqueJogador[i]);
                    Console.WriteLine("Defesa: " + defesaJogador[i]);
                    Console.WriteLine("Pontuação: " + pontuacaoJogador[i]);
                }
        }
        public static void BuscarJogador( ref int quantidadeJogadores, ref int ativar, int IDcheck,int [] idJogador, string [] nomeJogador, int [] vidaJogador, int [] ataqueJogador, int [] defesaJogador, int [] pontuacaoJogador)
        {
            bool buscar = false;
            Console.WriteLine("Inserir ID: ");
            IDcheck = int.Parse(Console.ReadLine());
        
            for (int i = 0; i < quantidadeJogadores; i++)
            {
                if (IDcheck == idJogador[i])
                {
                    Console.WriteLine("ID:  " + idJogador[i]);
                    Console.WriteLine("Nome:  " + nomeJogador[i]);
                    Console.WriteLine("Vida:  " + vidaJogador[i]);
                    Console.WriteLine("Ataque: " + ataqueJogador[i]);
                    Console.WriteLine("Defesa: " + defesaJogador[i]);
                    Console.WriteLine("Pontuação: " + pontuacaoJogador[i]);
                    buscar = true;
                    Console.WriteLine("Que ativar esse jogador?(1 Sim/0 Não) ");
                    ativar = int.Parse(Console.ReadLine());
                    if (ativar == 1)
                    {
                        ativar = IDcheck;
                    }
                    i = quantidadeJogadores;
                }
            }
                if (!buscar)
                {
                    Console.WriteLine("Esse ID não existe");
                }
        }
        public static void RemoverJogador(ref int quantidadeJogadores, int IDcheck, int [] idJogador, string [] nomeJogador, int [] vidaJogador, int [] ataqueJogador, int [] defesaJogador, int [] pontuacaoJogador)
        {
             Console.WriteLine("ID do jogador que você quer remover: ");
                    IDcheck = int.Parse(Console.ReadLine());




                    bool posicao = false;




                    for (int i = 0; i < quantidadeJogadores; i++)
                    {
                       if (idJogador[i] == IDcheck)
                       {
                           posicao = true;
                           for (int j = i; j < quantidadeJogadores; j++)
                           {
                              idJogador[j] = idJogador[j + 1];
                              nomeJogador[j] = nomeJogador[j + 1];
                              vidaJogador[j] = vidaJogador[j + 1];
                              ataqueJogador[j] = ataqueJogador[j + 1];
                              defesaJogador[j] = defesaJogador[j + 1];
                              pontuacaoJogador[j] = pontuacaoJogador[j + 1];
                           }
                           quantidadeJogadores--; 
                        }
                        
                    }




                    if (!posicao)
                    {
                      Console.WriteLine("Esse ID não existe");
                    }
        }
        public static void GerarMapa(ref bool mostrar, char [,] mapa, int jogador, Random random,ref int E,ref int X,ref int I, bool [,] pontosVisitadas)
        {
             mostrar = true;
                   for (int linha = 0; linha < mapa.GetLength(0); linha++)
                   {
                     for (int coluna= 0; coluna < mapa.GetLength(1); coluna++)
                     {
                        mapa [linha, coluna] = (char)('0' + random.Next(1,5));
                     }
                   }
                   for (int linha = 0; linha < mapa.GetLength(0); linha++)
                   {
                     for (int coluna= 0; coluna < mapa.GetLength(1); coluna++)
                     {
                        pontosVisitadas [linha, coluna] = false;
                     }
                   }
                   for (int linha = 0; linha < mapa.GetLength(0); linha++)
                   {
                     for (int coluna= 0; coluna < mapa.GetLength(1); coluna++)
                     {
                        if (mapa[linha,coluna] == '1')
                        {
                            mapa[linha,coluna] = '.';
                        }
                        
                        if (mapa[linha,coluna] == '2')
                        {
                            mapa[linha,coluna] = 'E';
                        }
                        
                        if (mapa[linha,coluna] == '3')
                        {
                            mapa[linha,coluna] = 'I';
                        }
                        
                        if (mapa[linha,coluna] == '4')
                        {
                            mapa[linha,coluna] = 'X';
                        }
                     }
                   }
                   for (int linha = 0; linha < mapa.GetLength(0); linha++)
                   {
                     for (int coluna= 0; coluna < mapa.GetLength(1); coluna++)
                     {
                       if (mapa[linha,coluna] == '.')
                       {
                           Console.WriteLine($"linha: {linha} coluna: {coluna}");
                           Console.WriteLine("Quer colocar o jogador aqui?[SIM = 1/NÂO = 0] ");
                           jogador = int.Parse(Console.ReadLine());
                           if (jogador == 1)
                           {
                               mapa[linha,coluna] = 'P';
                               pontosVisitadas[linha,coluna] = true;
                               linha = 10;
                               coluna = 10;
                           }
                       }
                       if (linha == 9 && coluna == 9)
                        {
                            linha = 0;
                            coluna = 0;
                        }
                     }
                   }
        }
        public static void MostrarMapa(ref bool mostrar,char [,] mapa,ref int I,ref int X, ref int E)
        {
            if (mostrar == true)
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine (" ");
                    for (int j = 0; j < 10; j++)
                    {
                        Console.Write(" " + mapa[i,j]);
                    }
                }
                    Console.WriteLine (" ");
            }
            else 
            {
              Console.WriteLine("Mapa ainda não foi gerado. Selecione a opção 5 primeiro.");
            }
        }
        public static void MoverJogador(ref char tecla,ref bool mostrar,ref int ativar, char [,] mapa,ref int quantidadeJogadores, int [] idJogador, int [] pontuacaoJogador, bool [,] pontosVisitadas)
        {
            if (ativar == 0)
            {
                Console.WriteLine("Nenhum jogador selecionado. Utilize a opção de busca por ID.");
            }
            else if (mostrar == false)
            {
                Console.WriteLine("Mapa ainda não foi gerado. Selecione a opção 5 primeiro.");
            }
            else
            {
                tecla = 'W';
                while(tecla != 'X') 
                {
                    for (int i = 0; i < 10; i++)
                    {
                       Console.WriteLine (" ");
                       for (int j = 0; j < 10; j++)
                       {
                          Console.Write(" " + mapa[i,j]);
                       }
                    }
                    Console.WriteLine (" ");
                    for (int i = 0; i < 10; i++)
                    {
                        for (int j = 0; j < 10; j++)
                        {
                            if (mapa[i,j] == 'P')
                            {
                                Console.WriteLine("W-A-S-D");
                                Console.WriteLine("X-Sair");
                                tecla = char.Parse(Console.ReadLine());
                                pontosVisitadas[i,j] = true;
                                if (tecla == 'W' || tecla == 'w')
                                {
                                    if (i == 0)
                                    {
                                        mapa[i,j] = 'P';
                                    }
                                    if (i > 0)
                                    {
                                        mapa[i,j] = '.';
                                        i--;
                                        if (mapa[i,j] == '.')
                                        {
                                            mapa[i,j] = 'P';
                                            i = 10;
                                            j = 10;
                                        }
                                        else if (mapa[i,j] == 'E')
                                        {
                                            mapa[i,j] = 'P';
                                            for (i = 0; i < quantidadeJogadores; i++)
                                            {
                                                if (ativar == idJogador[i])
                                                {
                                                    pontuacaoJogador[i] += 20;
                                                }
                                            }
                                            i = 10;
                                            j = 10;
                                        }
                                        else if (mapa[i,j] == 'I')
                                        {
                                            mapa[i,j] = 'P';
                                            for (i = 0; i < quantidadeJogadores; i++)
                                            {
                                                if (ativar == idJogador[i])
                                                {
                                                    pontuacaoJogador[i] += 10;
                                                }
                                            }
                                            i = 10;
                                            j = 10;
                                        }
                                        else if (mapa[i,j] == 'X')
                                        {
                                            i++;
                                            mapa[i,j] = 'P';
                                            i = 10;
                                            j = 10;
                                        }
                                    }
                                }
                                if (tecla == 'S' || tecla == 's')
                                {
                                    if (i == 10)
                                    {
                                        mapa[i,j] = 'P';
                                    }
                                    if (i < 10)
                                    {
                                        mapa[i,j] = '.';
                                        i++;
                                        if (mapa[i,j] == '.')
                                        {
                                            mapa[i,j] = 'P';
                                            i = 10;
                                            j = 10;
                                        }
                                        else if (mapa[i,j] == 'E')
                                        {
                                            mapa[i,j] = 'P';
                                            for (i = 0; i < quantidadeJogadores; i++)
                                            {
                                                if (ativar == idJogador[i])
                                                {
                                                    pontuacaoJogador[i] += 20;
                                                }
                                            }
                                            i = 10;
                                            j = 10;
                                        }
                                        else if (mapa[i,j] == 'I')
                                        {
                                            mapa[i,j] = 'P';
                                            for (i = 0; i < quantidadeJogadores; i++)
                                            {
                                                if (ativar == idJogador[i])
                                                {
                                                    pontuacaoJogador[i] += 10;
                                                }
                                            }
                                            i = 10;
                                            j = 10;
                                        }
                                        else if (mapa[i,j] == 'X')
                                        {
                                            i--;
                                            mapa[i,j] = 'P';
                                            i = 10;
                                            j = 10;
                                        }
                                    }
                                }
                                if (tecla == 'A' || tecla == 'a')
                                {
                                    if (j == 0)
                                    {
                                        mapa[i,j] = 'P';
                                    }
                                    if (j > 0)
                                    {
                                        mapa[i,j] = '.';
                                        j--;
                                        if (mapa[i,j] == '.')
                                        {
                                            mapa[i,j] = 'P';
                                            i = 10;
                                            j = 10;
                                        }
                                        else if (mapa[i,j] == 'E')
                                        {
                                            mapa[i,j] = 'P';
                                            for (i = 0; i < quantidadeJogadores; i++)
                                            {
                                                if (ativar == idJogador[i])
                                                {
                                                    pontuacaoJogador[i] += 20;
                                                }
                                            }
                                            i = 10;
                                            j = 10;
                                        }
                                        else if (mapa[i,j] == 'I')
                                        {
                                            mapa[i,j] = 'P';
                                            for (i = 0; i < quantidadeJogadores; i++)
                                            {
                                                if (ativar == idJogador[i])
                                                {
                                                    pontuacaoJogador[i] += 10;
                                                }
                                            }
                                            i = 10;
                                            j = 10;
                                        }
                                        else if (mapa[i,j] == 'X')
                                        {
                                            j++;
                                            mapa[i,j] = 'P';
                                            i = 10;
                                            j = 10;
                                        }
                                    }
                                }
                                if (tecla == 'D' || tecla == 'd')
                                {
                                    if (j == 9)
                                    {
                                        mapa[i,j] = 'P';
                                    }
                                    if (j < 9)
                                    {
                                        mapa[i,j] = '.';
                                        j++;
                                        if (mapa[i,j] == '.')
                                        {
                                            mapa[i,j] = 'P';
                                            i = 10;
                                            j = 10;
                                        }
                                        else if (mapa[i,j] == 'E')
                                        {
                                            mapa[i,j] = 'P';
                                            for (i = 0; i < quantidadeJogadores; i++)
                                            {
                                                if (ativar == idJogador[i])
                                                {
                                                    pontuacaoJogador[i] += 20;
                                                }
                                            }
                                            i = 10;
                                            j = 10;
                                        }
                                        else if (mapa[i,j] == 'I')
                                        {
                                            mapa[i,j] = 'P';
                                            for (i = 0; i < quantidadeJogadores; i++)
                                            {
                                                if (ativar == idJogador[i])
                                                {
                                                    pontuacaoJogador[i] += 10;
                                                }
                                            }
                                            i = 10;
                                            j = 10;
                                        }
                                        else if (mapa[i,j] == 'X')
                                        {
                                            j--;
                                            mapa[i,j] = 'P';
                                            i = 10;
                                            j = 10;
                                        }
                                    }
                                }
                                if (tecla == 'X')
                                {
                                    i = 10;
                                    j = 10;
                                }
                            }
                        }
                    }
                }
            }
        }
        public static void ExibirRelatorioExploracao(char [,] mapa, int E, bool mostrar, int I, int X, bool [,] pontosVisitadas, double calcular, int [] idJogador, int [] vidaJogador, int [] pontuacaoJogador, string situacaoVida, string situacaoDesempenho, int ativar, int quantidadeJogadores)
        {
            ContarInimigos(mapa, E, mostrar);
            ContarItens(mapa, I, mostrar);
            ContarObstaculos(mapa, X, mostrar);
            CalcularPercentualExplorado(mapa, pontosVisitadas, calcular, mostrar, X);
            AvaliarSituacaoJogador(idJogador, vidaJogador, pontuacaoJogador, situacaoVida, situacaoDesempenho,ativar, quantidadeJogadores, E);
        }
        public static void ContarInimigos(char [,] mapa, int E, bool mostrar)
        {
            if (mostrar == true)
            {
                for (int linha = 0; linha < mapa.GetLength(0); linha++)
            {
                for (int coluna= 0; coluna < mapa.GetLength(1); coluna++)
                {
                    if (mapa[linha,coluna] == 'E')
                    {
                       E++;
                    }
                }
            }
            Console.WriteLine($"Inimigos restantes: {E}");
            }
            else 
            {
              Console.WriteLine("Mapa ainda não foi gerado. Selecione a opção 5 primeiro.");
            }
        }
        public static void ContarItens(char [,] mapa, int I, bool mostrar)
        {
            if (mostrar == true)
            {
                for (int linha = 0; linha < mapa.GetLength(0); linha++)
            {
                for (int coluna= 0; coluna < mapa.GetLength(1); coluna++)
                {
                    if (mapa[linha,coluna] == 'I')
                    {
                       I++;
                    }
                }
            }
            Console.WriteLine($"Itens restantes: {I}");
            }
            else 
            {
              Console.WriteLine("Mapa ainda não foi gerado. Selecione a opção 5 primeiro.");
            }
        }
        public static void ContarObstaculos(char [,] mapa, int X, bool mostrar)
        {
            if (mostrar == true)
            {
                for (int linha = 0; linha < mapa.GetLength(0); linha++)
            {
                for (int coluna= 0; coluna < mapa.GetLength(1); coluna++)
                {
                    if (mapa[linha,coluna] == 'X')
                    {
                       X++;
                    }
                }
            }
            Console.WriteLine($"Obstáculos no mapa: {X}");
            }
            else 
            {
              Console.WriteLine("Mapa ainda não foi gerado. Selecione a opção 5 primeiro.");
            }
        }
        public static void CalcularPercentualExplorado(char [,] mapa, bool [,] pontosVisitadas, double calcular, bool mostrar, int X)
        {
           if (mostrar == true)
           {
               double P = 0;
               for (int i = 0; i < pontosVisitadas.GetLength(0); i++)
               {
                   for (int j = 0; j < pontosVisitadas.GetLength(1); j++)
                   {
                       if (pontosVisitadas[i,j] == true)
                       {
                          P++;
                       }
                   }
               }
               calcular = (P / (100 - X)) * 100;
               Console.WriteLine($"Percentual explorado: {calcular}% / 100%");
           } 
           else 
           {
               Console.WriteLine("Mapa ainda não foi gerado. Selecione a opção 5 primeiro.");
           }
        }
        public static void AvaliarSituacaoJogador(int [] idJogador, int [] vidaJogador, int [] pontuacaoJogador, string situacaoVida, string situacaoDesempenho, int ativar, int quantidadeJogadores, int E)
        {
            if (ativar == 1)
            {
                for (int i = 0; i < quantidadeJogadores; i++)
                {
                   if (ativar == idJogador[i])
                   {
                      if (vidaJogador[i] >= 80)
                      {
                         situacaoVida = "Vida alta";
                      }
                      if (vidaJogador[i] > 40 && vidaJogador[i] <= 79)
                      {
                         situacaoVida = "Vida moderada";
                      }
                      if (vidaJogador[i] < 40)
                      {
                         situacaoVida = "Vida crítica";
                      }
                      if (pontuacaoJogador[i] >= 100 && E <= 2)
                      {
                         situacaoDesempenho = "Exploração excelente";
                      }
                      if (pontuacaoJogador[i] >= 50)
                      {
                         situacaoDesempenho = "Exploração estável";
                      }
                      if (pontuacaoJogador[i] < 50)
                      {
                        situacaoDesempenho = "Exploração em risco";
                      }
                   }
                }
                Console.WriteLine($"Situação da vida: {situacaoVida}");
                Console.WriteLine($"Situação do desempenho: {situacaoDesempenho}");
            }
            else 
            {
                Console.WriteLine("Nenhum jogador foi ativado");
            }
        }
    }
}