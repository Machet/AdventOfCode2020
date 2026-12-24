namespace Utils;

public record class HexDirection(string Value)
{
	public static readonly HexDirection East = new HexDirection("E");
	public static readonly HexDirection West = new HexDirection("W");
	public static readonly HexDirection NorthEast = new HexDirection("NE");
	public static readonly HexDirection SouthEast = new HexDirection("SE");
	public static readonly HexDirection SouthWest = new HexDirection("SW");
	public static readonly HexDirection NorthWest = new HexDirection("NW");

	public static List<HexDirection> All => [NorthEast, East, SouthEast, SouthWest, West, NorthWest];

	public static HexDirection Parse(string val)
		=> All.Any(d => d.Value == val.ToUpper()) ? new HexDirection(val.ToUpper()) : throw new ArgumentException();
}
