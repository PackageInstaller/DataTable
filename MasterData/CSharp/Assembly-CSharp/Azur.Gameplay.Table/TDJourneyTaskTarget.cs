using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDJourneyTaskTarget
{
	public int rowOffset;

	public int id => TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetInt(rowOffset, 0);

	public string condition => TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString conditionVStr => TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetVString(rowOffset, 1);

	public int targetParam => TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("journey_task_target", TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("journey_task_target", TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString guideDesc => Singleton<TableMgr>.Instance.GetLangStr("journey_task_target", TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetVString(rowOffset, 6));

	public int jumpId => TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetInt(rowOffset, 7);

	public int traceType => TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetInt(rowOffset, 8);

	public List<int> traceParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetVString(rowOffset, 9));

	public string traceCondition => TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString traceConditionVStr => TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetVString(rowOffset, 10);

	public List<LangString> traceDesc => Singleton<TableMgr>.Instance.GetListLangStr("journey_task_target", TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetVString(rowOffset, 11));

	public string reward => TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString rewardVStr => TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetVString(rowOffset, 12);

	public int completePoint => TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetInt(rowOffset, 13);

	public int hud_special_icon => TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetInt(rowOffset, 14);

	public LangString hud_desc => Singleton<TableMgr>.Instance.GetLangStr("journey_task_target", TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetVString(rowOffset, 15));

	public int isAutoGetReward => TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetInt(rowOffset, 16);

	public int waitNodeId => TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetInt(rowOffset, 17);

	public int guides_jumpid => TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().GetInt(rowOffset, 18);

	public static bool operator ==(TDJourneyTaskTarget left, TDJourneyTaskTarget right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDJourneyTaskTarget left, TDJourneyTaskTarget right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDJourneyTaskTarget? left, TDJourneyTaskTarget? right)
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

	public static bool operator !=(TDJourneyTaskTarget? left, TDJourneyTaskTarget? right)
	{
		return !(left == right);
	}
}
