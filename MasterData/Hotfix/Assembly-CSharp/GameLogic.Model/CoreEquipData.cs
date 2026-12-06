using System;
using System.Collections.Generic;
using GameLogic.Helper;
using GameLogic.UI;

namespace GameLogic.Model;

public class CoreEquipData : FilterData
{
	public CoreEquipData(SortType[] arrType, FiltType[] arrFilter, Action actionSort, Action actionFilt)
		: base(arrType, arrFilter, actionSort, actionFilt)
	{
	}

	protected override void ResetData()
	{
		_order = SortOrder.Descend;
		SetType(SortType.Level);
		SetHidelSpecial(isShowSpecialTips: true, init: false, GLMisc.StringText("UI_CoreText20"));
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
