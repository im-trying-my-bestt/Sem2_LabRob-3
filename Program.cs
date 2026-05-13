using System;
using System.Text;

namespace Практична_робота_3
{
    internal class Program
    {
        static int[][] ChooseInputMethod(bool isjagged)
        {
            int textchoice;
            int[][] arr = null;
            do
            {
                Console.WriteLine("Чудово! Для початку оберіть метод введення масиву:");
                Console.WriteLine("1. Вручну.");
                Console.WriteLine("2. Випадкові значення.");
                textchoice = int.Parse(Console.ReadLine());
                switch (textchoice)
                {
                    case 1:
                        Console.WriteLine("Вводимо значення власноруч");
                        arr = NonRanInput(isjagged);
                        break;
                    case 2:
                        Console.WriteLine("Вводимо випадково згенеровані значення");
                        arr = RanInput(isjagged);
                        break;
                    default:
                        Console.WriteLine("Команда ``{0}'' не розпізнана. Зробіть, будь ласка, вибір із 1, 2.", textchoice);
                        break;
                }
            } while (textchoice != 1 && textchoice != 2);
            return arr;
        }
        static int[][] NonRanInput(bool isjagged)
        {
            int n;
            if (isjagged)
            {
                do
                {
                    Console.WriteLine("Введіть кількість рядків зубчастого масиву");
                    n = int.Parse(Console.ReadLine());
                    if (n <= 0)
                        Console.WriteLine("Кількість рядків не може дорівнювати нулю або бути меншою. Спробуйте ще раз.");
                } while (n <= 0);
            }
            else 
                n = 1;
            int[][] arr = new int[n][];
            Console.WriteLine("Введіть елементи " + (isjagged ? "зубчастого":"одновимірного") +" масиву.");
            for (int i = 0; i < n; i++)
            {
                string[] str = Console.ReadLine().Trim().Split();
                arr[i] = new int[str.Length];
                for (int j = 0; j < str.Length; j++)
                {
                    arr[i][j] = Convert.ToInt32(str[j]);
                }
            }
            return arr;
        }
        static int[][] RanInput(bool isjagged)
        {
            int n;
            Random rndGen = new Random();
            if (isjagged)
            {
                do
                {
                    Console.WriteLine("Введіть кількість рядків");
                    n = int.Parse(Console.ReadLine());
                    if (n <= 0)
                        Console.WriteLine("Кількість рядків не може дорівнювати нулю або бути меншою. Спробуйте знову.");
                } while (n <= 0);
            }
            else n = 1;
            int[][] arr = new int[n][];
            Console.WriteLine("Введіть межі можливої кількості елементів у рядку");
            int[] kilk = {-1,-1};
            do
            {
                kilk = Console.ReadLine().Split().Select(int.Parse).ToArray();

                if (kilk[0] <= 0 || kilk[1] <= 0)
                    Console.WriteLine("Кількість елементів не може дорівнювати нулю бути меншою нуля. Спробуйте знову.");
            } while (kilk[0] <= 0 || kilk[1] <= 0);



            Console.WriteLine("Введіть межі можливих випадкових значень");
            int[] num = Console.ReadLine().Split().Select(int.Parse).ToArray();

            if (kilk[1] < kilk[0])
                (kilk[0], kilk[1]) = (kilk[1], kilk[0]);
            if (num[1] < num[0])
                (num[0], num[1]) = (num[1], num[0]);

            for (int i = 0; i < n; i++)
            {
                int k = rndGen.Next(kilk[0], kilk[1]+1);
                arr[i] = new int[k];
                for (int j = 0; j < k; j++)
                    arr[i][j] = rndGen.Next(num[0], num[1] + 1);
            }

            return arr;
        }
        static void WriteArr(int[][] arr)
        {
            Console.WriteLine("Ваш масив:");
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                {
                    Console.Write($"\t {arr[i][j]}");
                }
                Console.WriteLine("\n");

            }
        }

        static int[][] DoBlock_1(int[][] arr)
        {
            Console.WriteLine("Знищити всі елементи з парними індексами");

            int halves = arr[0].Length - (arr[0].Length / 2);
            int[] arres = new int[halves];
            for (int i = 0; i < halves; i++)
                arres[i] = arr[0][i * 2];
            arr[0]=arres;
            return arr;
        }

        static int[][] DoBlock_2(int[][] arr)
        {
            Console.WriteLine("Додати рядок перед рядком, що містить мінімальний елемент (якщо у різних місцях є кілька елементів\nз однаковим мінімальним значенням, то брати перший з них)");
            int[] min = { 0, 0 };
            for (int i = 0; i < arr.Length; i++)
                for (int j = 0; j < arr[i].Length; j++)
                    if (arr[i][j] < arr[min[0]][min[1]])
                    {
                        min[0] = i;
                        min[1] = j;
                    }

            Array.Resize(ref arr, arr.Length + 1);

            for (int i = arr.Length - 1; i > min[0]; i--)
                arr[i] = arr[i-1];


            arr[min[0]-1] = AddRandomRow();

            return arr;
        }

        static int[] AddRandomRow()
        {
            Console.WriteLine("Введіть кількість елементів у рядку");
            int k;
            do
            {
                k = int.Parse(Console.ReadLine());

                if (k <= 0)
                    Console.WriteLine("Кількість елементів не може дорівнювати нулю бути меншою нуля. Спробуйте знову.");
            } while (k<= 0);


            Console.WriteLine("Введіть межі можливих випадкових значень");
            int[] num = Console.ReadLine().Split().Select(int.Parse).ToArray();
            Random rndGen = new Random();

            if (num[1] < num[0])
                (num[0], num[1]) = (num[1], num[0]);


            int[] rndarr = new int[k];
            for (int j = 0; j < k; j++)
                rndarr[j] = rndGen.Next(num[0], num[1] + 1);

            return rndarr;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int choice;
            do
            {
                Console.WriteLine("===============МЕНЮ===============");
                Console.WriteLine("1. Виконати блок 1 (варіант 6)");
                Console.WriteLine("2. Виконати блок 2 (варіант 13)");
                Console.WriteLine("0. Вихід з програми");

                choice = int.Parse(Console.ReadLine());
                bool isjagged;
                switch (choice)
                {
                    case 1:
                        int[][] arr = ChooseInputMethod(isjagged=false);
                        WriteArr(arr);
                        arr=DoBlock_1(arr);
                        WriteArr(arr);
                        break;
                    case 2:

                        arr = ChooseInputMethod(isjagged = true);
                        WriteArr(arr);
                        arr = DoBlock_2(arr);
                        WriteArr(arr);
                        break;
                    case 0:
                        Console.WriteLine("Зараз завершимо, тільки натисніть будь ласка ще раз Enter");
                        Console.ReadLine();
                        break;
                    default:
                        Console.WriteLine("Команда ``{0}'' не розпізнана. Зробіть, будь ласка, вибір із 1, 2, 0.", choice);
                        break;
                }
            } while (choice != 0);
        }
    }
}
