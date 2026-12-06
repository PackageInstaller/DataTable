using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.UI;

namespace GameLogic.Model;

public class SuitFilterData : FilterData
{
	public SuitFilterData(SortType[] arrType, FiltType[] arrFilter, Action actionSort, Action actionFilt)
		: base(arrType, arrFilter, actionSort, actionFilt)
	{
	}

	protected override void ResetData()
	{
		_order = SortOrder.Descend;
		SetType(SortType.Power);
		SetStarCount(4);
		foreach (List<int> value in _dictFilter.Values)
		{
			value?.Clear();
		}
		SuitStorageModel suitStorageModel = Singleton<DataModelManager>.Get().ReferModel<SuitStorageModel>();
		if (suitStorageModel != null && _dictFilter.ContainsKey(FiltType.Seat))
		{
			_dictFilter.get_Item(FiltType.Seat).Add(suitStorageModel.CurrentOwnSeat);
		}
	}

	public void OuterSetSeatSingle(int seat)
	{
		SetFilter(FiltType.Seat, seat, single: true);
	}

	public void OuterSetSeats(bool[] seats)
	{
		if (seats == null)
		{
			return;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < seats.Length; i++)
		{
			if (seats[i])
			{
				list.Add(i + 1);
			}
		}
		SetFilter(FiltType.Seat, list);
	}

	public void OuterSetStars(bool[] stars)
	{
		if (stars == null)
		{
			return;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < stars.Length; i++)
		{
			if (stars[i])
			{
				list.Add(i + 1);
			}
		}
		SetFilter(FiltType.Star, list);
	}

	public void OuterSetOrder()
	{
		SetType(CurrentType);
	}
}
