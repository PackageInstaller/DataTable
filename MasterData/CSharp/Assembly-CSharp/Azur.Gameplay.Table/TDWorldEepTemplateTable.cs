using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Filter;
using Azur.Gameplay.Range;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDWorldEepTemplateTable : TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>
{
	private readonly Dictionary<int, RangeData> m_TriggerDataCache = new Dictionary<int, RangeData>();

	private readonly Dictionary<int, ConditionData> m_ConditionDataCache = new Dictionary<int, ConditionData>();

	private readonly Dictionary<int, FilterRulesData<FilterTemplateData>> m_FilterRulesDataCache = new Dictionary<int, FilterRulesData<FilterTemplateData>>();

	private readonly Dictionary<int, List<Vector3>> m_PositionListCache = new Dictionary<int, List<Vector3>>();

	internal Dictionary<int, RangeData> TriggerDataCache => m_TriggerDataCache;

	internal Dictionary<int, ConditionData> ConditionDataCache => m_ConditionDataCache;

	internal Dictionary<int, FilterRulesData<FilterTemplateData>> FilterRulesDataCache => m_FilterRulesDataCache;

	internal Dictionary<int, List<Vector3>> PositionListCache => m_PositionListCache;

	protected override string tableName => "world_eep_template";

	protected override string fingerprint => "e5beb429d5026da1c7adf95156e25a78";

	protected override void ClearExtend()
	{
		m_TriggerDataCache.Clear();
		m_ConditionDataCache.Clear();
		m_FilterRulesDataCache.Clear();
		m_PositionListCache.Clear();
	}

	protected override TDWorldEepTemplate OnGenData(TDWorldEepTemplate data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "id", 0 },
			{ "dropID", 1 },
			{ "triggerProbability", 2 },
			{ "failAddProbability", 3 },
			{ "overtime", 4 },
			{ "randomStartStep", 5 },
			{ "triggerParam", 6 },
			{ "condition", 7 },
			{ "filterRules", 8 },
			{ "positionList", 9 },
			{ "stepMax", 10 },
			{ "jumpStep", 11 }
		};
	}
}
