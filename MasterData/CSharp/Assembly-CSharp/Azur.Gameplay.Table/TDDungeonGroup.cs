using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDDungeonGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString dungeonGroupName => Singleton<TableMgr>.Instance.GetLangStr("dungeon_group", TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetVString(rowOffset, 2));

	public int doorId => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetInt(rowOffset, 3);

	public int diffType => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetInt(rowOffset, 4);

	public int dungeonGroupOrder => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetInt(rowOffset, 5);

	public LangString dungeonGroupTag => Singleton<TableMgr>.Instance.GetLangStr("dungeon_group", TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetVString(rowOffset, 6));

	public int dungeonSystemType => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetInt(rowOffset, 7);

	public string name => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString nameVStr => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetVString(rowOffset, 8);

	public string unlockCondition => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString unlockConditionVStr => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetVString(rowOffset, 9);

	public LangString description => Singleton<TableMgr>.Instance.GetLangStr("dungeon_group", TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetVString(rowOffset, 10));

	public int showLevel => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetInt(rowOffset, 11);

	public int openType => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetInt(rowOffset, 12);

	public List<int> openTypeParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetVString(rowOffset, 13));

	public int needPower => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetInt(rowOffset, 14);

	public string firstLoot => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetVString(rowOffset, 15).value;

	public VString firstLootVStr => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetVString(rowOffset, 15);

	public int userExp => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetInt(rowOffset, 16);

	public float cameraDistance => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetFloat(rowOffset, 17);

	public float cameraVerticalAngle => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetFloat(rowOffset, 18);

	public float cameraHorizontalAngle => TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>.GetInstance().GetFloat(rowOffset, 19);

	public static bool operator ==(TDDungeonGroup left, TDDungeonGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonGroup left, TDDungeonGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonGroup? left, TDDungeonGroup? right)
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

	public static bool operator !=(TDDungeonGroup? left, TDDungeonGroup? right)
	{
		return !(left == right);
	}
}
