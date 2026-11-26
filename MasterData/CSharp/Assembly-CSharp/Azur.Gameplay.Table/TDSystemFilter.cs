using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDSystemFilter
{
	public int rowOffset;

	public int id => TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetInstance().GetInt(rowOffset, 0);

	public int filterComponents => TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetInstance().GetInt(rowOffset, 1);

	public List<List<int>> filterConfig => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetInstance().GetVString(rowOffset, 2));

	public int sortComponents => TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetInstance().GetInt(rowOffset, 3);

	public int isReverseOpen => TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetInstance().GetInt(rowOffset, 4);

	public List<List<int>> sortType => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> sortPicks => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetInstance().GetVString(rowOffset, 6));

	public int sortPicksLimit => TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetInstance().GetInt(rowOffset, 7);

	public List<int> solidSortKey => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetInstance().GetVString(rowOffset, 8));

	public List<int> subSortKey => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetInstance().GetVString(rowOffset, 9));

	public List<LangString> groupName => Singleton<TableMgr>.Instance.GetListLangStr("system_filter", TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetInstance().GetVString(rowOffset, 10));

	public static bool operator ==(TDSystemFilter left, TDSystemFilter right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSystemFilter left, TDSystemFilter right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSystemFilter? left, TDSystemFilter? right)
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

	public static bool operator !=(TDSystemFilter? left, TDSystemFilter? right)
	{
		return !(left == right);
	}
}
