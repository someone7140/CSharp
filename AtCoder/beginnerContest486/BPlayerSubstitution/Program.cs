var nm = Console.ReadLine().Split(" ").Select(int.Parse).ToList();
var n = nm[0];
var m = nm[1];

var aSet = Console.ReadLine().Split(" ").Select(int.Parse).ToHashSet();

for (var i = 0; i < m; i++)
{
    var xy = Console.ReadLine().Split(" ").Select(int.Parse).ToList();
    var x = xy[0];
    var y = xy[1];

    aSet.Remove(x);
    aSet.Add(y);
}

var aList = aSet.ToList();
aList.Sort();

var resultList = new List<string>();
foreach (var a in aList)
{
    resultList.Add(a.ToString());
}

Console.WriteLine(string.Join(" ", resultList));
