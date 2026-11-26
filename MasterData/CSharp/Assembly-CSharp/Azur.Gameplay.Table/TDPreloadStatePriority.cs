using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPreloadStatePriority
{
	public int rowOffset;

	public int id => TDBaseTable<TDPreloadStatePriorityTable, TDPreloadStatePriority, int>.GetInstance().GetInt(rowOffset, 0);

	public List<string> lod0States => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDPreloadStatePriorityTable, TDPreloadStatePriority, int>.GetInstance().GetVString(rowOffset, 1));

	public List<string> lod1States => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDPreloadStatePriorityTable, TDPreloadStatePriority, int>.GetInstance().GetVString(rowOffset, 2));

	public List<string> lod2States => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDPreloadStatePriorityTable, TDPreloadStatePriority, int>.GetInstance().GetVString(rowOffset, 3));

	public List<string> lod3States => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDPreloadStatePriorityTable, TDPreloadStatePriority, int>.GetInstance().GetVString(rowOffset, 4));

	public List<string> lod4States => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDPreloadStatePriorityTable, TDPreloadStatePriority, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDPreloadStatePriority left, TDPreloadStatePriority right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPreloadStatePriority left, TDPreloadStatePriority right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPreloadStatePriority? left, TDPreloadStatePriority? right)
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

	public static bool operator !=(TDPreloadStatePriority? left, TDPreloadStatePriority? right)
	{
		return !(left == right);
	}
}
