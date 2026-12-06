using System.Collections.Generic;
using Framework.Helper;
using GameLogic;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class DList_PageItem : DynamicListBase
{
	private List<CompItemData> _compItemDatas = new List<CompItemData>();

	private List<BackPackItemType> _packItemType;

	private bool _isQuality;

	[Header("有道具")]
	public GameObject uiObj_own;

	public List<CompItemData> CompItemDatas => _compItemDatas;

	public override void InitList()
	{
		BackPackModel model = Singleton<DataModelManager>.Get().GetModel<BackPackModel>();
		_compItemDatas = new List<CompItemData>();
		model.SetGetDatas(PageLabel.Item);
		_compItemDatas = model.GetFromItemPage(_packItemType);
		GLMisc.SetActive(uiObj_own, in_enable: true);
		SetOrder();
		InitList(_compItemDatas.Count);
	}

	private void SetOrder()
	{
		_compItemDatas.Sort((CompItemData left, CompItemData right) =>
		{
			if (left.Item.rare > right.Item.rare)
			{
				if (!_isQuality)
				{
					return -1;
				}
				return 1;
			}
			if (left.Item.rare == right.Item.rare)
			{
				return 0;
			}
			return (!_isQuality) ? 1 : (-1);
		});
	}

	public void SetQuality(bool isQuality)
	{
		_isQuality = isQuality;
	}

	public void SetPackItemType(List<BackPackItemType> backPackItemType)
	{
		_packItemType = backPackItemType;
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			CompItemData data = new CompItemData(null);
			int num = startData + i;
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			gameObject.name = "UIComponent_Item_" + num + "(Clone)";
			UIComponent_item uIComponent_item = gameObject.GetComponent<UIComponent_item>();
			if (uIComponent_item == null)
			{
				uIComponent_item = gameObject.AddComponent<UIComponent_item>();
			}
			int num2 = Mathf.CeilToInt(uiPanel.GetViewSize().y / rowSpace) * column;
			if (num < 0 || (_compItemDatas.Count <= num2 && num >= num2))
			{
				GLMisc.SetActive(uIComponent_item, in_enable: false);
				continue;
			}
			GLMisc.SetActive(uIComponent_item, in_enable: true);
			uIComponent_item.Reset();
			if (num < _compItemDatas.Count)
			{
				data = _compItemDatas.get_Item(num);
			}
			if (data.Proto != null)
			{
				uIComponent_item.ShowBlank(isShow: false);
				uIComponent_item.RefreshData(data, (GameObject c) =>
				{
					CommonUI.ShowCommonItemTips(data.Proto, null, TipsType.Package);
				});
			}
			else
			{
				uIComponent_item.ShowBlank(isShow: true);
			}
			uIComponent_item.transform.localScale = Vector3.one;
		}
	}
}
