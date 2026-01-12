//Task1
// int EvenCount(int n)
// {
//     if (n == 0) return 0;
//     int b = n % 10;
//     return (b % 2 == 0 && b != 0) ? 1 + EvenCount(n / 10) : EvenCount(n / 10);
// }
// int OddCount(int n)
// {
//     if (n == 0) return 0;
//     int b = n % 10;
//     return (b % 2 != 0) ? 1 + OddCount(n / 10) : OddCount(n / 10);
// }
// int ZeroCount(int n)
// {
//     if (n == 0) return 0;
//     int b = n % 10;
//     return (b == 0) ? 1 + ZeroCount(n / 10) : ZeroCount(n / 10);
// }
// int DigitCount(int n)
// {
//     if (n == 0) return 0;
//     int b = n % 10;
//     return 1 + DigitCount(n / 10);
// }
// int MinCount(int n)
// {
//     if (n == 0) return 0;
//     int b = n % 10;
//     int min = MinCount(n / 10);
//     return (b < min) ? b : min;
// }
// int MaxCount(int n)
// {
//     if (n == 0) return 0;
//     int b = n % 10;
//     int Max = MaxCount(n / 10);
//     return (b > Max) ? b : Max;
// }
// int SumDigit(int n)
// {
//     if (n == 0) return 0;
//     return (n % 10) + SumDigit(n / 10);
// }
// int n = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine($"Even : {EvenCount(n)}");
// Console.WriteLine($"Odd : {OddCount(n)}");
// Console.WriteLine($"Zeros : {ZeroCount(n)}");
// Console.WriteLine($"Digit : {DigitCount(n)}");
// Console.WriteLine($"Min : {MinCount(n)}");
// Console.WriteLine($"Max : {MaxCount(n)}");
// Console.WriteLine($"Sum of Digits: {SumDigit(n)}");

//Task2
// char CheckGrade(int grade)
// {
//     if (grade >= 90 && grade <= 100) return 'A';
//     if (grade >= 80 && grade <= 89) return 'B';
//     if (grade >= 70 && grade <= 79) return 'C';
//     if (grade >= 60 && grade <= 69) return 'D';
//     if (grade >= 0 && grade <= 59) return 'F';
//     return ' ';
// }
// int Ball=Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(CheckGrade(Ball));

//Task3
// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// int neg = 0, pos = 0, zero = 0, even = 0, odd = 0, max = int.MinValue, min = int.MaxValue, sum = 0;

// for (int i = 0; i < n; i++)
// {
//     if (arr[i] < 0) neg++;
//     if (arr[i] > 0) pos++;
//     if (arr[i] == 0) zero++;
//     if (arr[i] % 2 == 0) even++;
//     if (arr[i] % 2 != 0) odd++;
//     if (arr[i] > max) max = arr[i];
//     if (arr[i] < min) min = arr[i];
//     sum += arr[i];
// }

// Console.WriteLine($"Negative : {neg}");
// Console.WriteLine($"Positive : {pos}");
// Console.WriteLine($"Zeros : {zero}");
// Console.WriteLine($"Even : {even}");
// Console.WriteLine($"Odd : {odd}");
// Console.WriteLine($"Min : {min}");
// Console.WriteLine($"Max : {max}");
// Console.WriteLine($"Sum of Digits: {sum}");

//Task4
// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < n; i++)
// {
//     if(i%2==0) Console.Write(arr[i]+" ");
// }

//Task5
// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// int cnt=0;
// for (int i = 0; i < n-1; i++)
// {
//     if(arr[i]<arr[i+1]) cnt++;
// }
// System.Console.WriteLine(cnt);


//Task6
// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];
// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < n-1; i++)
// {
//     for (int j = i+1; j < n; j++)
//     {
//         if(arr[i]==arr[j]) Console.Write(arr[i]+" ");
//     }
// }

//Task7
// Console.Write("From = ");
// int F=Convert.ToInt32(Console.ReadLine());
// Console.Write("To = ");
// int T=Convert.ToInt32(Console.ReadLine());
// for (int i=1; i<=10; i++)
// {
//     Console.Write("-");
// }
// System.Console.WriteLine();
// for (int i=1; i<=10; i++)
// {
//     Console.WriteLine($"{F}x{i}= {F*i}");
// }
// for (int i=1; i<=10; i++)
// {
//     Console.Write("-");
// }
// System.Console.WriteLine();
// for (int i=1; i<=10; i++)
// {
//     Console.WriteLine($"{T}x{i}= {T*i}");
// }

//Task8
// Console.Write("The first number is: ");
// int n1=Convert.ToInt32(Console.ReadLine());
// Console.Write("The operation is: ");
// char a=Convert.ToChar(Console.ReadLine());
// Console.Write("The first number is: ");
// int n2=Convert.ToInt32(Console.ReadLine());
// if(a=='+') Console.WriteLine($"{n1} + {n2} = {n1+n2}");
// if(a=='-') Console.WriteLine($"{n1} - {n2} = {n1-n2}");
// if(a=='*') Console.WriteLine($"{n1} * {n2} = {n1*n2}");
// if(a=='/') Console.WriteLine($"{n1} / {n2} = {n1/n2}");


//Task9
// Console.Write("Input the base value : ");
// int a=Convert.ToInt32(Console.ReadLine());
// Console.Write("Input the exponent : ");
// int b=Convert.ToInt32(Console.ReadLine());
// int Zarb(int a, int b)
// {
//     if(b==0) return 1;
//     return a*Zarb(a,b-1);
// }
// Console.WriteLine($"The value of {a} to the power of {b} is : {Zarb(a,b)}");

//Task10
// int Fibonachi(int a)
// {
//     if (a==0) return 0;
//     if (a==1) return 1;
//     return Fibonachi(a - 1) + Fibonachi(a - 2);
// }
// Console.Write("Input number of terms for the Fibonacci series : ");
// int a=Convert.ToInt32(Console.ReadLine());
// Console.Write($"The Fibonacci series of {a} terms is : ");
// for(int i=0; i<a; i++)
// {
//     Console.Write(Fibonachi(i)+" ");
// }