using Utils;

var input = File.ReadAllLines("input.txt")
	.Select(i => GetDirections(i).ToList())
	.ToList();

var blackTiles = input
	.Select(x => x.Aggregate(new HexPoint(0, 0), (point, dir) => point.GetInDirection(dir)))
	.GroupBy(x => x)
	.Where(g => g.Count() % 2 == 1)
	.Select(g => g.Key)
	.ToHashSet();

Console.WriteLine("1: " + blackTiles.Count);

for (int i = 0; i < 100; i++)
{
	blackTiles = FlipTiles(blackTiles);
}

Console.WriteLine("2: " + blackTiles.Count);

IEnumerable<HexDirection> GetDirections(string dirString)
{
	for (int i = 0; i < dirString.Length; i++)
	{
		var val = dirString[i];
		if (val == 's' || val == 'n')
		{
			i += 1;
			yield return HexDirection.Parse(val.ToString() + dirString[i]);
		}
		else
		{
			yield return HexDirection.Parse(val.ToString());
		}
	}
}

static HashSet<HexPoint> FlipTiles(HashSet<HexPoint> blackTiles)
{
	var whitesToCheck = new HashSet<HexPoint>();
	var newBlackTiles = new HashSet<HexPoint>();
	foreach (var tile in blackTiles)
	{
		var whiteNeighbours = tile.GetNeighbours().Where(t => !blackTiles.Contains(t)).ToList();
		whitesToCheck.AddRange(whiteNeighbours);
		var blackNeighboursCount = 6 - whiteNeighbours.Count;
		if (blackNeighboursCount == 1 || blackNeighboursCount == 2)
		{
			newBlackTiles.Add(tile);
		}
	}

	foreach (var tile in whitesToCheck)
	{
		var blackNeighboursCount = tile.GetNeighbours().Count(blackTiles.Contains);
		if (blackNeighboursCount == 2)
		{
			newBlackTiles.Add(tile);
		}
	}

	return newBlackTiles;
}
