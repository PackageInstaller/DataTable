using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeLaborCapacity
{
	public int rowOffset;

	public int laborCapacityId => TDBaseTable<TDHomeLaborCapacityTable, TDHomeLaborCapacity, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString laborCapacityName => Singleton<TableMgr>.Instance.GetLangStr("home_labor_capacity", TDBaseTable<TDHomeLaborCapacityTable, TDHomeLaborCapacity, int>.GetInstance().GetVString(rowOffset, 1));

	public int laborType => TDBaseTable<TDHomeLaborCapacityTable, TDHomeLaborCapacity, int>.GetInstance().GetInt(rowOffset, 2);

	public int subBehaviourTree => TDBaseTable<TDHomeLaborCapacityTable, TDHomeLaborCapacity, int>.GetInstance().GetInt(rowOffset, 3);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeLaborCapacityTable, TDHomeLaborCapacity, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] backgroundIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeLaborCapacityTable, TDHomeLaborCapacity, int>.GetInstance().GetVString(rowOffset, 5));

	public string bevTree => TDBaseTable<TDHomeLaborCapacityTable, TDHomeLaborCapacity, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString bevTreeVStr => TDBaseTable<TDHomeLaborCapacityTable, TDHomeLaborCapacity, int>.GetInstance().GetVString(rowOffset, 6);

	public List<int> satietyScore => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeLaborCapacityTable, TDHomeLaborCapacity, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDHomeLaborCapacity left, TDHomeLaborCapacity right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeLaborCapacity left, TDHomeLaborCapacity right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeLaborCapacity? left, TDHomeLaborCapacity? right)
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

	public static bool operator !=(TDHomeLaborCapacity? left, TDHomeLaborCapacity? right)
	{
		return !(left == right);
	}
}
