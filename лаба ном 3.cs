Console.WriteLine("Введите конечное число:");
double x = Convert.ToDouble(Console.ReadLine());
double s = 0;
for (double i = 1; i <= x; i++)
{
    s += i;
}
Console.WriteLine(s);
