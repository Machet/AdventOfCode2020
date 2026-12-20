using Utils;

var images = File.ReadAllLines("input.txt")
	.SplitByPredicate(string.IsNullOrEmpty)
	.Select(ParseImage)
	.ToList();

var edges = images
	.SelectMany(x => x.GetEdges())
	.ToList();

var edgeVariants = edges
	.Union(edges.Select(e => e.Reverse()))
	.ToList();

var matchingEdges = edgeVariants
	.ToDictionary(e => e, e => edgeVariants.Where(ee => ee.ImageId != e.ImageId && ee.IsFitting(e)).SingleOrDefault());

var cornerImages = matchingEdges
	.Where(e => e.Value == null && !e.Key.IsReversed)
	.GroupBy(me => me.Key.ImageId)
	.Where(g => g.Count() == 2)
	.Select(g => g.Key)
	.ToList();

Console.WriteLine("1: " + cornerImages.Multiply());

var neighbourImages = images.ToDictionary(i => i.Id, i => GetNeighbourImages(i.Id, matchingEdges));
var imagePositions = GetImagePositions(images, cornerImages, neighbourImages);
var originalImage = AssembleImage(images, imagePositions, matchingEdges);
var (flippedImage, monsters) = FindMonsters(originalImage);
var hashesExceptMonsters = originalImage.SelectItems().Count(i => i.Item == '#') - monsters.Count;

Console.WriteLine("2: " + hashesExceptMonsters);

Console.WriteLine();
flippedImage.Print(highlight: monsters);

Image ParseImage(List<string> def)
{
	int id = int.Parse(def[0].Split(' ')[1].TrimEnd(':'));
	var data = def.Skip(1).ToArray().ToCharArray();
	return new Image(id, data);
}

static List<int> GetNeighbourImages(int image, Dictionary<Edge, Edge?> matchingEdges)
{
	return matchingEdges.Where(e => e.Key.ImageId == image)
		.Where(e => e.Value != null)
		.Select(e => e.Value!.ImageId)
		.Distinct()
		.ToList();
}

static int[,] GetImagePositions(List<Image> images, List<int> cornerImages, Dictionary<int, List<int>> neighbourImages)
{
	var size = images.Count;
	var bigImage = new int[size, size];
	var firstImage = cornerImages.First();
	bigImage[0, 0] = firstImage;
	int? foundLength = null;
	var row = 0;
	var column = 1;
	var imagesToProcess = images.Select(i => i.Id).ToHashSet();
	imagesToProcess.Remove(firstImage);
	while (imagesToProcess.Count > 0)
	{
		var leftImage = column == 0 ? default(int?) : bigImage[row, column - 1];
		var topImage = row == 0 ? default(int?) : bigImage[row - 1, column];
		var fitting = GetFittingImage(leftImage, topImage, imagesToProcess, neighbourImages);
		if (fitting != 0)
		{
			bigImage[row, column] = fitting;
			column++;
			imagesToProcess.Remove(fitting);
		}

		var isCorner = neighbourImages[fitting].Count == 2;
		if (fitting == 0 || column == foundLength || (isCorner && row == 0))
		{
			foundLength ??= isCorner ? column : null;
			row++;
			column = 0;
		}
	}

	return bigImage.Shrink(row, foundLength!.Value);
}

static int GetFittingImage(int? image1, int? image2, HashSet<int> availableImages, Dictionary<int, List<int>> neighbourImages)
{
	var neighbours1 = image1 != null && image1 > 0 ? neighbourImages[image1.Value] : null;
	var neighbours2 = image2 != null && image2 > 0 ? neighbourImages[image2.Value] : null;
	return image1 == null || image2 == null
		? (neighbours1 ?? neighbours2 ?? []).Where(availableImages.Contains).FirstOrDefault(i => neighbourImages[i].Count < 4)
		: neighbours1!.Intersect(neighbours2!).Where(availableImages.Contains).SingleOrDefault();
}

static char[,] AssembleImage(List<Image> images, int[,] imagePositions, Dictionary<Edge, Edge?> matchingEdges)
{
	var imageW = images.First().Width - 2;
	var imageH = images.First().Height - 2;
	var imagesWCount = imagePositions.GetLength(1);
	var imagesHCount = imagePositions.GetLength(0);
	var output = new char[imageW * imagesWCount, imageH * imagesHCount];
	output.FillWith(' ');
	foreach (var (imagePos, imageId) in imagePositions.SelectItems())
	{
		var topEdge = GetEdge(imageId, imagePositions.GetNorthOf(imagePos)?.Item, matchingEdges);
		var leftEdge = GetEdge(imageId, imagePositions.GetWestOf(imagePos)?.Item, matchingEdges);
		var rightEdge = GetEdge(imageId, imagePositions.GetEastOf(imagePos)?.Item, matchingEdges);
		var bottomEdge = GetEdge(imageId, imagePositions.GetSouthOf(imagePos)?.Item, matchingEdges);
		var image = GetOrientedImage(images.First(i => i.Id == imageId), topEdge, leftEdge, rightEdge, bottomEdge);
		var translate = new Vector(imagePos.X * imageH, imagePos.Y * imageW);
		var toSet = image.GetContents()
			.Select(i => new ArrayItem<char>(i.Point + translate, i.Item));
		output.SetItems(toSet);
	}

	return output;
}

