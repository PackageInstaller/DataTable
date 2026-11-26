using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDSkillTuningPerformance
{
	public int rowOffset;

	public int id => TDBaseTable<TDSkillTuningPerformanceTable, TDSkillTuningPerformance, int>.GetInstance().GetInt(rowOffset, 0);

	public int skillId => TDBaseTable<TDSkillTuningPerformanceTable, TDSkillTuningPerformance, int>.GetInstance().GetInt(rowOffset, 1);

	public int subSkillID => TDBaseTable<TDSkillTuningPerformanceTable, TDSkillTuningPerformance, int>.GetInstance().GetInt(rowOffset, 2);

	public Dictionary<int, int> tuningCost => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDSkillTuningPerformanceTable, TDSkillTuningPerformance, int>.GetInstance().GetVString(rowOffset, 3));

	public int triggerMode => TDBaseTable<TDSkillTuningPerformanceTable, TDSkillTuningPerformance, int>.GetInstance().GetInt(rowOffset, 4);

	public int uIperformance => TDBaseTable<TDSkillTuningPerformanceTable, TDSkillTuningPerformance, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDSkillTuningPerformance left, TDSkillTuningPerformance right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSkillTuningPerformance left, TDSkillTuningPerformance right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSkillTuningPerformance? left, TDSkillTuningPerformance? right)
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

	public static bool operator !=(TDSkillTuningPerformance? left, TDSkillTuningPerformance? right)
	{
		return !(left == right);
	}
}
