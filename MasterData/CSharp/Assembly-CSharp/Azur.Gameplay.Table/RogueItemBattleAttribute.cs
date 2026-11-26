namespace Azur.Gameplay.Table;

public class RogueItemBattleAttribute
{
	public int Id { get; set; }

	public int Value { get; set; }

	public long order { get; set; }

	public int isRatio { get; set; }

	public string GetShowStr()
	{
		if (isRatio == 0)
		{
			return "+" + Value;
		}
		return "+" + (float)Value / 100f + "%";
	}
}
