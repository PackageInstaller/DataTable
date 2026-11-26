using System;

namespace Azur.Gameplay.Filter;

[Serializable]
public class FilterInstanceData : BaseFilterData
{
	public FilterInstanceData()
	{
		filterRegionData = new FilterRegionData(isTemplate: false);
		filterTargetData = new FilterTargetData(isTemplate: false);
		filterCollectionData = new FilterCollectionData(isTemplate: false);
	}
}
