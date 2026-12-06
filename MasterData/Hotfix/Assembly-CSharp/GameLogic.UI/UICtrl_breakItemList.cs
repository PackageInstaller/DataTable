using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_breakItemList : MonoBehaviour
{
	public Transform uiTrans_addTo;

	private List<UIComponent_item> _listComponent = new List<UIComponent_item>();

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
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	public void RefreshData(List<VectItemIntInt> listData)
	{
		ClearComponent();
		updateUI(listData);
	}

	private void updateUI(List<VectItemIntInt> listData)
	{
		if (listData != null)
		{
			for (int i = 0; i < listData.Count; i++)
			{
				createComponent(listData.get_Item(i).item, listData.get_Item(i).count, listData.get_Item(i).own);
			}
			repositionComponent();
			ResetPanelPosition();
		}
	}

	private void createComponent(GameData_Item itemData, int need, int max)
	{
		if (itemData != null)
		{
			UIComponent_item uIComponent = GLMisc.GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, uiTrans_addTo);
			if (!(uIComponent == null))
			{
				uIComponent.gameObject.name = Name_UIComponent.UIComponent_item + "_(" + itemData.ID + ")";
				uIComponent.RefreshData(itemData);
				uIComponent.RefreshCount(need + "/" + max);
				_listComponent.Add(uIComponent);
			}
		}
	}

	private void repositionComponent()
	{
		int num = 97;
		int num2 = -456;
		int num3 = 264;
		int num4 = 0;
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < _listComponent.Count; i++)
		{
			zero.z = _listComponent.get_Item(i).transform.localPosition.z;
			zero.x = num + i % 1 * num3;
			zero.y = num2 + i / 1 * num4;
			if (_listComponent.get_Item(i).transform.localPosition != zero)
			{
				_listComponent.get_Item(i).transform.localPosition = zero;
			}
		}
	}
}
