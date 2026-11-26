using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDTaskTrigger
{
	public int rowOffset;

	public int id => TDBaseTable<TDTaskTriggerTable, TDTaskTrigger, int>.GetInstance().GetInt(rowOffset, 0);

	public string triggerCondition => TDBaseTable<TDTaskTriggerTable, TDTaskTrigger, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString triggerConditionVStr => TDBaseTable<TDTaskTriggerTable, TDTaskTrigger, int>.GetInstance().GetVString(rowOffset, 1);

	public List<int> taskId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDTaskTriggerTable, TDTaskTrigger, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDTaskTrigger left, TDTaskTrigger right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTaskTrigger left, TDTaskTrigger right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTaskTrigger? left, TDTaskTrigger? right)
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

	public static bool operator !=(TDTaskTrigger? left, TDTaskTrigger? right)
	{
		return !(left == right);
	}
}
