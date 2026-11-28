var n = int.Parse(Console.ReadLine());
var sList = Console.ReadLine().ToCharArray().Select(c => c.ToString()).ToList();

var abcSet = new HashSet<string>();
var frontIndex = 0;
// 前から
for (frontIndex = 0; frontIndex < n; frontIndex++)
{
    if (!abcSet.Contains(sList[i]))
    {
        abcSet.Add(sList[i]);
    }

    if (abcSet.Count == 3)
    {
        break;
    }
}

if (n - (frontIndex + 1) < 3)
{
    Console.WriteLine(0);
}

// 後ろから
abcSet = [];
var backIndex = 0;
for (backIndex = n - 1; backIndex >= 0; backIndex--)
{
    if (!abcSet.Contains(sList[i]))
    {
        abcSet.Add(sList[i]);
    }

    if (abcSet.Count == 3)
    {
        break;
    }
}

if (backIndex <= frontIndex)
{
    Console.WriteLine(0);
}

var aCount = 0;
var bCount = 0;
var cCount = 0;

var result = 0;