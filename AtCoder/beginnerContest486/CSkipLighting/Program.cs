var nk = Console.ReadLine().Split(" ").Select(int.Parse).ToList();
var n = nk[0];
var k = nk[1];

var sList = Console.ReadLine().ToCharArray().Select(c => c.ToString()).ToList();
var tempArray = new string[n];

var result = 0;
for (var i = 0; i < n; i++)
{
    if (sList[i] == "o" && tempArray[i] != "o")
    {
        tempArray[i] = "o";
        for (var j = i + k; j < n; j += k)
        {
            if (sList[j] == "o" && tempArray[j] != "o")
            {
                tempArray[j] = "o";
            }
            else
            {
                break;
            }
        }
        result++;
    }
}

Console.WriteLine(result);
