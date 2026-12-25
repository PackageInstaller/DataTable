using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CusGiftChooseCtrl : UIControllerBase
{
	public Action<int> OnSelItem;

	private UIItemList<CusGiftChooseItemCtrl> m_Items = new UIItemList<CusGiftChooseItemCtrl>();

	[AutoBind("./ScrollView/Viewport/Content/ItemBG1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemPrerab;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_Items.Create(m_itemRoot, m_itemRoot.transform, m_itemPrerab, 5);
	}

	public void ShowItems(List<ItemInfo> p1, int p2)
	{
		m_Items.ClearItem();
		for (int i = 0; i < p1.Count; i++)
		{
			CusGiftChooseItemCtrl cusGiftChooseItemCtrl = m_Items.CreateItem();
			cusGiftChooseItemCtrl.ShowItem(p1.get_Item(i).ItemType, p1.get_Item(i).ItemId, p1.get_Item(i).Count, OnItemClick);
			cusGiftChooseItemCtrl.SetSelect(p2 == i);
		}
	}

	private void OnItemClick(UIControllerBase p1)
	{
		for (int i = 0; i < m_Items.m_ItemList.Count; i++)
		{
			if (p1 == m_Items.m_ItemList.get_Item(i).mItemCtrl)
			{
				m_Items.m_ItemList.get_Item(i).SetSelect(p1: true);
				OnSelItem(i);
			}
			else
			{
				m_Items.m_ItemList.get_Item(i).SetSelect(p1: false);
			}
		}
	}
}
