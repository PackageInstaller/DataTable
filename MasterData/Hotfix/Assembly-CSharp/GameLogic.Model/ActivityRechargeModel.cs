using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using UnityEngine;

namespace GameLogic.Model;

public class ActivityRechargeModel : IDataModel
{
	private int _pageIndex;

	private CommonActivityData _activity;

	private List<GameData_ActivityShopPayExt> _listAll = new List<GameData_ActivityShopPayExt>();

	private List<(int, int, int)> _listState = new List<(int, int, int)>();

	public int ActivityId { get; set; }

	public int Recharge { get; set; }

	public int PageIndex
	{
		get
		{
			return _pageIndex;
		}
		set
		{
			if (value < 0 || MaxPage == 0)
			{
				_pageIndex = 0;
			}
			else if (value >= MaxPage)
			{
				_pageIndex = MaxPage - 1;
			}
			else
			{
				_pageIndex = value;
			}
		}
	}

	public CommonActivityData Activity => _activity;

	public int MaxPage => (int)Mathf.Ceil((float)_listAll.Count / (float)UIPop_ActivityRecharge.PANEL_COUNT);

	public void InitData(CommonActivityData activity)
	{
		Recharge = 0;
		PageIndex = 0;
		_activity = activity;
		_listAll.Clear();
		_listState.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_ActivityShopPayExt> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).ActivityId > 0 && dataList.get_Item(i).ActivityId == ActivityId)
			{
				_listAll.Add(dataList.get_Item(i));
			}
		}
		_listAll.Sort((GameData_ActivityShopPayExt a, GameData_ActivityShopPayExt b) => a.Stage - b.Stage);
		for (int num = 0; num < _listAll.Count; num++)
		{
			_listState.Add((_listAll.get_Item(num).ID, _listAll.get_Item(num).Amount_CNY, 0));
		}
	}

	public List<GameData_ActivityShopPayExt> GetCurrentData()
	{
		List<GameData_ActivityShopPayExt> list = new List<GameData_ActivityShopPayExt>();
		for (int i = 0; i < UIPop_ActivityRecharge.PANEL_COUNT; i++)
		{
			int num = PageIndex * UIPop_ActivityRecharge.PANEL_COUNT + i;
			if (num < _listAll.Count)
			{
				list.Add(_listAll.get_Item(num));
			}
		}
		return list;
	}

	public GameData_ActivityShopPayExt GetStageData(int index)
	{
		GameData_ActivityShopPayExt result = null;
		int num = PageIndex * UIPop_ActivityRecharge.PANEL_COUNT + index;
		if (num >= 0 && num < _listAll.Count)
		{
			result = _listAll.get_Item(num);
		}
		return result;
	}

	public void SetAllState(int[] arrGot)
	{
		for (int i = 0; i < _listState.Count; i++)
		{
			(int, int, int) tuple = _listState.get_Item(i);
			if (arrGot.ArrayContains(tuple.Item1))
			{
				_listState.set_Item(i, (tuple.Item1, tuple.Item2, 2));
			}
			else if (Recharge >= tuple.Item2)
			{
				_listState.set_Item(i, (tuple.Item1, tuple.Item2, 1));
			}
			else
			{
				_listState.set_Item(i, (tuple.Item1, tuple.Item2, 0));
			}
		}
	}

	public void SetState(int id, int state)
	{
		for (int i = 0; i < _listState.Count; i++)
		{
			(int, int, int) tuple = _listState.get_Item(i);
			if (tuple.Item1 == id)
			{
				_listState.set_Item(i, (id, tuple.Item2, state));
				break;
			}
		}
	}

	public List<int> GetCurrentState()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < UIPop_ActivityRecharge.PANEL_COUNT; i++)
		{
			int num = PageIndex * UIPop_ActivityRecharge.PANEL_COUNT + i;
			if (num < _listState.Count)
			{
				list.Add(_listState.get_Item(num).Item3);
			}
		}
		return list;
	}

	public void Dispose()
	{
		ActivityId = 0;
		Recharge = 0;
		PageIndex = 0;
		_listAll.Clear();
		_listAll = null;
		_activity = null;
	}

	public void Reset()
	{
	}
}