static Edge? GetEdge(int? image1Id, int? image2Id, Dictionary<Edge, Edge?> matchingEdges)
{
	return matchingEdges
		.Where(e => e.Key.ImageId == image1Id && (e.Value?.ImageId ?? 0) == image2Id)
		.Select(e => e.Key).FirstOrDefault();
}


static Image GetOrientedImage(Image image, Edge? topEdge, Edge? leftEdge, Edge? rightEdge, Edge? bottomEdge)
{
	for (int r = 0; r < 4; r++)
	{
		if (IsImageOriented(image, topEdge, leftEdge, rightEdge, bottomEdge)) return image;
		image = image.RotateRight();
	}

	image = image.FlipHorizontal();
	return GetOrientedImage(image, topEdge, leftEdge, rightEdge, bottomEdge);
}

static bool IsImageOriented(Image image, Edge? topEdge, Edge? leftEdge, Edge? rightEdge, Edge? bottomEdge)
{
	return (topEdge == null || image.TopEdge.IsMatching(topEdge))
		&& (leftEdge == null || image.LeftEdge.IsMatching(leftEdge))
		&& (rightEdge == null || image.RightEdge.IsMatching(rightEdge))
		&& (bottomEdge == null || image.BottomEdge.IsMatching(bottomEdge));
}

static (char[,] flippedImage, HashSet<Point> monsters) FindMonsters(char[,] image)
{
	for (int r = 0; r < 4; r++)
	{
		var monsters = FindMonstersInImage(image);
		if (monsters.Count > 0) return (image, monsters);
		image = image.RotateRight();
	}

	image = image.FlipHorizontal();
	return FindMonsters(image);
}

static HashSet<Point> FindMonstersInImage(char[,] image)
{
	var monsterW = 19;
	var monsterH = 2;
	var points = image.SelectItems().Where(i => i.Item == '#').Select(i => i.Point).ToHashSet();
	var monsterCount = new HashSet<Point>();
	for (int i = 0; i < image.GetLength(0) - monsterH; i++)
	{
		for (int j = 0; j < image.GetLength(1) - monsterW; j++)
		{
			if (GetSeaMonsterAt(i, j).All(points.Contains))
			{
				monsterCount.AddRange(GetSeaMonsterAt(i, j));
			}
		}
	}

	return monsterCount;
}

static IEnumerable<Point> GetSeaMonsterAt(int x, int y)
{
	var pos = new Point(x, y);
	yield return pos + new Vector(1, 0);
	yield return pos + new Vector(2, 1);
	yield return pos + new Vector(2, 4);
	yield return pos + new Vector(1, 5);
	yield return pos + new Vector(1, 6);
	yield return pos + new Vector(2, 7);
	yield return pos + new Vector(2, 10);
	yield return pos + new Vector(1, 11);
	yield return pos + new Vector(1, 12);
	yield return pos + new Vector(2, 13);
	yield return pos + new Vector(2, 16);
	yield return pos + new Vector(1, 17);
	yield return pos + new Vector(1, 18);
	yield return pos + new Vector(1, 19);
	yield return pos + new Vector(0, 18);
}

record Image(int Id, char[,] Data)
{
	public Edge TopEdge = new Edge(Id, new string(Data.GetRow(0).ToArray()));
	public Edge BottomEdge = new Edge(Id, new string(Data.GetRow(Data.GetLength(0) - 1).Reverse().ToArray()));
	public Edge LeftEdge = new Edge(Id, new string(Data.GetColumn(0).Reverse().ToArray()));
	public Edge RightEdge = new Edge(Id, new string(Data.GetColumn(Data.GetLength(1) - 1).ToArray()));

	public int Height => Data.GetLength(0);
	public int Width => Data.GetLength(1);

	internal bool HasMatchingEdge(Edge edge)
		=> GetMatchingEdge(edge) != null;

	internal Edge? GetMatchingEdge(Edge edge)
		=> GetEdges().Union(GetEdges().Select(e => e.Reverse())).FirstOrDefault(e => e.IsFitting(edge));

	public IEnumerable<Edge> GetEdges()
	{
		yield return TopEdge;
		yield return BottomEdge;
		yield return LeftEdge;
		yield return RightEdge;
	}

	internal Edge GetEdge(string edgePos)
	{
		return edgePos switch
		{
			"l" => LeftEdge,
			"r" => RightEdge,
			"t" => TopEdge,
			"b" => BottomEdge,
			_ => throw new ArgumentException()
		};
	}

	internal Edge GetOppositeEdge(string edgePos)
	{
		return edgePos switch
		{
			"r" => LeftEdge,
			"l" => RightEdge,
			"b" => TopEdge,
			"t" => BottomEdge,
			_ => throw new ArgumentException()
		};
	}

	public Image FlipHorizontal() => new Image(Id, Data.FlipHorizontal());

	internal Image RotateRight() => new Image(Id, Data.RotateRight());

	internal IEnumerable<ArrayItem<char>> GetContents()
	{
		var height = Height;
		var width = Width;
		var translate = new Vector(-1, -1);
		return Data.SelectItems()
			.Where(i => i.Point.X != 0 && i.Point.Y != 0 && i.Point.X != height - 1 && i.Point.Y != width - 1)
			.Select(i => new ArrayItem<char>(i.Point + translate, i.Item));

	}
}

record Edge(int ImageId, string Value, bool IsReversed = false)
{
	public bool IsFitting(Edge edge) => Value == edge.Value;
	public bool IsMatching(Edge edge) => Value == edge.Value || Value.ReverseString() == edge.Value;
	public Edge Reverse() => new Edge(ImageId, Value.ReverseString(), true);
}