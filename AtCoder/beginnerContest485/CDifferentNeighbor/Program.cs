var n = int.Parse(Console.ReadLine());
var cList = Console.ReadLine().Split(" ").Select(int.Parse).ToList();

var before = -1;
var valueCountList = new List<ValueCount>();
var valueCountListIndex = -1;

foreach (var c in cList)
{
    if (before != c)
    {
        valueCountListIndex += 1;
        valueCountList.Add(new ValueCount
        {
            Value = c,
            Count = 1
        });
    }
    else
    {
        valueCountList[valueCountListIndex] = new ValueCount
        {
            Value = c,
            Count = valueCountList[valueCountListIndex].Count + 1
        };
    }
    before = c;
}

var resultList = new List<string>();
var valueCountMax = valueCountList.Count;

for (var i = 0; i < valueCountMax; i++)
{
    var valueCount = valueCountList[i].Count;
    if (i == valueCountMax - 1)
    {
        for (var j = 1; j <= valueCount; j++)
        {
            resultList.Add(j.ToString());
        }

    }
    else if (i == 0 || valueCount == 1)
    {
        for (var j = valueCount; j >= 1; j--)
        {
            resultList.Add(j.ToString());
        }
    }
    else
    {
        var valueCountHalf = valueCount / 2;
        for (var j = 1; j <= valueCountHalf; j++)
        {
            resultList.Add(j.ToString());
        }

        if (valueCount % 2 == 1)
        {
            valueCountHalf += 1;
        }

        for (var j = valueCountHalf; j >= 1; j--)
        {
            resultList.Add(j.ToString());
        }

    }
}

Console.WriteLine(string.Join(" ", resultList));

class ValueCount
{
    public required int Value { get; set; }
    public required int Count { get; set; }
}
