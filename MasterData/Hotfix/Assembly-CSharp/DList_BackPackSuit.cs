using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class DList_BackPackSuit : DynamicListBase
{
	private List<CompSuitData> _suitDatas;

	private UIComponent_item _uiComponentSuit;

	[Header("有道具")]
	public GameObject uiObj_own;

	[Header("物品数量")]
	public UILabel uiLabel_count;

	public void PreInitData(List<CompSuitData> suitDatas)
	{
		_suitDatas = new List<CompSuitData>(suitDatas);
	}

	public override void InitList()
	{
		if (_suitDatas != null)
		{
			GLMisc.SetActive(uiObj_own, in_enable: true);
			InitList(_suitDatas.Count);
			uiLabel_count.text = string.Format(Localization.Get("UI_PackageSuitCount"), _suitDatas.Count);
		}
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			int index = startComponent + i;
			int num = startData + i;
			GameObject gameObject = componentPool.get_Item(index);
			UIComponent_item uIComponent_item = gameObject.GetComponent<UIComponent_item>();
			if (uIComponent_item == null)
			{
				uIComponent_item = gameObject.AddComponent<UIComponent_item>();
			}
			uIComponent_item.Reset();
			int num2 = Mathf.CeilToInt(uiPanel.GetViewSize().y / rowSpace) * column;
			if (num < 0 || (_suitDatas.Count <= num2 && num >= num2))
			{
				GLMisc.SetActive(uIComponent_item, in_enable: false);
				continue;
			}
			GLMisc.SetActive(uIComponent_item, in_enable: true);
			CompSuitData data = new CompSuitData(null);
			if (num < _suitDatas.Count)
			{
				data = _suitDatas.get_Item(num);
			}
			if (data.Proto != null)
			{
				uIComponent_item.ShowBlank(isShow: false);
				uIComponent_item.RefreshData(data, (GameObject o) =>
				{
					ClickSuit(o, data);
				});
				uIComponent_item.RefreshOwn(data.Owner);
			}
			else
			{
				uIComponent_item.ShowBlank(isShow: true);
			}
		}
	}

	private void ClickSuit(GameObject obj, CompSuitData suitData)
	{
		_uiComponentSuit = obj.GetComponent<UIComponent_item>();
		CommonUI.ShowSuitTips(suitData, null, TipsType.Package);
	}

	public void RefreshLock()
	{
		if (_uiComponentSuit != null)
		{
			_uiComponentSuit.ExchangeLock();
		}
	}

	public void RefreshSuitData(long itemId)
	{
		if (itemId == 0L || _suitDatas == null)
		{
			return;
		}
		for (int i = 0; i < componentPool.Count; i++)
		{
			UIComponent_item component = componentPool.get_Item(i).GetComponent<UIComponent_item>();
			int dataIndex = GetDataIndex(componentPool.get_Item(i));
			CompSuitData data = CompSuitData.Default;
			if (dataIndex >= 0 && dataIndex < _suitDatas.Count)
			{
				data = _suitDatas.get_Item(dataIndex);
			}
			if (data.Valid() && data.Proto.itemId == itemId)
			{
				component.RefreshData(data, (GameObject o) =>
				{
					ClickSuit(o, data);
				});
				component.RefreshOwn(data.Owner);
				break;
			}
		}
	}
}
