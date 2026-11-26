using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDDungeonEntrustGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString chpname => Singleton<TableMgr>.Instance.GetLangStr("dungeon_entrust_group", TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("dungeon_entrust_group", TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetInstance().GetVString(rowOffset, 2));

	public List<List<int>> unlock => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetInstance().GetVString(rowOffset, 3));

	public List<List<int>> taskShow => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetInstance().GetVString(rowOffset, 4));

	public int sortId => TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetInstance().GetInt(rowOffset, 5);

	public string prefeb => TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString prefebVStr => TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetInstance().GetVString(rowOffset, 6);

	public string[] dungeonPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] titlePic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetInstance().GetVString(rowOffset, 8));

	public string textColor => TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString textColorVStr => TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetInstance().GetVString(rowOffset, 9);

	public static bool operator ==(TDDungeonEntrustGroup left, TDDungeonEntrustGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonEntrustGroup left, TDDungeonEntrustGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonEntrustGroup? left, TDDungeonEntrustGroup? right)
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

	public static bool operator !=(TDDungeonEntrustGroup? left, TDDungeonEntrustGroup? right)
	{
		return !(left == right);
	}
}
