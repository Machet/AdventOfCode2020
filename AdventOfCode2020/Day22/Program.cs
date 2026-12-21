using Utils;

var players = File.ReadAllLines("input.txt")
	.SplitByPredicate(string.IsNullOrEmpty);

var decks = players
	.Select(p => new Queue<int>(p.Skip(1).Select(int.Parse)))
	.ToList();

var winnerDeck = Combat(decks[0], decks[1]);
var result = CalculateScore(winnerDeck);
Console.WriteLine("1: " + result);

var (winner2, winnerDeck2) = RecursiveCombat(decks[0], decks[1]);
var result2 = CalculateScore(winnerDeck2);
Console.WriteLine("2: " + result2);

static Queue<int> Combat(Queue<int> q1, Queue<int> q2)
{
	var queue1 = new Queue<int>(q1);
	var queue2 = new Queue<int>(q2);
	while (queue1.Count != 0 && queue2.Count != 0)
	{
		var card1 = queue1.Dequeue();
		var card2 = queue2.Dequeue();
		var winner = card1 > card2 ? queue1 : queue2;
		winner.Enqueue(card1 > card2 ? card1 : card2);
		winner.Enqueue(card1 > card2 ? card2 : card1);
	}

	return queue1.Count != 0 ? queue1 : queue2;
}

static (int winner, Queue<int> cards) RecursiveCombat(Queue<int> q1, Queue<int> q2)
{
	var queue1 = new Queue<int>(q1);
	var queue2 = new Queue<int>(q2);
	var seenStates = new HashSet<string>();

	while (queue1.Count != 0 && queue2.Count != 0)
	{
		if (!seenStates.Add(StateOf(queue1, queue2)))
		{
			return (1, queue1);
		}

		var card1 = queue1.Dequeue();
		var card2 = queue2.Dequeue();
		var winner = (queue1.Count < card1 || queue2.Count < card2)
		 ? (card1 > card2 ? 1 : 2)
		 : RecursiveCombat(new Queue<int>(queue1.Take(card1)), new Queue<int>(queue2.Take(card2))).winner;

		var winnerDeck = winner == 1 ? queue1 : queue2;
		winnerDeck.Enqueue(winner == 1 ? card1 : card2);
		winnerDeck.Enqueue(winner == 1 ? card2 : card1);
	}

	return queue1.Count != 0 ? (1, queue1) : (2, queue2);
}

static string StateOf(Queue<int> queue1, Queue<int> queue2)
	=> string.Join(",", queue1) + "|" + string.Join(",", queue2);

static int CalculateScore(Queue<int> winnerDeck)
	=> winnerDeck.Reverse().Select((n, i) => n * (i + 1)).Sum();