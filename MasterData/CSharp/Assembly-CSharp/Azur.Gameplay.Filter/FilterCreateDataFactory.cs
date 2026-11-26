using Azur.Gameplay.Log;
using Azur.Gameplay.Range;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.Filter;

public static class FilterCreateDataFactory
{
	public static FilterCreateData MakeCreateData(Vector3 position, Quaternion rotation, RangeData associatedRangeData, FilterInstanceData instanceData, FilterTemplateData templateData)
	{
		if (instanceData == null)
		{
			return MakeCreateDataWithTemplate(position, rotation, associatedRangeData, templateData);
		}
		FilterCreateData filterCreateData = ClassManager.Get<FilterCreateData>();
		filterCreateData.regionCreateData = FilterRegionCreateDataFactory.MakeCreateData(position, rotation, associatedRangeData, instanceData.filterRegionData, templateData?.filterRegionData);
		filterCreateData.targetCreateData = FilterTargetCreateDataFactory.MakeCreateData(instanceData.filterTargetData, templateData?.filterTargetData);
		filterCreateData.collectionCreateData = FilterCollectionCreateDataFactory.MakeCreateData(instanceData.filterCollectionData, templateData?.filterCollectionData);
		return filterCreateData;
	}

	public static FilterCreateData MakeCreateDataWithTemplate(Vector3 position, Quaternion rotation, RangeData associatedRangeData, FilterTemplateData templateData)
	{
		if (templateData == null)
		{
			MJLog.LogError("Make FilterCreateData Failed. No Valid Data.", ELogModule.World);
			return null;
		}
		FilterCreateData filterCreateData = ClassManager.Get<FilterCreateData>();
		filterCreateData.regionCreateData = FilterRegionCreateDataFactory.MakeCreateDataWithTemplate(position, rotation, associatedRangeData, templateData.filterRegionData);
		filterCreateData.targetCreateData = FilterTargetCreateDataFactory.MakeCreateData(templateData.filterTargetData);
		filterCreateData.collectionCreateData = FilterCollectionCreateDataFactory.MakeCreateData(templateData.filterCollectionData);
		return filterCreateData;
	}
}
