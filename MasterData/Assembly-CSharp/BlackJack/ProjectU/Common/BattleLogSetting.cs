using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Common;

public static class BattleLogSetting
{
	private static bool _0024iz;

	private static string _0024Iz;

	public static bool _0024eeb()
	{
		if (BattleStaticVar.isSkippingBattlePerformance)
		{
			return false;
		}
		return true;
	}

	public static void _0024Eeb(bool _1)
	{
		_0024iz = _1;
	}

	public static void _0024feb(string _1)
	{
		_0024Iz = _1;
	}

	public static string _0024Feb()
	{
		return _0024Iz;
	}
}
