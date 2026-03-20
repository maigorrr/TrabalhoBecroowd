int n = int.Parse(Console.ReadLine());

for  (int i = 0; i < n; i++)
{
    double x = double.Parse(Console.ReadLine());
    double y = double.Parse(Console.ReadLine());
    double z = double.Parse(Console.ReadLine());
    Console.WriteLine($"MEDIA = {((x * 2) + (y * 3) + (z * 5)) / 10:F1}");
}