using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class BattleTypeHelper
{
	public static bool _0024LEb(this BattleType p1)
	{
		if (p1 != BattleType.BattleType_PeakArena && p1 != BattleType.BattleType_FastMatchingArena && p1 != BattleType.BattleType_PeakArenaPlus)
		{
			return p1 == BattleType.BattleType_PeakArenaOldWorld;
		}
		return true;
	}

	public static bool _0024mEb(this BattleType p1)
	{
		return p1 == BattleType.BattleType_PeakArenaPlus;
	}

	public static bool _0024MEb(this BattleType p1)
	{
		return p1 == BattleType.BattleType_PeakArenaOldWorld;
	}

	public static bool _0024nEb(this BattleType p1)
	{
		return p1 == BattleType.BattleType_SouShenPVPFast;
	}

	public static bool _0024NEb(this BattleType p1)
	{
		return p1 == BattleType.BattleType_PeakArenaLobby;
	}

	public static bool _0024oEb(this int p1)
	{
		return p1 > 0;
	}

	public static bool _0024OEb(this int p1)
	{
		return (p1 & 2) > 0;
	}

	public static bool _0024pEb(this int p1)
	{
		return (p1 & 1) > 0;
	}

	public static bool _0024PEb(this int p1)
	{
		return (p1 & 8) > 0;
	}

	public static bool _0024qEb(this BattleType p1)
	{
		if (p1 != BattleType.BattleType_SouShenNormal && p1 != BattleType.BattleType_SouShenMonsterRefiner && p1 != BattleType.BattleType_SouShenBoss && p1 != BattleType.BattleType_SouShenPVPFast)
		{
			return p1 == BattleType.BattleType_SouShenReview;
		}
		return true;
	}

	public static bool _0024QEb(this BattleType p1)
	{
		if (p1 != BattleType.BattleType_XiyouBoss && p1 != BattleType.BattleType_XiyouStory)
		{
			return p1 == BattleType.BattleType_XiyouStoryBoss;
		}
		return true;
	}
}
