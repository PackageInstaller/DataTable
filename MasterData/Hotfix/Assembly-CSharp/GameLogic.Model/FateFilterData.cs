using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Model;

public class FateFilterData : FilterData
{
	private List<int> _listAttr = new List<int>();

	public List<int> ListAttr => _listAttr;

	public FateFilterData(SortType[] arrType, FiltType[] arrFilter, Action actionSort, Action actionFilt)
		: base(arrType, arrFilter, actionSort, actionFilt)
	{
		List<CompFate> fateDataList = Singleton<PlayerManager>.Get().Master.FateSystem.FateDataList;
		for (int i = 0; i < fateDataList.Count; i++)
		{
			if (!_listAttr.Contains(fateDataList.get_Item(i).attrType))
			{
				_listAttr.Add(fateDataList.get_Item(i).attrType);
			}
		}
		_listAttr.Sort();
	}

	protected override void ResetData()
	{
		_order = SortOrder.Descend;
		SetType(SortType.None);
		foreach (List<int> value in _dictFilter.Values)
		{
			value?.Clear();
		}
	}

	public override void Dispose()
	{
		base.Dispose();
		_listAttr.Clear();
		_listAttr = null;
	}
}
