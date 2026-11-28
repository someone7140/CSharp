var n = int.Parse(Console.ReadLine());

var lpListList = new List<List<int>>();
for (var i = 0; i < n; i++)
{
    lpListList.Add(Console.ReadLine().Split(" ").Select(int.Parse).ToList());
}

var lastLevel = lpListList[n - 1][0];

if (lastLevel == 1)
{
    Console.WriteLine(lpListList[n - 1][1]);
    return;
}

var levelDict = new Dictionary<int, long>
{
    [1] = 0L
};
var maxlevel = 1;
long result = -1;

for (var i = 0; i < n; i++)
{
    var l = lpListList[i][0];
    var p = (long)lpListList[i][1];
    if (i == n - 1)
    {
        if (maxlevel < l)
        {
            break;
        }
        else
        {
            long minP = -1;

            foreach (var levelKv in levelDict)
            {
                var tempL = levelKv.Key;
                var tempP = levelKv.Value;

                if (tempL >= l)
                {
                    var tempP2 = tempP + p;
                    if (minP < 0 || minP > tempP2)
                    {
                        minP = tempP2;
                    }
                }
                result = minP;
            }
        }
    }
    else
    {
        if (maxlevel < l)
        {
            continue;
        }

        var zanStage = n - 1 - i;
        var levelDictTemp = new Dictionary<int, long>();
        foreach (var levelKv in levelDict)
        {
            var tempL = levelKv.Key;
            var tempP = levelKv.Value;
            if (tempL + zanStage >= lastLevel)
            {
                // 戦うケース
                if (tempL >= l && tempL < lastLevel)
                {

                    if (!levelDictTemp.ContainsKey(tempL + 1))
                    {
                        levelDictTemp[tempL + 1] = tempP + p;
                    }
                    else
                    {
                        if (levelDictTemp[tempL + 1] > tempP + p)
                        {
                            levelDictTemp[tempL + 1] = tempP + p;
                        }
                    }

                    if (tempL == maxlevel)
                    {
                        maxlevel++;
                    }

                }
                // そのまま登録するケース
                if (!levelDictTemp.ContainsKey(tempL))
                {
                    levelDictTemp[tempL] = tempP;
                }
                else
                {
                    if (levelDictTemp[tempL] > tempP)
                    {
                        levelDictTemp[tempL] = tempP;
                    }
                }
            }
        }
        levelDict = levelDictTemp;
    }
}

Console.WriteLine(result);
