namespace Lens.Gameplay.UI;

public static class BattleStatFormatter
{
	public static string Format(float value)
	{
		if (value < 0f)
		{
			value = 0f;
		}
		long num = (long)value;
		if (num < 100000000)
		{
			return num.ToString();
		}
		return num / 1000 + "K";
	}
}
