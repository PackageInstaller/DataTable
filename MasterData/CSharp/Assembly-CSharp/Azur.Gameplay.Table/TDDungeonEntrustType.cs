using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDDungeonEntrustType
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("dungeon_entrust_type", TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>.GetInstance().GetVString(rowOffset, 1));

	public int taskId => TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>.GetInstance().GetInt(rowOffset, 2);

	public int ifShow => TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>.GetInstance().GetInt(rowOffset, 3);

	public int ifShowStarReward => TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>.GetInstance().GetInt(rowOffset, 4);

	public int iftimelimit => TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>.GetInstance().GetInt(rowOffset, 5);

	public int systemUnLockId => TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>.GetInstance().GetInt(rowOffset, 6);

	public List<List<int>> resourceBar => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDDungeonEntrustType left, TDDungeonEntrustType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonEntrustType left, TDDungeonEntrustType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonEntrustType? left, TDDungeonEntrustType? right)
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

	public static bool operator !=(TDDungeonEntrustType? left, TDDungeonEntrustType? right)
	{
		return !(left == right);
	}
}
