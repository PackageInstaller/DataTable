using Lens.Framework;

namespace Azur.Gameplay.Filter;

public class FilterCreateData : IClass
{
	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	public FilterRegionCreateData regionCreateData { get; set; }

	public BaseFilterTargetCreateData targetCreateData { get; set; }

	public BaseFilterCollectionCreateData collectionCreateData { get; set; }

	void IClass.OnReset()
	{
		if (regionCreateData != null)
		{
			ClassManager.Free(regionCreateData);
			regionCreateData = null;
		}
		if (targetCreateData != null)
		{
			ClassManager.Free(targetCreateData);
			targetCreateData = null;
		}
		if (collectionCreateData != null)
		{
			ClassManager.Free(collectionCreateData);
			collectionCreateData = null;
		}
	}

	public FilterLogic CreateLogic()
	{
		FilterLogic filterLogic = ClassManager.Get<FilterLogic>();
		filterLogic.regionLogic = regionCreateData.CreateLogic();
		filterLogic.targetLogic = targetCreateData.CreateLogic();
		filterLogic.collectionLogic = collectionCreateData.CreateLogic(filterLogic.CheckTarget);
		return filterLogic;
	}
}
