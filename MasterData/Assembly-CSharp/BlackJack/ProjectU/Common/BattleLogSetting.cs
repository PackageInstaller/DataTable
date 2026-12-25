using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Common;

public static class BattleLogSetting
{
	private static bool _0024Yz;

	private static string _0024zz;

	public static bool _0024JEb()
	{
		if (BattleStaticVar.isSkippingBattlePerformance)
		{
			return false;
		}
		return true;
	}

	public static void _0024kEb(bool p1)
	{
		_0024Yz = p1;
	}

	public static void _0024KEb(string p1)
	{
		_0024zz = p1;
	}

	public static string _0024lEb()
	{
		return _0024zz;
	}
}
