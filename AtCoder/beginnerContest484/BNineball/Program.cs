var k = int.Parse(Console.ReadLine());
var aList = Console.ReadLine().Split(" ").Select(int.Parse).ToList();

aList.Sort();

if (aList[k - 1] != 9)
{
    Console.WriteLine(-1);
}
else
{
    Console.WriteLine(aList[0]);
}
