using System.Text.RegularExpressions;

var foods = File.ReadAllLines("input.txt")
	.Select(ParseFood)
	.ToList();

var allergenPossibleIngredients = GetAllergenPossibleIngredients(foods);
var mayBeAllergeticIngredient = allergenPossibleIngredients.SelectMany(i => i.Ingredients).ToHashSet();
var safeIngredientOccurrenceCount = foods.Select(f => f.Ingredients.Where(i => !mayBeAllergeticIngredient.Contains(i)).Count()).Sum();

Console.WriteLine("1: " + safeIngredientOccurrenceCount);

var allergenIngredients = DeduceAllergenIngredient(allergenPossibleIngredients);
var list = allergenIngredients.OrderBy(ai => ai.Key).Select(ai => ai.Value);
Console.WriteLine("2: " + string.Join(",", list));

static List<AllergenPossibleIngredients> GetAllergenPossibleIngredients(List<Food> foods)
{
	var allergenPossibleIngredients = new Dictionary<string, HashSet<string>>();

	foreach (var food in foods)
	{
		foreach (var allergen in food.Allergens)
		{
			var isKnown = allergenPossibleIngredients.TryGetValue(allergen, out var allergenIngredients);
			if (!isKnown)
			{
				allergenIngredients = food.Ingredients.ToHashSet();
				allergenPossibleIngredients[allergen] = allergenIngredients;
			}

			allergenIngredients!.IntersectWith(food.Ingredients);
		}
	}

	return allergenPossibleIngredients.Select(api => new AllergenPossibleIngredients(api.Key, api.Value)).ToList();
}

static Dictionary<string, string> DeduceAllergenIngredient(List<AllergenPossibleIngredients> allergenPossibleIngredients)
{
	var allergenIngredients = new Dictionary<string, string>();
	var known = allergenPossibleIngredients.Where(i => i.Ingredients.Count == 1).FirstOrDefault();
	while (known != null)
	{
		var knownIngredient = known.Ingredients.First();
		allergenIngredients.Add(known.Allergen, knownIngredient);
		allergenPossibleIngredients.Remove(known);

		foreach (var remaining in allergenPossibleIngredients)
		{
			remaining.Ingredients.Remove(knownIngredient);
		}

		known = allergenPossibleIngredients.Where(i => i.Ingredients.Count == 1).FirstOrDefault();
	}

	return allergenIngredients;
}

static Food ParseFood(string line)
{
	string foodPattern = @"^(?<ingredients>.*?)(?:\s*\(\s*contains\s+(?<allergens>[^)]*)\))?\s*$";

	var match = Regex.Match(line, foodPattern);
	var ingredients = match.Groups["ingredients"].Value.Split(" ", StringSplitOptions.RemoveEmptyEntries);
	var allergens = match.Groups["allergens"].Value.Split(",", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
	return new Food(ingredients.ToList(), allergens.ToList());
}

record Food(List<string> Ingredients, List<string> Allergens);
record AllergenPossibleIngredients(string Allergen, HashSet<string> Ingredients);