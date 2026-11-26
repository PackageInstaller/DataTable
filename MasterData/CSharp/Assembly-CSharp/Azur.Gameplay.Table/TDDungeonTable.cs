using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDDungeonTable : TDBaseTable<TDDungeonTable, TDDungeon, int>
{
	public const int KiboArenaPvpDungeonType = 401;

	private static Dictionary<int, int> s_kiboArenaPvpDungeon2Map;

	private static int[] s_kiboArenaPvpDungeonIds;

	protected override string tableName => "dungeon";

	protected override string fingerprint => "0ee8b912288501ce50d07ad28317f660";

	public static bool IsRandomDungeon(TDDungeon dungeon)
	{
		return dungeon.dungeonRandomAvailable == 1;
	}

	public static int GetDungeonIdByGroupAndOrder(int groupId, int order)
	{
		if (order < 1)
		{
			order = 1;
		}
		if (Singleton<TableMgr>.Instance.GetDungeonIdByGroupAndOrder(groupId, order, out var dungeonId))
		{
			return dungeonId;
		}
		foreach (var (num2, tDDungeon2) in TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance())
		{
			if (tDDungeon2.groupId == groupId && tDDungeon2.dungeonGroupOrder == order)
			{
				Singleton<TableMgr>.Instance.SetDungeonIdByGroupAndOrder(groupId, order, num2);
				return num2;
			}
		}
		return 0;
	}

	public static int GetDungeonEnemyBoss(int dungeonId)
	{
		int result = 0;
		int num = int.MaxValue;
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonId);
		if (data != null && data.enemy.Count > 0)
		{
			for (int i = 0; i < data.enemy.Count; i++)
			{
				if (data.enemy.get_Item(i).Count > 0)
				{
					TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.enemy.get_Item(i).get_Item(0));
					if (data2.enemyType < num)
					{
						result = data2.id;
						num = data2.enemyType;
					}
				}
			}
		}
		return result;
	}

	private static void BuildKiboArenaPvpCache()
	{
		if (s_kiboArenaPvpDungeon2Map != null)
		{
			return;
		}
		s_kiboArenaPvpDungeon2Map = new Dictionary<int, int>();
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TDDungeon> item in TDBaseTable<TDDungeonTable, TDDungeon, int>.GetInstance())
		{
			TDDungeon value = item.Value;
			if (value.dungeonType == 401)
			{
				list.Add(value.id);
				int gameplayID = value.gameplayID;
				if (TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().HasKey(gameplayID))
				{
					s_kiboArenaPvpDungeon2Map.set_Item(value.id, TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetData(gameplayID).art);
				}
			}
		}
		s_kiboArenaPvpDungeonIds = list.ToArray();
	}

	protected override void ClearExtend()
	{
		s_kiboArenaPvpDungeon2Map = null;
		s_kiboArenaPvpDungeonIds = null;
	}

	public static bool TryGetKiboArenaPvpMapId(int dungeonId, out int mapId)
	{
		BuildKiboArenaPvpCache();
		return s_kiboArenaPvpDungeon2Map.TryGetValue(dungeonId, out mapId);
	}

	public static int GetRandomKiboArenaPvpDungeonId()
	{
		BuildKiboArenaPvpCache();
		if (s_kiboArenaPvpDungeonIds.Length == 0)
		{
			return 0;
		}
		return s_kiboArenaPvpDungeonIds[Random.Range(0, s_kiboArenaPvpDungeonIds.Length)];
	}

	protected override TDDungeon OnGenData(TDDungeon data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(48)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "doorId", 2 },
			{ "diffType", 3 },
			{ "dungeonGroupOrder", 4 },
			{ "dungeonGroupTag", 5 },
			{ "dungeonType", 6 },
			{ "dungeonSystemType", 7 },
			{ "enterBattle", 8 },
			{ "battleEnemy", 9 },
			{ "expandParams", 10 },
			{ "dungeonRandomAvailable", 11 },
			{ "name", 12 },
			{ "unlockCondition", 13 },
			{ "description", 14 },
			{ "showLevel", 15 },
			{ "openType", 16 },
			{ "openTypeParam", 17 },
			{ "type", 18 },
			{ "victoryCondition", 19 },
			{ "failCondition", 20 },
			{ "challenge", 21 },
			{ "challengeDes", 22 },
			{ "challengeReward", 23 },
			{ "needPower", 24 },
			{ "firstLoot", 25 },
			{ "loot", 26 },
			{ "lootShowing", 27 },
			{ "upDuration", 28 },
			{ "upTime", 29 },
			{ "upLoot", 30 },
			{ "weeklyFreeTime", 31 },
			{ "userExp", 32 },
			{ "enemy", 33 },
			{ "position", 34 },
			{ "defaultTime", 35 },
			{ "timePassAvailable", 36 },
			{ "mountAvailable", 37 },
			{ "cameraDistance", 38 },
			{ "cameraVerticalAngle", 39 },
			{ "cameraHorizontalAngle", 40 },
			{ "dungeonRandomScene", 41 },
			{ "gameplayID", 42 },
			{ "difficultIndex", 43 },
			{ "multiIndex", 44 },
			{ "levelSuppressionEnabled", 45 },
			{ "loadingType", 46 },
			{ "loadingTimeLimit", 47 }
		};
	}
}
