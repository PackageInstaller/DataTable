using System;
using System.Collections.Generic;
using GameLogic.UI;

public class BackPackSuitFilterData : FilterData
{
	public BackPackSuitFilterData(SortType[] arrType, FiltType[] arrFilter, Action actionSort, Action actionFilt)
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
