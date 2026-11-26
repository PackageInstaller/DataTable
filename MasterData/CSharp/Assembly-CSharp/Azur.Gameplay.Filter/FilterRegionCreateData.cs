using Azur.Gameplay.Range;
using Lens.Framework;

namespace Azur.Gameplay.Filter;

public class FilterRegionCreateData : IClass
{
	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	public BaseRangeCreateData rangeCreateData { get; set; }

	void IClass.OnReset()
	{
		if (rangeCreateData != null)
		{
			ClassManager.Free(rangeCreateData);
			rangeCreateData = null;
		}
	}

	public FilterRegionLogic CreateLogic()
	{
		FilterRegionLogic filterRegionLogic = ClassManager.Get<FilterRegionLogic>();
		filterRegionLogic.rangeLogic = rangeCreateData.CreateLogic();
		return filterRegionLogic;
	}
}
