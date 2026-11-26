using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDDungeonEntrustToggle
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonEntrustToggleTable, TDDungeonEntrustToggle, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("dungeon_entrust_toggle", TDBaseTable<TDDungeonEntrustToggleTable, TDDungeonEntrustToggle, int>.GetInstance().GetVString(rowOffset, 1));

	public List<List<int>> showCondition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonEntrustToggleTable, TDDungeonEntrustToggle, int>.GetInstance().GetVString(rowOffset, 2));

	public List<int> dungeonEntrustType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonEntrustToggleTable, TDDungeonEntrustToggle, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] dungeonEntrustTypeIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonEntrustToggleTable, TDDungeonEntrustToggle, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDDungeonEntrustToggle left, TDDungeonEntrustToggle right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonEntrustToggle left, TDDungeonEntrustToggle right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonEntrustToggle? left, TDDungeonEntrustToggle? right)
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

	public static bool operator !=(TDDungeonEntrustToggle? left, TDDungeonEntrustToggle? right)
	{
		return !(left == right);
	}
}
