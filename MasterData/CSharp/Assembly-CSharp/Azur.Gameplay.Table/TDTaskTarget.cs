using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTaskTarget
{
	public int rowOffset;

	public long id => TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetInstance().GetInt64(rowOffset, 0);

	public long stepId => TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetInstance().GetInt64(rowOffset, 1);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("task_target", TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetInstance().GetVString(rowOffset, 2));

	public int param => TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetInstance().GetInt(rowOffset, 3);

	public int descCount => TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetInstance().GetInt(rowOffset, 4);

	public int journeyJump => TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetInstance().GetInt(rowOffset, 5);

	public LangString btnDesc => Singleton<TableMgr>.Instance.GetLangStr("task_target", TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetInstance().GetVString(rowOffset, 6));

	public LangString shortLockText => Singleton<TableMgr>.Instance.GetLangStr("task_target", TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetInstance().GetVString(rowOffset, 7));

	public LangString deliverText => Singleton<TableMgr>.Instance.GetLangStr("task_target", TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetInstance().GetVString(rowOffset, 8));

	public static bool operator ==(TDTaskTarget left, TDTaskTarget right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTaskTarget left, TDTaskTarget right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTaskTarget? left, TDTaskTarget? right)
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

	public static bool operator !=(TDTaskTarget? left, TDTaskTarget? right)
	{
		return !(left == right);
	}
}
