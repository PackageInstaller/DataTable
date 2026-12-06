using System;
using System.Collections.Generic;
using GameLogic.UI;

namespace GameLogic.Model;

public class GrowupFilterData : FilterData
{
	public GrowupFilterData(SortType[] arrType, FiltType[] arrFilter, Action actionSort, Action actionFilt)
		: base(arrType, arrFilter, actionSort, actionFilt)
	{
	}

	protected override void ResetData()
	{
		_order = SortOrder.Descend;
		SetType(SortType.Power);
		foreach (List<int> value in _dictFilter.Values)
		{
			value?.Clear();
		}
	}

	public void OuterSetOrder()
	{
		SetType(CurrentType);
	}
}
