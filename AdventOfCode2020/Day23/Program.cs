var input = File.ReadAllText("input.txt").Select(i => int.Parse(i.ToString())).ToList();

var currentItem = input.First();

for (int i = 0; i < 100; i++)
{
	currentItem = Move(input, currentItem);
}

var result = GetResult(input);

Console.WriteLine("1: " + string.Join("", result));

static int Move(List<int> input, int currentItem)
{
	var picked = PickAfter(input, currentItem, 3);
	var target = GetNextTarget(input, currentItem);
	InsertAfter(target, input, picked);
	currentItem = PickNextCurrent(input, currentItem);

	Console.WriteLine();
	Console.WriteLine(currentItem);
	Console.WriteLine(string.Join("", picked));
	Console.WriteLine(string.Join("", input));
	return currentItem;
}

static List<int> PickAfter(List<int> list, int refValue, int itemCount)
{
	var index = list.IndexOf(refValue) + 1;
	var endIndex = index < list.Count - itemCount
		? index + itemCount
		: list.Count;

	var picked = list[index..endIndex];
	list.RemoveRange(index, picked.Count);

	if (picked.Count < itemCount)
	{
		endIndex = itemCount - picked.Count;
		var rest = list[0..endIndex];
		list.RemoveRange(0, endIndex);
		picked.AddRange(rest);
	}

	return picked;
}

static int GetNextTarget(List<int> list, int currentItem)
{
	var target = currentItem - 1;
	while (!list.Contains(target) && target >= 0)
	{
		target--;
	}


	return target > 0 ? target : list.Max();
}

static void InsertAfter(int target, List<int> list, List<int> toInsert)
{
	var index = list.IndexOf(target);
	list.InsertRange(index + 1, toInsert);
}

static int PickNextCurrent(List<int> list, int currentItem)
{
	var index = list.IndexOf(currentItem) + 1;
	return index < list.Count ? list[index] : list[0];
}

static List<int> GetResult(List<int> input)
{
	var refIndex = input.IndexOf(1);
	var startIndex = refIndex + 1;
	var endIndex = refIndex ;
	var result = input[startIndex..];
	result.AddRange(input[..endIndex]);
	return result;
}