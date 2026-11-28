var n = int.Parse(Console.ReadLine());
var aList = Console.ReadLine().Split(" ").Select(int.Parse).ToList();

var aDict = new Dictionary<int, int>();
var sumDictCount = n;
var result = 0L;

for (var i = 0; i < n; i++)
{
    var a = aList[i];

    if (aDict.TryGetValue(a, out var countVal))
    {
        aDict[a] = countVal + 1;
    }
    else
    {
        aDict[a] = 1;
    }
}

for (var i = 0; i < n; i++)
{
    var a = aList[i];
    result += sumDictCount - aDict[a];
    aDict[a] = aDict[a] - 1;
    sumDictCount--;
}

Console.WriteLine(result + 1);
