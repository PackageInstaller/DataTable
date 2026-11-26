using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSkillTuningPerformanceTable : TDBaseTable<TDSkillTuningPerformanceTable, TDSkillTuningPerformance, int>
{
	private static Dictionary<(int, int), TDSkillTuningPerformance> s_SkillIdSubSkillIdMap;

	private static Dictionary<int, List<TDSkillTuningPerformance>> s_SkillIdMap;

	protected override string tableName => "skill_tuning_performance";

	protected override string fingerprint => "14e937d9a381043b43e773f96091514c";

	private static void TryInitMaps()
	{
		if (s_SkillIdSubSkillIdMap != null)
		{
			return;
		}
		s_SkillIdSubSkillIdMap = new Dictionary<(int, int), TDSkillTuningPerformance>();
		s_SkillIdMap = new Dictionary<int, List<TDSkillTuningPerformance>>();
		foreach (KeyValuePair<int, TDSkillTuningPerformance> item in TDBaseTable<TDSkillTuningPerformanceTable, TDSkillTuningPerformance, int>.GetInstance())
		{
			TDSkillTuningPerformance value = item.Value;
			s_SkillIdSubSkillIdMap.set_Item((value.skillId, value.subSkillID), value);
			if (!s_SkillIdMap.TryGetValue(value.skillId, out var value2))
			{
				value2 = new List<TDSkillTuningPerformance>();
				s_SkillIdMap.set_Item(value.skillId, value2);
			}
			value2.Add(value);
		}
	}

	public static TDSkillTuningPerformance? GetBySkillIdAndSubSkillID(int skillId, int subSkillID)
	{
		TryInitMaps();
		if (s_SkillIdSubSkillIdMap.TryGetValue((skillId, subSkillID), out var value))
		{
			return value;
		}
		return null;
	}

	public static List<TDSkillTuningPerformance> GetAllBySkillId(int skillId)
	{
		TryInitMaps();
		if (s_SkillIdMap.TryGetValue(skillId, out var value))
		{
			return value;
		}
		return null;
	}

	protected override TDSkillTuningPerformance OnGenData(TDSkillTuningPerformance data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "skillId", 1 },
			{ "subSkillID", 2 },
			{ "tuningCost", 3 },
			{ "triggerMode", 4 },
			{ "UIperformance", 5 }
		};
	}
}
