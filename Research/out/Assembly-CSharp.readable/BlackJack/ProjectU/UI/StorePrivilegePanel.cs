using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class StorePrivilegePanel : StoreNormalPanel<StorePrivilegeWareItem, PrivilegeWareItemData>, IStore
{
	private int m_curUpdateDay = -1;

	public Action<StorePrivilegeWareItem> BuyOperation;

	private List<PrivilegeWareItemData> m_itemdts = new List<PrivilegeWareItemData>(10);

	[AutoBind("./MonthCardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goitemRoot;

	[AutoBind("./MonthCardGroup/MonthCardItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goitem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Create(null, null, m_goitemRoot, m_goitemRoot, m_goitem, 0, 4);
	}

	public override void OnRefresh()
	{
		UpdateContent();
	}

	public void UpdateContent()
	{
		gameObject.SetActiveSafely(p2: true);
		Dictionary<int, ConfigDataGiftStoreItemInfo> allConfigDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo();
		m_itemdts.Clear();
		foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item in allConfigDataGiftStoreItemInfo)
		{
			if (item.Value.StoreId == StoreId.StoreId_Privilege)
			{
				m_itemdts.Add(new PrivilegeWareItemData
				{
					ItemCfg = item.Value
				});
			}
		}
		m_itemdts.Sort((PrivilegeWareItemData p1, PrivilegeWareItemData p2) =>
		{
			int num2 = p1.ItemCfg.Sort - p2.ItemCfg.Sort;
			return (num2 != 0) ? num2 : (p1.ItemCfg.ID - p2.ItemCfg.ID);
		});
		FillContent(m_itemdts);
		for (int num = 0; num < m_itemdts.Count; num++)
		{
			m_ItemList.m_ItemList.get_Item(num).BuyOperation = OnBuy;
		}
		m_curUpdateDay = PlayerContext.GetCurrServerTime().DayOfYear;
		if (OnStoreChange != null)
		{
			OnStoreChange(this);
		}
		PlayerContext.GamePlayer._0024yaD(GameFunctionType.GameFunctionType_MonthCard);
		PlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_MonthCard, PlayerContext.GetCurrServerTime().DayOfYear);
		PlayerContext.GamePlayer._0024cAD(GameFunctionType.GameFunctionType_MonthCard);
		PlayerContext.GamePlayer._0024CAD(GameFunctionType.GameFunctionType_MonthCard, 0, new List<int>(ConfigDataLoader.Instance.GetAllConfigDataMonthCardInfo().Keys));
	}

	public void OnBuy(StorePrivilegeWareItem p1)
	{
		if (BuyOperation != null)
		{
			BuyOperation(p1);
		}
	}

	public bool HasValidGoods(int p1, ref string p2)
	{
		return false;
	}

	public StoreId GetStoreID()
	{
		return StoreId.StoreId_Privilege;
	}

	public int GoodsCount()
	{
		return m_ItemList.m_ItemList.Count;
	}

	private void LateUpdate()
	{
		if (m_curUpdateDay >= 0 && m_curUpdateDay != PlayerContext.GetCurrServerTime().DayOfYear)
		{
			UpdateContent();
		}
	}
}
