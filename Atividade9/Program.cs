int n = int.Parse(Console.ReadLine());
int c = 0;
int r = 0;
int s = 0;
int quantidade = 0;
int total = 0;
string cobaia;

for  (int i = 0; i < n; i++)
{
    quantidade = int.Parse(Console.ReadLine());
    cobaia = Console.ReadLine();
    if (quantidade <= 15 && cobaia == "C")
    {
        c += quantidade;
        total += quantidade;
    }
    else if (quantidade <= 15 && cobaia == "R")
    {
        r += quantidade;
        total += quantidade;
    }
    else if (quantidade <= 15 && cobaia == "S")
    {
        s += quantidade;
        total += quantidade;
    }
}
Console.WriteLine($"Total: {total} cobaias");
Console.WriteLine($"Total de coelhos: {c}");
Console.WriteLine($"Total de ratos: {r}");
Console.WriteLine($"Total de sapos: {s}");
Console.WriteLine($"Percentual de coelhos: {(double)c / total * 100:F2} %");
Console.WriteLine($"Percentual de ratos: {(double)r / total * 100:F2} %");
Console.WriteLine($"Percentual de sapos: {(double)s / total * 100:F2} %");