namespace Utils;

// 0,0 => bottom left
public record HexPoint(int Row, int Column)
{
	public IEnumerable<HexPoint> GetNeighbours()
	{
		yield return GetNorthEastOf();
		yield return GetEastOf();
		yield return GetSouthEastOf();
		yield return GetSouthWestOf();
		yield return GetWestOf();
		yield return GetNorthWestOf();
	}

	public HexPoint GetInDirection(HexDirection direction)
	{
		return direction switch
		{
			_ when direction == HexDirection.East => GetEastOf(),
			_ when direction == HexDirection.West => GetWestOf(),
			_ when direction == HexDirection.NorthEast => GetNorthEastOf(),
			_ when direction == HexDirection.SouthEast => GetSouthEastOf(),
			_ when direction == HexDirection.SouthWest => GetSouthWestOf(),
			_ when direction == HexDirection.NorthWest => GetNorthWestOf(),
			_ => throw new InvalidOperationException()
		};
	}

	public HexPoint GetNorthWestOf()
		=> new HexPoint(Row + 1, Row % 2 == 0 ? Column - 1 : Column);

	public HexPoint GetSouthWestOf()
		=> new HexPoint(Row - 1, Row % 2 == 0 ? Column - 1 : Column);

	public HexPoint GetSouthEastOf()
		=> new HexPoint(Row - 1, Row % 2 == 0 ? Column : Column + 1);

	public HexPoint GetNorthEastOf()
		=> new HexPoint(Row + 1, Row % 2 == 0 ? Column : Column + 1);

	public HexPoint GetWestOf()
		=> new HexPoint(Row, Column - 1);

	public HexPoint GetEastOf()
		=> new HexPoint(Row, Column + 1);
}
