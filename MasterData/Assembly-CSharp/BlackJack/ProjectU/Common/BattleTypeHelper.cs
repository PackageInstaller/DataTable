using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class BattleTypeHelper
{
	public static bool _0024Eeb(this BattleType _1)
	{
		if (_1 != BattleType.BattleType_PeakArena && _1 != BattleType.BattleType_FastMatchingArena && _1 != BattleType.BattleType_PeakArenaPlus)
		{
			return _1 == BattleType.BattleType_PeakArenaOldWorld;
		}
		return true;
	}

	public static bool _0024feb(this BattleType _1)
	{
		return _1 == BattleType.BattleType_PeakArenaPlus;
	}

	public static bool _0024Feb(this BattleType _1)
	{
		return _1 == BattleType.BattleType_PeakArenaOldWorld;
	}

	public static bool _0024geb(this BattleType _1)
	{
		return _1 == BattleType.BattleType_SouShenPVPFast;
	}

	public static bool _0024Geb(this BattleType _1)
	{
		return _1 == BattleType.BattleType_PeakArenaLobby;
	}

	public static bool _0024heb(this int _1)
	{
		return _1 > 0;
	}

	public static bool _0024Heb(this int _1)
	{
		return (_1 & 2) > 0;
	}

	public static bool _0024ieb(this int _1)
	{
		return (_1 & 1) > 0;
	}

	public static bool _0024Ieb(this int _1)
	{
		return (_1 & 8) > 0;
	}

	public static bool _0024jeb(this BattleType _1)
	{
		if (_1 != BattleType.BattleType_SouShenNormal && _1 != BattleType.BattleType_SouShenMonsterRefiner && _1 != BattleType.BattleType_SouShenBoss && _1 != BattleType.BattleType_SouShenPVPFast)
		{
			return _1 == BattleType.BattleType_SouShenReview;
		}
		return true;
	}

	public static bool _0024Jeb(this BattleType _1)
	{
		if (_1 != BattleType.BattleType_XiyouBoss && _1 != BattleType.BattleType_XiyouStory)
		{
			return _1 == BattleType.BattleType_XiyouStoryBoss;
		}
		return true;
	}
}
