var n = int.Parse(Console.ReadLine());
var sList = Console.ReadLine().ToCharArray().Select(c => c.ToString()).ToList();

var resultList = new List<string>();
foreach (var s in sList)
{
    if (s == "A")
    {
        resultList.Add("Alpha");
    }
    else if (s == "B")
    {
        resultList.Add("Bravo");
    }
    else
    {
        resultList.Add("Charlie");
    }

}

Console.WriteLine(string.Join(" ", resultList));
