using System;

namespace HTML
{
    public static class Menu
    {
        public static void Show()
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.Black;
            Desenhar();

            short opcao = short.Parse(Console.ReadLine()!);
            ManipularMenu(opcao);
        }
        public static void Desenhar()
        {
            Console.Write("+");
            for(int i = 0; i<=30; i++)
            {
                Console.Write("-");
            }
            Console.Write("+");
            Console.Write("\n");
            for(int j = 0; j<=10; j++)
            {
                Console.Write("|");
                for(int k = 0; k<=30; k++)
                {
                    Console.Write(" ");
                }
                Console.Write("|");
                Console.Write("\n");
            }
            Console.Write("+");
            for (int i = 0; i <= 30; i++)
            {
                Console.Write("-");
            }
            Console.Write("+");
            Console.Write("\n");
            EscreverOpcoes();
        }
        public static void EscreverOpcoes()
        {
            Console.SetCursorPosition (3, 2);
            Console.WriteLine("Editor HTML");
            Console.SetCursorPosition (3, 3);
            Console.WriteLine("============");
            Console.SetCursorPosition (2, 4);
            Console.WriteLine("Selecione uma opção abaixo:");
            Console.SetCursorPosition (3, 6);
            Console.WriteLine("1 - Novo arquivo");
            Console.SetCursorPosition (3, 7);
            Console.WriteLine("2 - Abrir arquivo");
            Console.SetCursorPosition (3, 9);
            Console.WriteLine("0 - Sair");
            Console.SetCursorPosition(3, 10);
            Console.Write("Opção:");

        }
        public static void ManipularMenu(short opcao)
        {
            switch(opcao)
            {
                case 1: Editor.Show(); break;
                case 2: Console.WriteLine("Visualizar"); break;
                case 0:
                    {
                        Console.Clear();
                        Environment.Exit(0);
                        break;
                    }
                default: Show(); break;
            }
        }
    }
}  