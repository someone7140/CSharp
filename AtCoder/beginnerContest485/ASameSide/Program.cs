var ab = Console.ReadLine().Split(" ").ToList();
var a = int.Parse(ab[0]);
var b = int.Parse(ab[1]);

if (a < 0 && b < 0)
{
    Console.WriteLine("Yes");
}
else if (a > 0 && b > 0)
{
    Console.WriteLine("Yes");
}
else
{
    Console.WriteLine("No");
}
