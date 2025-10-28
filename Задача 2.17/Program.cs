
Console.Write("Введите длину нижнего основания: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите длину верхнего основания: ");
double y = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите длину высоты: ");
double p = Convert.ToDouble(Console.ReadLine());

double a1;
a1 = (x - y)/2;
double b;
b = Math.Pow(a1, 2) + Math.Pow(p, 2);
double v;
v = Math.Sqrt(b);
double d;
d = x + y + v + v;

Console.WriteLine($"Периметр равнобедренной трапеции равен {d}");