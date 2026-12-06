using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class DList_BackPackItem : DynamicListBase
{
	private List<CompWeaponData> _compItemData;

	private List<CompItemData> _showItemData = new List<CompItemData>();

	private List<long> _selectList = new List<long>();

	private UIComponent_item _uiComponentCore;

	private bool _useItemData;

	[Header("有道具")]
	public GameObject uiObj_own;

	[Header("物品数量")]
	public UILabel uiLabel_count;

	public override void InitList()
	{
		GLMisc.SetActive(uiObj_own, in_enable: true);
		int num = (_useItemData ? _showItemData.Count : _compItemData.Count);
		InitList(num);
		uiLabel_count.text = string.Format(Localization.Get("UI_PackageWeaponCount"), num);
	}

	public void PreSetItemData(List<CompWeaponData> compWeaponData)
	{
		_showItemData.Clear();
		_selectList.Clear();
		_compItemData = compWeaponData;
		_useItemData = false;
	}

	public void PreSetItemData(List<CompItemData> compItemData)
	{
		_showItemData = compItemData;
		_selectList.Clear();
		_compItemData = null;
		_useItemData = true;
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			int num = startData + i;
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			gameObject.name = "UIComponent_Gift_" + i + "(Clone)";
			UIComponent_item item = gameObject.GetComponent<UIComponent_item>();
			if (item == null)
			{
				item = gameObject.AddComponent<UIComponent_item>();
			}
			int num2 = Mathf.CeilToInt(uiPanel.GetViewSize().y / rowSpace) * column;
			int num3 = (_useItemData ? _showItemData.Count : _compItemData.Count);
			if (num < 0 || (num3 <= num2 && num >= num2))
			{
				GLMisc.SetActive(gameObject, in_enable: false);
				continue;
			}
			GLMisc.SetActive(gameObject, in_enable: true);
			item.Reset();
			if (_useItemData)
			{
				CompItemData itemData = new CompItemData(null);
				if (num < _showItemData.Count)
				{
					itemData = _showItemData.get_Item(num);
				}
				if (itemData.Proto != null)
				{
					item.ShowBlank(isShow: false);
					item.RefreshData(itemData, (GameObject o) =>
					{
						ClickEventItem(itemData, item, o);
					});
				}
				else
				{
					item.ShowBlank(isShow: true);
				}
				continue;
			}
			CompWeaponData data = new CompWeaponData(null);
			if (num < _compItemData.Count)
			{
				data = _compItemData.get_Item(num);
			}
			if (data.Proto != null)
			{
				item.ShowBlank(isShow: false);
				item.RefreshData(data, (GameObject o) =>
				{
					ClickEvent(data, item, o);
				});
			}
			else
			{
				item.ShowBlank(isShow: true);
			}
		}
	}

	private void ClickEvent(CompWeaponData data, UIComponent_item item, GameObject c)
	{
		_uiComponentCore = item;
		CommonUI.ShowCoreTips(data, null, TipsType.Package);
	}

	private void ClickEventItem(CompItemData data, UIComponent_item item, GameObject c)
	{
		_uiComponentCore = item;
		CommonUI.ShowCommonItemTips(data.Proto, null, TipsType.Package);
	}

	public void RefreshLock()
	{
		if (_uiComponentCore != null)
		{
			_uiComponentCore.ExchangeLock();
		}
	}
}
