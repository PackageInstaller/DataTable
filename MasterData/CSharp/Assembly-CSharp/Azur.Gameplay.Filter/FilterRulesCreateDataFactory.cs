using Azur.Gameplay.Log;
using Azur.Gameplay.Range;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.Filter;

public static class FilterRulesCreateDataFactory
{
	public static FilterRulesCreateData MakeCreateData(Vector3 position, Quaternion rotation, RangeData associatedRangeData, FilterRulesData<FilterInstanceData> instanceData, FilterRulesData<FilterTemplateData> templateData)
	{
		if (instanceData == null || instanceData.useTemplate)
		{
			return MakeCreateDataWithTemplate(position, rotation, associatedRangeData, templateData);
		}
		FilterRulesCreateData filterRulesCreateData = ClassManager.Get<FilterRulesCreateData>();
		int count = instanceData.filterDataList.Count;
		int num = templateData?.filterDataList.Count ?? 0;
		for (int i = 0; i < count; i++)
		{
			FilterInstanceData instanceData2 = instanceData.filterDataList.get_Item(i);
			FilterTemplateData templateData2 = ((i < num) ? templateData.filterDataList.get_Item(i) : null);
			filterRulesCreateData.filterCreateDataList.Add(FilterCreateDataFactory.MakeCreateData(position, rotation, associatedRangeData, instanceData2, templateData2));
		}
		return filterRulesCreateData;
	}

	public static FilterRulesCreateData MakeCreateDataWithTemplate(Vector3 position, Quaternion rotation, RangeData associatedRangeData, FilterRulesData<FilterTemplateData> templateData)
	{
		if (templateData == null)
		{
			MJLog.LogError("Make FilterRulesCreateData Failed. No Valid Data.", ELogModule.World);
			return null;
		}
		FilterRulesCreateData filterRulesCreateData = ClassManager.Get<FilterRulesCreateData>();
		foreach (FilterTemplateData filterData in templateData.filterDataList)
		{
			filterRulesCreateData.filterCreateDataList.Add(FilterCreateDataFactory.MakeCreateDataWithTemplate(position, rotation, associatedRangeData, filterData));
		}
		return filterRulesCreateData;
	}
}
