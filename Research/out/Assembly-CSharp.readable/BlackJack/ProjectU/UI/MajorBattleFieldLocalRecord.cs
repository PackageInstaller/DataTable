using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class MajorBattleFieldLocalRecord
{
	public static bool HasVisited(int p1, int p2)
	{
		if (!ValidateEntry(p1))
		{
			return false;
		}
		if (p2 <= 0)
		{
			MajorBattleFieldLogUtil.LogRelease($"[大战场] MajorBattleFieldLocalRecord 地格 ID 非法：{p2}", LogType.Error);
			return false;
		}
		return GameStaticVar.gamePlayer._0024EAD(GameFunctionType.GameFunctionType_MajorBattleField, p1, p2);
	}

	public static bool TryRecordArrival(int p1, int p2)
	{
		if (!ValidateEntry(p1))
		{
			return false;
		}
		if (p2 <= 0)
		{
			MajorBattleFieldLogUtil.LogRelease($"[大战场] MajorBattleFieldLocalRecord 地格 ID 非法：{p2}", LogType.Error);
			return false;
		}
		return GameStaticVar.gamePlayer._0024eAD(GameFunctionType.GameFunctionType_MajorBattleField, p1, p2);
	}

	public static void Clear(int p1)
	{
		if (ValidateEntry(p1))
		{
			GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_MajorBattleField, p1);
		}
	}

	private static bool ValidateEntry(int p1)
	{
		if (GameStaticVar.gamePlayer == null || p1 <= 0)
		{
			MajorBattleFieldLogUtil.LogRelease($"[大战场] MajorBattleFieldLocalRecord 玩家或入口无效，EntryId:{p1}", LogType.Error);
			return false;
		}
		return true;
	}
}
