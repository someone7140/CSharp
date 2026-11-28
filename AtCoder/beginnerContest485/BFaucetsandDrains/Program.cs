var nm = Console.ReadLine().Split(" ").ToList();
var n = int.Parse(nm[0]);
var m = int.Parse(nm[1]);

var sListList = new List<List<string>>();

for (var i = 0; i < n; i++)
{
    var sList = Console.ReadLine().ToCharArray().Select(c => c.ToString()).ToList();
    sListList.Add(sList);
}

var result1 = "";
var result2 = 0;

for (var i = 0; i < m; i++)
{
    for (var j = 0; j < m; j++)
    {
        if (sListList[i][j] == "x")
        {
            if (j == m - 1)
            {
                result1 = "Drain";
                result2 = j + 1;
            }
            else if (sListList[i][j + 1] == "x")
            {
                result1 = "Faucet";
                result2 = i + 1;
            }
            else
            {
                result1 = "Drain";
                result2 = j + 1;
            }

            break;
        }
    }

    if (result1 != "")
    {
        break;
    }
}

Console.WriteLine(result1 + " " + result2.ToString());
