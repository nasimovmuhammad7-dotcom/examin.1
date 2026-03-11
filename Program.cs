// Task 1
// int n = Convert.ToInt32(Console.ReadLine());
// int [ ] num = new int [n];

// for (int i = 0; i < n; i++)
// {
//     num [i] = Convert.ToInt32(Console.ReadLine());
// }
// int cnt = 0;
// for (int i = 0; i < n; i++)
// {
//     if (num[i] % 2 == 0)
//     {
//         cnt ++;
//     }
// }
// System.Console.WriteLine();
// System.Console.WriteLine(cnt);

//Task 2
// int n = Convert.ToInt32(Console.ReadLine());
// int [] num = new int [n];

// for (int i = 0; i < n; i++)
// {
//     num [i] = Convert.ToInt32(Console.ReadLine());
// }
// int max = 0;
// for (int i = 0; i < n; i++)
// {
//     if (num [i] > max)
//     {
//         num [i] = max;
//     }
// }
// System.Console.WriteLine(max);

// Task 6
// int FindMax(int a, int b, int c)
// {
//     if (a >= b && a >= c)
//     {
//         return a;
//     }
//     else if (b >= a && b >= c)
//     {
//         return b;
//     }
//     else
//     {
//         return c;
//     }
// }
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int c = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine(FindMax(a, b, c));

// Task 5

// bool IsPrime(int number)
// {
//     if ()
//     {
//         return 'Prime';
//     }
//     else
//     {
//         return 'false';
//     }
// }
// int number = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(IsPrime(number));

// Task 7
// int CountPositive(int[] numbers)
// {
//     if (numbers > 0)
//     {
//         cnt++;
//     }
// }

// int cnt = 0;
// int[] numbers = { -1, 2, -3, 4, 6 };

// int result = CountPositive(numbers);

// Console.WriteLine(result);
// Task 9
// int Sum(int n)
// {
//     if (n <= 0)
//     {
//         return 0;
//     }
//     else
//     {
//        return n + Sum(n - 1);
//     }
// }
// int n = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(Sum(n));

// Task 10
 int CountDigits(int number)
{
    if (number < 10)
    {
        return 1;
   
    return 1 + CountDigits(number / 10);

    int n = Convert.ToInt32(Console.ReadLine(
    Console.WriteLine(CountDigits(n));