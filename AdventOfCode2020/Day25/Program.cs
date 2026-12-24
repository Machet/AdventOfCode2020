var input = File.ReadAllLines("input.txt").Select(int.Parse).ToList();
var cardPublicKey = input[0];
var doorPublicKey = input[1];

int cardLoopSize = FindLoopSize(cardPublicKey);
var encryptionKey = Calculate(doorPublicKey, cardLoopSize);

Console.WriteLine("1: " + encryptionKey);

static int FindLoopSize(int cardPublicKey)
{
	int value = 1;
	for(int i = 1; i < 20201227; i++)
	{
		value *= 7;
		value %= 20201227;
		if (value == cardPublicKey) return i;
	}

	return 0;
}

static long Calculate(long subjectNumber, int loopSize)
{
	long value = 1;

	for (int i = 0; i < loopSize; i++)
	{
		value *= subjectNumber;
		value %= 20201227;
	}

	return value;
}