using System;
using System.Collections.Generic;

namespace GameLogic.UI;

public class ItemReplaceFilterData : FilterData
{
	public ItemReplaceFilterData(SortType[] arrType, FiltType[] arrFilter, Action actionSort, Action actionFilt)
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
