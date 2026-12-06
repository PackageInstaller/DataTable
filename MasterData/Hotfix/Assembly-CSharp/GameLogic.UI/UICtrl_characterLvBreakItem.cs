using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_characterLvBreakItem : MonoBehaviour
{
	private static readonly int _NUMBER_PER_LINE = int.MaxValue;

	private static readonly int _STEP_X = 210;

	private static readonly int _STEP_Y = 0;

	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	private List<UIComponent_buddyBreakItem> _listComponent = new List<UIComponent_buddyBreakItem>();

	public void ResetPanelPosition()
	{
		UIPanel component = GetComponent<UIPanel>();
		if (component != null)
		{
			GLMisc.ResetDraggablePanelPosition_hori(component);
		}
	}

	public void RefreshData(List<VecInt2> in_listNeed)
	{
		ResetPanelPosition();
		ClearComponent();
		updateUI(in_listNeed);
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	public bool IsNeedFullfilled()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			if (!_listComponent.get_Item(i).IsNeedFullfilled())
			{
				return false;
			}
		}
		return true;
	}

	private void updateUI(List<VecInt2> in_listNeed)
	{
		if (in_listNeed != null)
		{
			for (int i = 0; i < in_listNeed.Count; i++)
			{
				createComponent(in_listNeed.get_Item(i));
			}
			repositionComponent();
		}
	}

	private void createComponent(VecInt2 in_itemNeed)
	{
		if (!in_itemNeed.Equals(VecInt2.zero))
		{
			UIComponent_buddyBreakItem uIComponent = GLMisc.GetUIComponent<UIComponent_buddyBreakItem>(Name_UIComponent.UIComponent_buddyBreakItem, uiTrans_addTo);
			if (!(uIComponent == null))
			{
				uIComponent.gameObject.name = Name_UIComponent.UIComponent_buddyBreakItem + "_" + in_itemNeed.x + "|" + in_itemNeed.y;
				uIComponent.Init(in_itemNeed.x, in_itemNeed.y);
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
			zero.x = i % _NUMBER_PER_LINE * _STEP_X;
			zero.y = i / _NUMBER_PER_LINE * _STEP_Y;
			if (_listComponent.get_Item(i).transform.localPosition != zero)
			{
				_listComponent.get_Item(i).transform.localPosition = zero;
			}
		}
	}
}
