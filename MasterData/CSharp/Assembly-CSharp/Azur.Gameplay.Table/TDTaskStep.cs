using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTaskStep
{
	public int rowOffset;

	public IReadOnlyList<int> mutexSpawnerIdListValue => mutexSpawnerIdList;

	public long id => TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().GetInt64(rowOffset, 0);

	public int taskId => TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().GetInt(rowOffset, 1);

	public int nodeId => TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().GetInt(rowOffset, 2);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("task_step", TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().GetVString(rowOffset, 3));

	public LangString sign => Singleton<TableMgr>.Instance.GetLangStr("task_step", TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().GetVString(rowOffset, 4));

	public string rewardShow => TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().GetVString(rowOffset, 5).value;

	public VString rewardShowVStr => TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().GetVString(rowOffset, 5);

	public int reward => TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().GetInt(rowOffset, 6);

	public int isLimitStep => TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().GetInt(rowOffset, 7);

	public int rewardMain => TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().GetInt(rowOffset, 8);

	public List<int> mutexSpawnerIdList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().GetVString(rowOffset, 9));

	public static bool operator ==(TDTaskStep left, TDTaskStep right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTaskStep left, TDTaskStep right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTaskStep? left, TDTaskStep? right)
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

	public static bool operator !=(TDTaskStep? left, TDTaskStep? right)
	{
		return !(left == right);
	}
}
