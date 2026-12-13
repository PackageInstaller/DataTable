using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Common;

public static class BattleLogSetting
{
	private static bool _0024fz;

	private static string _0024Fz;

	public static bool _0024Ceb()
	{
		if (BattleStaticVar.isSkippingBattlePerformance)
		{
			return false;
		}
		return true;
	}

	public static void _0024deb(bool _1)
	{
		_0024fz = _1;
	}

	public static void _0024Deb(string _1)
	{
		_0024Fz = _1;
	}

	public static string _0024eeb()
	{
		return _0024Fz;
	}
}
