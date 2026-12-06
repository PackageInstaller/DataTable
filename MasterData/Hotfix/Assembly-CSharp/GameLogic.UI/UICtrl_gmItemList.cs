using System.Collections.Generic;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_gmItemList : MonoBehaviour
{
	private static readonly float _ITEM_START_POS_X = -270f;

	private static readonly float _ITEM_START_POS_Y = 604f;

	private static readonly float _ITEM_OFFSET_X = 540f;

	private static readonly float _ITEM_OFFSET_Y = -300f;

	private static readonly int _NUMBER_PER_LINE = 2;

	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	private List<UIComponent_gmItem> _listGMItem = new List<UIComponent_gmItem>();

	public void ResetPanelPosition()
	{
		UIPanel component = GetComponent<UIPanel>();
		if (component != null)
		{
			GLMisc.ResetDraggablePanelPosition_hori(component);
		}
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listGMItem.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listGMItem.get_Item(i));
		}
		_listGMItem.Clear();
	}

	public void RefreshData(List<GMType> entryList)
	{
		ClearComponent();
		if (entryList != null)
		{
			for (int i = 0; i < entryList.Count; i++)
			{
				createComponent(entryList.get_Item(i));
			}
			repositionComponent();
			ResetPanelPosition();
		}
	}

	private void createComponent(GMType type)
	{
		UIComponent_gmItem uIComponent = GLMisc.GetUIComponent<UIComponent_gmItem>(Name_UIComponent.UIComponent_gmItem, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_gmItem + "_" + _listGMItem.Count;
			uIComponent.RefreshData(type);
			_listGMItem.Add(uIComponent);
		}
	}

	private void repositionComponent()
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < _listGMItem.Count; i++)
		{
			zero.z = _listGMItem.get_Item(i).transform.localPosition.z;
			zero.x = _ITEM_START_POS_X + (float)(i % _NUMBER_PER_LINE) * _ITEM_OFFSET_X;
			zero.y = _ITEM_START_POS_Y + (float)(i / _NUMBER_PER_LINE) * _ITEM_OFFSET_Y;
			if (_listGMItem.get_Item(i).transform.localPosition != zero)
			{
				_listGMItem.get_Item(i).transform.localPosition = zero;
			}
		}
	}
}
