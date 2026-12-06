using System;
using System.Collections.Generic;
using GameLogic.UI;

namespace GameLogic.Model;

public class StampFilterData : FilterData
{
	public StampFilterData(SortType[] arrType, FiltType[] arrFilter, Action actionSort, Action actionFilt)
		: base(arrType, arrFilter, actionSort, actionFilt)
	{
	}

	protected override void ResetData()
	{
		_order = SortOrder.Descend;
		SetType(SortType.Star);
		foreach (List<int> value in _dictFilter.Values)
		{
			value?.Clear();
		}
	}
}
