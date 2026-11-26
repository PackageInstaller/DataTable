using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDDungeonRandom
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString dungeonRandomName => Singleton<TableMgr>.Instance.GetLangStr("dungeon_random", TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetVString(rowOffset, 1));

	public int mainDungeon => TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetInt(rowOffset, 2);

	public List<float> position => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetVString(rowOffset, 3));

	public string victoryCondition => TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString victoryConditionVStr => TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetVString(rowOffset, 4);

	public string failCondition => TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString failConditionVStr => TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetVString(rowOffset, 5);

	public string challenge => TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString challengeVStr => TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetVString(rowOffset, 6);

	public List<List<int>> pathGroup => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetVString(rowOffset, 7));

	public List<int> pathTemplate => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetVString(rowOffset, 8));

	public List<string> pathPrefab => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetVString(rowOffset, 9));

	public int bossRoomDir => TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetInt(rowOffset, 10);

	public int bossRoomPrefabIndex => TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetInt(rowOffset, 11);

	public string bossRoomPrefab => TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString bossRoomPrefabVStr => TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetInstance().GetVString(rowOffset, 12);

	public static bool operator ==(TDDungeonRandom left, TDDungeonRandom right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonRandom left, TDDungeonRandom right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonRandom? left, TDDungeonRandom? right)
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

	public static bool operator !=(TDDungeonRandom? left, TDDungeonRandom? right)
	{
		return !(left == right);
	}
}
