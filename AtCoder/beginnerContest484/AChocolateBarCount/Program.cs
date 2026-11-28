var br = Console.ReadLine().Split(" ").ToList();
var b = int.Parse(br[0]);
var r = int.Parse(br[1]);

var result = 900;
result -= b * 30;
result -= r * (30 - b);

Console.WriteLine(result);
