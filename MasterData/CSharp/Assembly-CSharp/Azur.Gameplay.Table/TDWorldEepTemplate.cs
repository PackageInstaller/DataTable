using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Filter;
using Azur.Gameplay.Range;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.Table;

public struct TDWorldEepTemplate
{
	public int rowOffset;

	public RangeData triggerData
	{
		get
		{
			Dictionary<int, RangeData> triggerDataCache = TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().TriggerDataCache;
			if (!triggerDataCache.TryGetValue(rowOffset, out var value))
			{
				value = new RangeData();
				value.Deserialize(triggerParam);
				triggerDataCache.set_Item(rowOffset, value);
			}
			return value;
		}
	}

	public ConditionData eepConditionData
	{
		get
		{
			Dictionary<int, ConditionData> conditionDataCache = TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().ConditionDataCache;
			if (!conditionDataCache.TryGetValue(rowOffset, out var value))
			{
				value = ConditionDataParser.ParseListList(condition);
				conditionDataCache.set_Item(rowOffset, value);
			}
			return value;
		}
	}

	public FilterRulesData<FilterTemplateData> filterRulesData
	{
		get
		{
			Dictionary<int, FilterRulesData<FilterTemplateData>> filterRulesDataCache = TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().FilterRulesDataCache;
			if (!filterRulesDataCache.TryGetValue(rowOffset, out var value))
			{
				value = new FilterRulesData<FilterTemplateData>();
				value.Deserialize(filterRules);
				filterRulesDataCache.set_Item(rowOffset, value);
			}
			return value;
		}
	}

	public List<Vector3> PositionList
	{
		get
		{
			Dictionary<int, List<Vector3>> positionListCache = TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().PositionListCache;
			if (!positionListCache.TryGetValue(rowOffset, out var value))
			{
				value = new List<Vector3>();
				List<List<float>> retList = AzurCollectionPool<List<List<float>>, List<float>>.Get();
				retList.Clear();
				positionList.ToListList(ref retList);
				for (int i = 0; i < retList.Count; i++)
				{
					List<float> list = retList.get_Item(i);
					if (list.Count == 3)
					{
						value.Add(new Vector3(list.get_Item(0), list.get_Item(1), list.get_Item(2)));
					}
				}
				positionListCache.set_Item(rowOffset, value);
				retList.Clear();
				AzurCollectionPool<List<List<float>>, List<float>>.Release(retList);
			}
			return value;
		}
	}

	public int id => TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> dropID => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().GetVString(rowOffset, 1));

	public int triggerProbability => TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().GetInt(rowOffset, 2);

	public int failAddProbability => TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().GetInt(rowOffset, 3);

	public int overtime => TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().GetInt(rowOffset, 4);

	public List<int> randomStartStep => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> triggerParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().GetVString(rowOffset, 6));

	public string condition => TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString conditionVStr => TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().GetVString(rowOffset, 7);

	public string filterRules => TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString filterRulesVStr => TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().GetVString(rowOffset, 8);

	public string positionList => TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString positionListVStr => TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().GetVString(rowOffset, 9);

	public int stepMax => TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().GetInt(rowOffset, 10);

	public int jumpStep => TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetInstance().GetInt(rowOffset, 11);

	public static bool operator ==(TDWorldEepTemplate left, TDWorldEepTemplate right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldEepTemplate left, TDWorldEepTemplate right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldEepTemplate? left, TDWorldEepTemplate? right)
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

	public static bool operator !=(TDWorldEepTemplate? left, TDWorldEepTemplate? right)
	{
		return !(left == right);
	}
}
