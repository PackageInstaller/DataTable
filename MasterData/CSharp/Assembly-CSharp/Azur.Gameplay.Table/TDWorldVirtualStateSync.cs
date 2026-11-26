using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWorldVirtualStateSync
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldVirtualStateSyncTable, TDWorldVirtualStateSync, int>.GetInstance().GetInt(rowOffset, 0);

	public int scene_id => TDBaseTable<TDWorldVirtualStateSyncTable, TDWorldVirtualStateSync, int>.GetInstance().GetInt(rowOffset, 1);

	public List<List<int>> and_condition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDWorldVirtualStateSyncTable, TDWorldVirtualStateSync, int>.GetInstance().GetVString(rowOffset, 2));

	public List<List<int>> or_condition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDWorldVirtualStateSyncTable, TDWorldVirtualStateSync, int>.GetInstance().GetVString(rowOffset, 3));

	public List<List<int>> result => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDWorldVirtualStateSyncTable, TDWorldVirtualStateSync, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDWorldVirtualStateSync left, TDWorldVirtualStateSync right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldVirtualStateSync left, TDWorldVirtualStateSync right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldVirtualStateSync? left, TDWorldVirtualStateSync? right)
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

	public static bool operator !=(TDWorldVirtualStateSync? left, TDWorldVirtualStateSync? right)
	{
		return !(left == right);
	}
}
