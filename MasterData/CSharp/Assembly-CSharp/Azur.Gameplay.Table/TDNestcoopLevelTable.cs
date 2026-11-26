using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDNestcoopLevelTable : TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>
{
	private Dictionary<int, Dictionary<int, int>> m_DifficultyDict;

	protected override string tableName => "nestcoop_level";

	protected override string fingerprint => "9142606186cf70b482f88d69af0b7811";

	private void InitData()
	{
		if (m_DifficultyDict != null)
		{
			return;
		}
		m_DifficultyDict = new Dictionary<int, Dictionary<int, int>>();
		foreach (KeyValuePair<int, TDNestcoopLevel> item in TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance())
		{
			TDNestcoopLevel value = item.Value;
			int id = value.id;
			int enemyID = value.enemyID;
			int difficulty = value.difficulty;
			if (!m_DifficultyDict.TryGetValue(enemyID, out var value2))
			{
				value2 = new Dictionary<int, int>();
				m_DifficultyDict.TryAdd(enemyID, value2);
			}
			value2.TryAdd(difficulty, id);
		}
	}

	public static int GetLevelId(int enemyId, int difficulty)
	{
		TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().InitData();
		if (!TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetInstance().m_DifficultyDict.TryGetValue(enemyId, out var value))
		{
			return 0;
		}
		if (!value.TryGetValue(difficulty, out var value2))
		{
			return 0;
		}
		return value2;
	}

	protected override TDNestcoopLevel OnGenData(TDNestcoopLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(51)
		{
			{ "id", 0 },
			{ "enemyID", 1 },
			{ "starTier", 2 },
			{ "difficulty", 3 },
			{ "EnemyLv", 4 },
			{ "recommendLv", 5 },
			{ "guarantee", 6 },
			{ "kiboDuelConfig", 7 },
			{ "environmentShow", 8 },
			{ "environmentTips", 9 },
			{ "Enemyskill", 10 },
			{ "show_skill", 11 },
			{ "show_pet_dna", 12 },
			{ "enemyPic", 13 },
			{ "enemyBackground", 14 },
			{ "introKiboEmotion", 15 },
			{ "introCameraShift", 16 },
			{ "hpPercentage", 17 },
			{ "starLinkPowered", 18 },
			{ "starLinkTimeLimit", 19 },
			{ "starlinkKiboAction", 20 },
			{ "starlinkKiboCamera", 21 },
			{ "starlinkKiboEmotion", 22 },
			{ "starlinkSuccesKiboAction", 23 },
			{ "mainReward", 24 },
			{ "RewardShow", 25 },
			{ "RewardItem", 26 },
			{ "challengeReward", 27 },
			{ "teamReward", 28 },
			{ "mvpReward", 29 },
			{ "hostReward", 30 },
			{ "kiboTower", 31 },
			{ "task", 32 },
			{ "minimumKibo", 33 },
			{ "levelType", 34 },
			{ "kiboList", 35 },
			{ "kiboLock", 36 },
			{ "kiboLockList", 37 },
			{ "handList", 38 },
			{ "trialRole", 39 },
			{ "skillList", 40 },
			{ "skillNumber", 41 },
			{ "passiveSkillList", 42 },
			{ "passiveSkillListNumber", 43 },
			{ "cost", 44 },
			{ "costTime", 45 },
			{ "time", 46 },
			{ "masterState", 47 },
			{ "summonType", 48 },
			{ "param", 49 },
			{ "fsm", 50 }
		};
	}
}
