using Azur.Gameplay.Range;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.Filter;

public class FilterRegionLogic : IClass
{
	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	public BaseRangeLogic rangeLogic { private get; set; }

	void IClass.OnReset()
	{
		if (rangeLogic != null)
		{
			ClassManager.Free(rangeLogic);
			rangeLogic = null;
		}
	}

	public bool CheckInRegion(Vector3 point, float checkRadius)
	{
		return rangeLogic.CheckInRange(point, checkRadius);
	}
}
