
Console.Write("Введите k: ");
double k = Convert.ToDouble(Console.ReadLine());

double r;
r = k / 10;
double w = Math.Round(r, 0);
double o;
o = k % 10;
double q = Math.Round(o, 0);
double c22;
c22 = k % 2;

/*double i;
i = Math.Round(c22, 0);

double z;
z = k - 1 + d - 1;
double p = z % 7;
double q = p + 1;
double u;
u = Math.Round(q, 0);
/*double y;
y = z + p;
/*double c222 = b - 1;
double c6;
c6 = t % 10;
double c9 = Math.Round(c6, 0);*/

if (c22 == 0)
{
    Console.WriteLine($"Десятки: {w}.");
}
else if (c22 > 0)
{
    Console.WriteLine($"Единицы: {q}.");
}
else
{
    Console.WriteLine($".");
}