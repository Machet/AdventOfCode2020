var items = File.ReadAllText("input.txt").Select(i => int.Parse(i.ToString())).ToList();

var input1 = new LinkedList<int>(items);
MoveXTimes(input1, 100);
var result = GetResult1(input1);
Console.WriteLine("1: " + string.Join("", result));

var input2 = new LinkedList<int>(items);
FillValuesTo(input2, 1000000);
MoveXTimes(input2, 10000000);
var result2 = GetResult2(input2);
Console.WriteLine("2: " + (result2.item1 * result2.item2));

static void MoveXTimes(LinkedList<int> input, int count)
{
	var currentItem = input.First!;
	var itemMap = GetNodes(input).ToDictionary(i => i.Value, i => i);
	var maxValue = input.Max();

	for (int i = 0; i < count; i++)
	{
		currentItem = Move(input, currentItem, itemMap, maxValue);
	}
}

static LinkedListNode<int> Move(LinkedList<int> list, LinkedListNode<int> current, Dictionary<int, LinkedListNode<int>> itemMap, int maxValue)
{
	var picked = PickAfter(list, current, 3);
	var target = GetNextTarget(current, picked, itemMap, maxValue);
	InsertAfter(target, list, picked);
	return current.Next ?? list.First!;
}

static List<LinkedListNode<int>> PickAfter(LinkedList<int> list, LinkedListNode<int> current, int itemCount)
{
	var picked = new List<LinkedListNode<int>>();
	current = current.Next ?? list.First!;
	for (int i = 0; i < itemCount; i++)
	{
		var next = current.Next ?? list.First!;
		list.Remove(current);
		picked.Add(current);
		current = next;
	}

	return picked;
}

static LinkedListNode<int> GetNextTarget(LinkedListNode<int> current, List<LinkedListNode<int>> pickedItems, Dictionary<int, LinkedListNode<int>> itemMap, int maxValue)
{
	var target = current.Value > 1 ? current.Value - 1 : maxValue;
	while (pickedItems.Any(i => i.Value == target))
	{
		target = target > 1 ? target - 1 : maxValue;
	}

	return itemMap[target];
}

static void InsertAfter(LinkedListNode<int> target, LinkedList<int> list, List<LinkedListNode<int>> toInsert)
{
	foreach (var value in toInsert)
	{
		list.AddAfter(target, value);
		target = value;
	}
}


static IEnumerable<int> GetResult1(LinkedList<int> list)
{
	var item = list.Find(1);
	var current = item?.Next ?? list.First!;
	while (current != item)
	{
		yield return current.Value;
		current = current?.Next ?? list.First!;
	}
}

static (long item1, long item2) GetResult2(LinkedList<int> list)
{
	var item = list.Find(1);
	var next = item?.Next ?? list.First!;
	var next2 = next.Next ?? list.First!;
	return (next.Value, next2.Value);
}

static void FillValuesTo(LinkedList<int> input, int valueToFill)
{
	foreach (var value in Enumerable.Range(input.Max() + 1, valueToFill - input.Count))
	{
		input.AddLast(value);
	}
}

static IEnumerable<LinkedListNode<T>> GetNodes<T>(LinkedList<T> list)
{
	for (var node = list.First; node is not null; node = node.Next)
	{
		yield return node;
	}
}