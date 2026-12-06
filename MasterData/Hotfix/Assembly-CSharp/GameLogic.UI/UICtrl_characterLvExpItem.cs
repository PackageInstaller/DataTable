using System;
using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_characterLvExpItem : MonoBehaviour
{
	private static readonly int _NUMBER_PER_LINE = int.MaxValue;

	private static readonly int _STEP_X = 210;

	private static readonly int _STEP_Y = 0;

	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	private List<UIComponent_expItem> _listComponent = new List<UIComponent_expItem>();

	public List<UIComponent_expItem> ListComponent => _listComponent;

	public void ResetPanelPosition()
	{
		UIPanel component = GetComponent<UIPanel>();
		if (component != null)
		{
			GLMisc.ResetDraggablePanelPosition_hori(component);
		}
	}

	public void RefreshData(List<GameData_Item> in_listItemData, Action<GameObject> in_choose, Action<GameObject> in_reduce, Action<GameObject> in_longPress)
	{
		ResetPanelPosition();
		ClearComponent();
		updateUI(in_listItemData, in_choose, in_reduce, in_longPress);
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	public int GetExpOfChoose()
	{
		int num = 0;
		for (int i = 0; i < _listComponent.Count; i++)
		{
			num += _listComponent.get_Item(i).GetExpOfChoose();
		}
		return num;
	}

	public int GetCoinOfChoose()
	{
		int num = 0;
		for (int i = 0; i < _listComponent.Count; i++)
		{
			num += _listComponent.get_Item(i).GetCoinOfChoose();
		}
		return num;
	}

	public bool IsThingsEnough()
	{
		bool result = true;
		for (int i = 0; i < _listComponent.Count; i++)
		{
			if (!_listComponent.get_Item(i).IsEnough)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public List<VecLongInt> GetChoose()
	{
		List<VecLongInt> list = new List<VecLongInt>();
		for (int i = 0; i < _listComponent.Count; i++)
		{
			UIComponent_expItem uIComponent_expItem = _listComponent.get_Item(i);
			if (uIComponent_expItem.ChooseCount > 0)
			{
				list.Add(new VecLongInt(uIComponent_expItem.ItemId, uIComponent_expItem.ChooseCount));
			}
		}
		return list;
	}

	public void ChooseExpItem(List<VecLongIntInt> in_choosed)
	{
		if (in_choosed == null)
		{
			return;
		}
		for (int i = 0; i < _listComponent.Count; i++)
		{
			UIComponent_expItem uIComponent_expItem = _listComponent.get_Item(i);
			bool flag = false;
			for (int j = 0; j < in_choosed.Count; j++)
			{
				if (uIComponent_expItem.ItemId == in_choosed.get_Item(j).x)
				{
					uIComponent_expItem.CallBack_Choose(in_choosed.get_Item(j).z);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				uIComponent_expItem.CallBack_ChooseReduceToZero();
			}
		}
	}

	private void updateUI(List<GameData_Item> in_listItemData, Action<GameObject> in_choose, Action<GameObject> in_longPress, Action<GameObject> in_reduce)
	{
		if (in_listItemData != null)
		{
			for (int i = 0; i < in_listItemData.Count; i++)
			{
				createComponent(in_listItemData.get_Item(i), in_choose, in_longPress, in_reduce);
			}
			repositionComponent();
		}
	}

	private void createComponent(GameData_Item in_itemData, Action<GameObject> in_choose, Action<GameObject> in_longPress, Action<GameObject> in_reduce)
	{
		if (in_itemData != null)
		{
			UIComponent_expItem uIComponent = GLMisc.GetUIComponent<UIComponent_expItem>(Name_UIComponent.UIComponent_expItem, uiTrans_addTo);
			if (!(uIComponent == null))
			{
				uIComponent.gameObject.name = Name_UIComponent.UIComponent_expItem + "_" + in_itemData.ID;
				uIComponent.Init(in_itemData, in_choose, in_longPress, in_reduce);
				_listComponent.Add(uIComponent);
			}
		}
	}

	private void repositionComponent()
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < _listComponent.Count; i++)
		{
			zero.z = _listComponent.get_Item(i).transform.localPosition.z;
			zero.x = 2 + i % _NUMBER_PER_LINE * _STEP_X;
			zero.y = i / _NUMBER_PER_LINE * _STEP_Y;
			if (_listComponent.get_Item(i).transform.localPosition != zero)
			{
				_listComponent.get_Item(i).transform.localPosition = zero;
			}
		}
	}
}
