// ex1
// Console.WriteLine("Digite um numero");

// int R = int.Parse(Console.ReadLine());

// for (int i = 0; i < R; i++)
// {
//     int w = 0;
//     while (w < i)
//     {
//         Console.Write("#");
//         w++;
//     }
//     Console.WriteLine("#");
// }


// ex2
// Console.WriteLine("Digite um numero de 1 a 8");

// int R = int.Parse(Console.ReadLine());
// int S = R;
// for (int i = 0; i < R; i++)
// {
//     int w = -1;
//     int j = -1;
//     for (int e = 0; e < S; e++)
//     {
//         Console.ForegroundColor = ConsoleColor.Blue;
//         Console.Write(" ");
//         Console.ForegroundColor = ConsoleColor.Black;

//     }

//     while (w < i)
//     {

//         Console.Write("#");
//         w++;
//         if (w == i)
//         {
//             for (int l = 0; l < 4; l++)
//             {
//                 Console.ForegroundColor = ConsoleColor.Blue;
//                 Console.Write(" ");
//                 Console.ForegroundColor = ConsoleColor.Black;
//             }
//             while (j < i)
//             {

//                 Console.Write("#");
//                 j++;
//             }
//             Console.WriteLine("");

//         }
//     }
//     S--;
// }


// ex3
// moedas : 0.25 0.10 0.5 0.1
// Console.WriteLine("digite um valor");
// decimal v = decimal.Parse(Console.ReadLine());
// decimal n = v;
// int m = 0;
// while (n != 0)
// {
//     if (n >= 0.25M)
//     {
//         n -= 0.25M;
//         Console.WriteLine("+0.25");
//         m++;
//     }
//     else if (n >= 0.10M)
//     {
//         n -= 0.10M;
//         Console.WriteLine("+0.10");
//         m++;
//     }
//     else if (n >= 0.05M)
//     {
//         n -= 0.05M;
//         Console.WriteLine("+0.05");
//         m++;
//     }
//     else if (n >= 0.01M)
//     {
//         n -= 0.01M;
//         Console.WriteLine("+0.01");
//         m++;
//     }

// }
// Console.WriteLine($"acabo!! usaro {m} moedas");





