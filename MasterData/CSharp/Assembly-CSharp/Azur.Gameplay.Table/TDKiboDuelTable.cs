using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelTable : TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>
{
	protected override string tableName => "kibo_duel";

	protected override string fingerprint => "4cd9050815290276ccba159a109646e7";

	protected override void ClearExtend()
	{
	}

	public static bool TryGetAreaByDuelId(int duelId, out int areaId)
	{
		areaId = 0;
		if (duelId <= 0)
		{
			return false;
		}
		foreach (KeyValuePair<int, TDKiboDuelNpcLevelGroup> item in TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetInstance())
		{
			TDKiboDuelNpcLevelGroup value = item.Value;
			List<int> levelGroup = value.levelGroup;
			if (levelGroup != null && levelGroup.Contains(duelId))
			{
				areaId = value.area;
				return areaId > 0;
			}
		}
		return false;
	}

	public bool IsKiboLock(int levelId)
	{
		TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(levelId);
		if (data == default(TDKiboDuel))
		{
			return false;
		}
		return data.kiboLock != 0;
	}

	protected override TDKiboDuel OnGenData(TDKiboDuel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(61)
		{
			{ "id", 0 },
			{ "dungeonId", 1 },
			{ "duelMode", 2 },
			{ "duelModeShow", 3 },
			{ "type", 4 },
			{ "worldSpawnerId", 5 },
			{ "npcIcon", 6 },
			{ "aniName", 7 },
			{ "npcInfo", 8 },
			{ "levelName", 9 },
			{ "levelTalk", 10 },
			{ "areaType", 11 },
			{ "areaRankLevel", 12 },
			{ "areaIcon", 13 },
			{ "areaLevel", 14 },
			{ "recommendLevel", 15 },
			{ "soulLinkLevel", 16 },
			{ "isAuto", 17 },
			{ "autoCondition", 18 },
			{ "isRechallenge", 19 },
			{ "potentialValue", 20 },
			{ "firstLoot", 21 },
			{ "commonReward", 22 },
			{ "challenge", 23 },
			{ "challengeReward", 24 },
			{ "challengeRewardShow", 25 },
			{ "task", 26 },
			{ "KiboNumber", 27 },
			{ "npcSummonAction", 28 },
			{ "enemy", 29 },
			{ "minimumKibo", 30 },
			{ "levelType", 31 },
			{ "kiboList", 32 },
			{ "kiboLock", 33 },
			{ "kiboLockList", 34 },
			{ "handList", 35 },
			{ "trialRole", 36 },
			{ "skillList", 37 },
			{ "skillNumber", 38 },
			{ "passiveSkillList", 39 },
			{ "passiveSkillListNumber", 40 },
			{ "skillBytesPath", 41 },
			{ "cost", 42 },
			{ "costTime", 43 },
			{ "buffTime", 44 },
			{ "time", 45 },
			{ "masterState", 46 },
			{ "summonType", 47 },
			{ "behaviortree", 48 },
			{ "param", 49 },
			{ "PlayerCost", 50 },
			{ "NpcCost", 51 },
			{ "summoningArea", 52 },
			{ "fsm", 53 },
			{ "guideFsmPath", 54 },
			{ "defaultTime", 55 },
			{ "timePassAvailable", 56 },
			{ "mapId", 57 },
			{ "blueprintId", 58 },
			{ "recommendshow", 59 },
			{ "enableRelaxCam", 60 }
		};
	}
}
