using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDDungeon
{
	private enum EnemyType
	{
		Boss = 1,
		Elite,
		Normal
	}

	private Dictionary<int, List<AttScale>> m_WorldMap2AttScaleDict;

	public int rowOffset;

	public IReadOnlyDictionary<int, List<AttScale>> GetWorldMap2AttScaleDict
	{
		get
		{
			if (Singleton<TableMgr>.Instance.GetAttrScale(rowOffset, out var dict))
			{
				return dict;
			}
			List<List<int>> list = difficultIndex;
			dict = new Dictionary<int, List<AttScale>>();
			foreach (List<int> item2 in list)
			{
				if (item2.Count % 2 == 0 || item2.Count < 3)
				{
					MJLog.LogError("[dungeon表难度系数配置错误][dungeonId：{0}]", id, ELogModule.Config);
					continue;
				}
				List<AttScale> list2 = new List<AttScale>();
				for (int i = 1; i < item2.Count - 1; i += 2)
				{
					AttScale item = new AttScale
					{
						id = item2.get_Item(i),
						scale = item2.get_Item(i + 1)
					};
					list2.Add(item);
				}
				dict.Add(item2.get_Item(0), list2);
			}
			Singleton<TableMgr>.Instance.SetAttrScale(rowOffset, dict);
			return dict;
		}
	}

	public int id => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 1);

	public int doorId => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 2);

	public int diffType => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 3);

	public int dungeonGroupOrder => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 4);

	public LangString dungeonGroupTag => Singleton<TableMgr>.Instance.GetLangStr("dungeon", TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 5));

	public int dungeonType => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 6);

	public int dungeonSystemType => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 7);

	public int enterBattle => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 8);

	public List<int> battleEnemy => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 9));

	public Dictionary<int, int> expandParams => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 10));

	public int dungeonRandomAvailable => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 11);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("dungeon", TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 12));

	public string unlockCondition => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString unlockConditionVStr => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 13);

	public LangString description => Singleton<TableMgr>.Instance.GetLangStr("dungeon", TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 14));

	public int showLevel => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 15);

	public int openType => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 16);

	public List<int> openTypeParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 17));

	public int type => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 18);

	public string victoryCondition => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 19).value;

	public VString victoryConditionVStr => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 19);

	public string failCondition => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 20).value;

	public VString failConditionVStr => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 20);

	public string challenge => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 21).value;

	public VString challengeVStr => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 21);

	public List<LangString> challengeDes => Singleton<TableMgr>.Instance.GetListLangStr("dungeon", TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 22));

	public List<int> challengeReward => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 23));

	public int needPower => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 24);

	public string firstLoot => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 25).value;

	public VString firstLootVStr => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 25);

	public int loot => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 26);

	public string lootShowing => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 27).value;

	public VString lootShowingVStr => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 27);

	public List<int> upDuration => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 28));

	public int upTime => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 29);

	public int upLoot => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 30);

	public int weeklyFreeTime => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 31);

	public int userExp => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 32);

	public List<List<int>> enemy => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 33));

	public List<float> position => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 34));

	public int defaultTime => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 35);

	public int timePassAvailable => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 36);

	public int mountAvailable => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 37);

	public float cameraDistance => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetFloat(rowOffset, 38);

	public float cameraVerticalAngle => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetFloat(rowOffset, 39);

	public float cameraHorizontalAngle => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetFloat(rowOffset, 40);

	public int dungeonRandomScene => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 41);

	public int gameplayID => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 42);

	public List<List<int>> difficultIndex => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetVString(rowOffset, 43));

	public int multiIndex => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 44);

	public int levelSuppressionEnabled => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 45);

	public int loadingType => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 46);

	public int loadingTimeLimit => TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance().GetInt(rowOffset, 47);

	public ConditionData GetVictoryConditionData()
	{
		return ConditionLogicStringParser.ParseLogicString(victoryCondition);
	}

	public ConditionData GetFailConditionData()
	{
		return ConditionLogicStringParser.ParseLogicString(failCondition);
	}

	public List<List<int>> GetVictoryConditionList()
	{
		List<List<int>> retList = new List<List<int>>();
		victoryCondition.ToListList(ref retList);
		return retList;
	}

	public List<List<int>> GetFailConditionList()
	{
		List<List<int>> retList = new List<List<int>>();
		failCondition.ToListList(ref retList);
		return retList;
	}

	public List<string> GetChallengeConditionList()
	{
		if (challenge == null)
		{
			return null;
		}
		if (!string.IsNullOrEmpty(challenge) && challenge.IndexOf('|') >= 0)
		{
			List<string> list = SplitChallengeConditions(challenge);
			if (list.Count > 0)
			{
				return list;
			}
		}
		return new List<string> { challenge };
	}

	private static List<string> SplitChallengeConditions(string value)
	{
		List<string> list = new List<string>();
		int num = 0;
		for (int i = 0; i < value.Length; i++)
		{
			if (value.get_Chars(i) == '|' && (i + 1 >= value.Length || value.get_Chars(i + 1) != '|') && (i <= 0 || value.get_Chars(i - 1) != '|'))
			{
				AddChallengeCondition(list, value.Substring(num, i - num));
				num = i + 1;
			}
		}
		AddChallengeCondition(list, value.Substring(num));
		return list;
	}

	private static void AddChallengeCondition(List<string> list, string condition)
	{
		string text = condition.Trim();
		if (text.Length > 0)
		{
			list.Add(text);
		}
	}

	public void GetEnemyList(ref List<List<int>> enemyList)
	{
		enemyList = enemy;
	}

	public LangString GetChallengeCondDesc(int index)
	{
		if (challengeDes == null)
		{
			return null;
		}
		if (index < challengeDes.Count)
		{
			return challengeDes.get_Item(index);
		}
		return null;
	}

	public int GetDungeonEnemyBoss()
	{
		if (enemy == null || enemy.Count == 0)
		{
			return -1;
		}
		Dictionary<EnemyType, int> dictionary = new Dictionary<EnemyType, int>
		{
			{
				EnemyType.Boss,
				3
			},
			{
				EnemyType.Elite,
				2
			},
			{
				EnemyType.Normal,
				1
			}
		};
		int result = -1;
		int num = -1;
		for (int i = 0; i < enemy.Count; i++)
		{
			int num2 = enemy.get_Item(i).get_Item(0);
			int num3 = dictionary.get_Item((EnemyType)TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(num2).enemyType);
			if (num3 > num)
			{
				num = num3;
				result = num2;
			}
		}
		return result;
	}

	public static bool operator ==(TDDungeon left, TDDungeon right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeon left, TDDungeon right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeon? left, TDDungeon? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDDungeon? left, TDDungeon? right)
	{
		return !(left == right);
	}
}
