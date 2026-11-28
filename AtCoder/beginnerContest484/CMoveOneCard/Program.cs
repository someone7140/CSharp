var n = int.Parse(Console.ReadLine());
var aList = Console.ReadLine().Split(" ").Select(int.Parse).ToList();
var bList = Console.ReadLine().Split(" ").Select(int.Parse).ToList();

var result = "Yes";
var bIndex = 0;
var bTotalIndex = bList.Count;
var extract = -1;

// aが先行するケース
for (var i = 0; i < n; i++)
{
    var a = aList[i];

    if (bIndex == n)
    {
        if (extract != a)
        {
            result = "No";
        }
        break;
    }

    if (a != bList[bIndex])
    {
        // まだパターンが決まってない場合
        if (extract == -1)
        {
            extract = bList[bIndex];
            bIndex++;
            if (bIndex == n)
            {
                result = "No";
                break;
            }
            if (a != bList[bIndex])
            {
                result = "No";
                break;
            }
        }
        else
        {
            if (extract != a)
            {
                result = "No";
                break;
            }
            continue;
        }
    }

    bIndex++;
}

if (result == "Yes")
{
    Console.WriteLine(result);
    return;
}

result = "Yes";
bIndex = 0;
extract = -1;

// bが先行するケース
for (var i = 0; i < n; i++)
{
    var a = aList[i];

    if (bIndex == n)
    {
        if (extract != a)
        {
            result = "No";
        }
        break;
    }

    if (a != bList[bIndex])
    {
        // まだパターンが決まってない場合
        if (extract == -1)
        {
            if (i != n - 1)
            {
                if (aList[i + 1] == bList[bIndex])
                {
                    extract = aList[i];
                    i++;
                }
                else
                {
                    result = "No";
                    break;
                }
            }
            else
            {
                result = "No";
                break;
            }
        }
        else
        {
            if (extract != bList[bIndex])
            {
                result = "No";
                break;
            }
            else
            {
                bIndex++;
            }
        }
    }

    if (i == n - 1)
    {
        if (bIndex < n - 1 && extract != bList[bIndex + 1])
        {
            result = "No";
            break;
        }
    }

    bIndex++;
}

Console.WriteLine(result);