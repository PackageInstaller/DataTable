using System;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class Component_OptionalGiftItem : MonoBehaviour
{
	public UILabel label_itemNum;

	public UILabel label_name;

	public GameObject uiObj_select;

	public Transform trans_item;

	public GameObject uiObj_own;

	private Action _clickAciton;

	private GameData_Item _itemData;

	public int GetItemId()
	{
		if (_itemData != null)
		{
			return _itemData.ID;
		}
		return 0;
	}

	public void RefreshData(GameData_Item itemData, int itemNum, Action clickAciton)
	{
		_clickAciton = clickAciton;
		_itemData = itemData;
		if (_itemData == null)
		{
			return;
		}
		GLMisc.SetText(label_name, _itemData.name);
		GLMisc.SetText(label_itemNum, "x" + itemNum);
		GLMisc.HideAllChild(trans_item);
		UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, trans_item);
		if (uIComponent != null)
		{
			uIComponent.RefreshData(_itemData, 0, () =>
			{
				CommonUI.ShowCommonItemTips(_itemData);
			});
			uIComponent.transform.localPosition = Vector3.zero;
		}
		RefreshOwn();
	}

	private void RefreshOwn()
	{
		GLMisc.SetActive(uiObj_own, in_enable: false);
	}

	public void RefreshSelect(bool isSelect)
	{
		GLMisc.SetActive(uiObj_select, isSelect);
	}

	public void CB_ClickItem()
	{
		_clickAciton?.Invoke();
	}
}
