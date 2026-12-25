using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreGiftPanelNew : StoreNormalPanel<StoreGiftWareItem, GiftWareItemData>, IStore
{
	public Action<GiftWareItemData> BuyOperation;

	public float m_fRefreshTimer;

	public StoreId m_showStoreId;

	public List<GiftWareItemData> m_itemdts = new List<GiftWareItemData>(32);

	[AutoBind("./ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopScrollRect m_scrollrc;

	[AutoBind("./ItemBgScrollView/Viewport/Content/LineGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goshelvesRoot;

	[AutoBind("./ItemBgScrollView/Viewport/Content/LineGroup/Line", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goshelvesItem;

	[AutoBind("./ItemListScrollView/Viewport/Prefab/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goitemRoot;

	[AutoBind("./ItemListScrollView/Viewport/Prefab/ItemGroup/PackageItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goitem;

	[AutoBind("./BGImages/WheelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_tweenAnimator;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_goitem);
		GameObjectUtility.AddControllerToGameObject<StoreGiftWareItem>(m_goitem);
		Create(m_goshelvesRoot, m_goshelvesItem, m_scrollrc.gameObject, m_goitemRoot, m_goitem, 4, 32, OnItemCreated);
		m_ItemList.SetLoopScroll(m_scrollrc);
		CreateeGeer(new Animator[1] { m_tweenAnimator }, m_scrollrc);
		m_ItemShelvesList.ClearItem();
		for (int i = 0; i < 4; i++)
		{
			m_ItemShelvesList.CreateItem();
		}
		m_scrollrc.onValueChanged.AddListener(OnScrollValueChange);
	}

	private void OnItemCreated(GameObject p1, bool p2)
	{
		if (p2)
		{
			StoreGiftWareItem component = p1.GetComponent<StoreGiftWareItem>();
			component.BuyOperation = OnBuy;
			ScrollItemBaseUIController component2 = p1.GetComponent<ScrollItemBaseUIController>();
			component2.Init(component);
			component2.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component2.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemFill));
			component2.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(component2.EventOnUIItemClick, new Action<UIControllerBase>(component.OnClickBuyButton));
		}
	}

	private void OnItemFill(UIControllerBase p1)
	{
		StoreGiftWareItem storeGiftWareItem = p1 as StoreGiftWareItem;
		ScrollItemBaseUIController component = p1.GetComponent<ScrollItemBaseUIController>();
		if (!(storeGiftWareItem == null) && component.ItemIndex >= 0 && component.ItemIndex < m_itemdts.Count)
		{
			storeGiftWareItem.FillItem(m_itemdts.get_Item(component.ItemIndex));
		}
	}

	private void OnScrollValueChange(Vector2 p1)
	{
		(m_goshelvesRoot.transform as RectTransform).anchoredPosition = m_scrollrc.content.anchoredPosition;
	}

	public void UpdateContent(StoreId p1)
	{
		gameObject.SetActiveSafely(p2: true);
		OnSelectStore(p1);
	}

	public void OnSelectStore(StoreId p1)
	{
		m_showStoreId = p1;
		UpdateView();
	}

	public override void OnRefresh()
	{
		UpdateView();
	}

	public override void SelectGoods(int p1)
	{
		for (int i = 0; i < m_itemdts.Count; i++)
		{
			GiftWareItemData obj = m_itemdts.get_Item(i);
			if (obj.IsFixStoreItem)
			{
				if (obj.ItemGold.storeitemId == p1)
				{
					BuyOperation(obj);
					break;
				}
			}
			else if (obj.ItemCfg != null && obj.ItemCfg.ID == p1 && obj.CanBuy)
			{
				BuyOperation(obj);
				break;
			}
		}
	}

	public static StoreId GetFixedStoreIdByGift(StoreId p1)
	{
		return p1 switch
		{
			StoreId.StoreId_SpGift => StoreId.StoreId_GiftFree, 
			StoreId.StoreId_LevelGift => StoreId.StoreId_LevelGiftFree, 
			StoreId.StoreId_NewPlayerLimitGift => StoreId.StoreId_NewPlayerLimitGiftFree, 
			_ => StoreId.StoreId_None, 
		};
	}

	public void UpdateView()
	{
		m_fRefreshTimer = 0f;
		Dictionary<int, ConfigDataGiftStoreItemInfo> allConfigDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo();
		DateTime currServerTime = PlayerContext.GetCurrServerTime();
		m_itemdts.Clear();
		Debug.Log("[StoreGiftPanel] UpdateView " + m_showStoreId);
		StoreId fixedStoreIdByGift = GetFixedStoreIdByGift(m_showStoreId);
		if (fixedStoreIdByGift != StoreId.StoreId_None)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024fvD((int)fixedStoreIdByGift);
			if (fixedStore != null)
			{
				foreach (FixedStoreItem item in fixedStore._0024qIb())
				{
					if (StoreGoldPanel.IsShouldShow(item))
					{
						m_itemdts.Add(new GiftWareItemData
						{
							ItemCfg = null,
							StoreItem = null,
							ItemGold = new GoldWareItemData
							{
								currencyType = item._0024tib(),
								info = item._0024Sib(),
								price = item._0024Tib(currServerTime),
								storeitemId = item._0024sib(),
								storeitemIdx = m_itemdts.Count,
								showrefresh = item._0024DIb(),
								refreshTime = item._0024eIb(),
								limittimes = item._0024Zib(),
								maxtimes = item._0024aIb(),
								refreshType = item.RefreshType,
								resetParam = item.ResetParam,
								lockedType = item.LockType,
								lockParam1 = item._0024jIb(),
								lockLevel = item._0024JIb(),
								normalprice = item._0024zib(),
								hasdiscount = item._0024Vib(currServerTime),
								itemrandom = null,
								itemfix = item
							}
						});
					}
				}
			}
		}
		foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item2 in allConfigDataGiftStoreItemInfo)
		{
			ConfigDataGiftStoreItemInfo value = item2.Value;
			bool flag = value.GiftType == GiftType.GiftType_Item || value.GiftType == GiftType.GiftType_BackFlow || value.GiftType == GiftType.GiftType_Collection;
			if (((value.StoreId == m_showStoreId) & flag) && GameDoPay.CheckGoods(value.CommodityID))
			{
				GiftStoreItem giftStoreItem = PlayerContext.GamePlayer._0024nae(value.ID);
				if (StoreGiftPanel.IsValidGiftGood(value, giftStoreItem, currServerTime, value.StoreId == StoreId.StoreId_NewPlayerLimitGift))
				{
					m_itemdts.Add(new GiftWareItemData
					{
						ItemCfg = value,
						StoreItem = giftStoreItem
					});
				}
			}
		}
		if (m_showStoreId == StoreId.StoreId_LevelGift)
		{
			m_itemdts.Sort(SortForLevelGift);
		}
		else if (m_showStoreId == StoreId.StoreId_NewPlayerLimitGift)
		{
			m_itemdts.Sort(NewPlayerGiftUtility.SortForNewPlayerLimitGift);
		}
		else
		{
			m_itemdts.Sort(SortDefault);
		}
		m_scrollrc.totalCount = m_itemdts.Count;
		m_scrollrc.RefillCells();
		if (OnStoreChange != null)
		{
			OnStoreChange(this);
		}
	}

	public int SortDefault(GiftWareItemData p1, GiftWareItemData p2)
	{
		if (p1.IsFixStoreItem && p2.IsFixStoreItem)
		{
			return p1.ItemGold.storeitemIdx - p2.ItemGold.storeitemIdx;
		}
		if (p1.IsFixStoreItem)
		{
			return -1;
		}
		if (p2.IsFixStoreItem)
		{
			return 1;
		}
		ConfigDataGiftStoreItemInfo p3 = null;
		GiftStoreItem p4 = null;
		DateTime currServerTime = PlayerContext.GetCurrServerTime();
		bool flag = StoreGiftWareItem.IsGiftItemSellOut(p1.StoreItem, p1.ItemCfg, ref p3, ref p4) || !(p1.EndSaleTime > currServerTime);
		bool flag2 = StoreGiftWareItem.IsGiftItemSellOut(p2.StoreItem, p2.ItemCfg, ref p3, ref p4) || !(p2.EndSaleTime > currServerTime);
		if (flag && !flag2)
		{
			return 1;
		}
		if (!flag & flag2)
		{
			return -1;
		}
		int num = p1.Sort - p2.Sort;
		if (num != 0)
		{
			return num;
		}
		return p1.ItemCfg.ID - p2.ItemCfg.ID;
	}

	public int SortForLevelGift(GiftWareItemData p1, GiftWareItemData p2)
	{
		int playerBuyMinLevel = p1.PlayerBuyMinLevel;
		int playerBuyMinLevel2 = p2.PlayerBuyMinLevel;
		if (playerBuyMinLevel != playerBuyMinLevel2)
		{
			return playerBuyMinLevel.CompareTo(playerBuyMinLevel2);
		}
		int num = ((!(p1.Price <= 0.0)) ? 1 : 0);
		int num2 = ((!(p2.Price <= 0.0)) ? 1 : 0);
		if (num != num2)
		{
			return num.CompareTo(num2);
		}
		int sort = p1.Sort;
		int sort2 = p2.Sort;
		if (sort != sort2)
		{
			return sort.CompareTo(sort2);
		}
		int num3 = (p1.IsFixStoreItem ? p1.ItemGold.itemfix.Cfg.ID : p1.ItemCfg.ID);
		int value = (p2.IsFixStoreItem ? p2.ItemGold.itemfix.Cfg.ID : p2.ItemCfg.ID);
		return num3.CompareTo(value);
	}

	public void OnBuy(StoreGiftWareItem p1)
	{
		if (BuyOperation != null)
		{
			BuyOperation(p1.m_data);
		}
	}

	public bool HasValidGoods(int p1, ref string p2)
	{
		return false;
	}

	public StoreId GetStoreID()
	{
		return m_showStoreId;
	}

	public int GoodsCount()
	{
		return m_itemdts.Count;
	}

	public void LateUpdate()
	{
		if (m_showStoreId == StoreId.StoreId_SpGift)
		{
			return;
		}
		if (m_fRefreshTimer > 0f)
		{
			m_fRefreshTimer -= Time.deltaTime;
			if (m_fRefreshTimer <= 0f)
			{
				UpdateView();
			}
			return;
		}
		foreach (StoreGiftWareItem showItem in m_ItemList.GetShowItemList())
		{
			if (showItem.m_bWaitRefresh)
			{
				m_fRefreshTimer = 1f;
				break;
			}
		}
	}
}
