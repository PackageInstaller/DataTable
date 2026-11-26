using System;

namespace Azur.Gameplay.Filter;

[Serializable]
public class FilterTemplateData : BaseFilterData
{
	public FilterTemplateData()
	{
		filterRegionData = new FilterRegionData(isTemplate: true);
		filterTargetData = new FilterTargetData(isTemplate: true);
		filterCollectionData = new FilterCollectionData(isTemplate: true);
	}
}
