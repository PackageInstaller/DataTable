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

	private void OnItemCreated(GameObject _1, bool _1)
	{
		if (_1)
		{
			StoreGiftWareItem component = _1.GetComponent<StoreGiftWareItem>();
			component.BuyOperation = OnBuy;
			ScrollItemBaseUIController component2 = _1.GetComponent<ScrollItemBaseUIController>();
			component2.Init(component);
			component2.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component2.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemFill));
			component2.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(component2.EventOnUIItemClick, new Action<UIControllerBase>(component.OnClickBuyButton));
		}
	}

	private void OnItemFill(UIControllerBase _1)
	{
		StoreGiftWareItem storeGiftWareItem = _1 as StoreGiftWareItem;
		ScrollItemBaseUIController component = _1.GetComponent<ScrollItemBaseUIController>();
		if (!(storeGiftWareItem == null) && component.ItemIndex >= 0 && component.ItemIndex < m_itemdts.Count)
		{
			storeGiftWareItem.FillItem(m_itemdts.get_Item(component.ItemIndex));
		}
	}

	private void OnScrollValueChange(Vector2 _1)
	{
		(m_goshelvesRoot.transform as RectTransform).anchoredPosition = m_scrollrc.content.anchoredPosition;
	}

	public void UpdateContent(StoreId _1)
	{
		gameObject.SetActiveSafely(_1: true);
		OnSelectStore(_1);
	}

	public void OnSelectStore(StoreId _1)
	{
		m_showStoreId = _1;
		UpdateView();
	}

	public override void OnRefresh()
	{
		UpdateView();
	}

	public override void SelectGoods(int _1)
	{
		for (int i = 0; i < m_itemdts.Count; i++)
		{
			GiftWareItemData obj = m_itemdts.get_Item(i);
			if (obj.IsFixStoreItem)
			{
				if (obj.ItemGold.storeitemId == _1)
				{
					BuyOperation(obj);
					break;
				}
			}
			else if (obj.ItemCfg != null && obj.ItemCfg.ID == _1 && obj.CanBuy)
			{
				BuyOperation(obj);
				break;
			}
		}
	}

	public static StoreId GetFixedStoreIdByGift(StoreId _1)
	{
		return _1 switch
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
			FixedStore fixedStore = PlayerContext.GamePlayer._0024duD((int)fixedStoreIdByGift);
			if (fixedStore != null)
			{
				foreach (FixedStoreItem item in fixedStore._0024kib())
				{
					if (StoreGoldPanel.IsShouldShow(item))
					{
						m_itemdts.Add(new GiftWareItemData
						{
							ItemCfg = null,
							StoreItem = null,
							ItemGold = new GoldWareItemData
							{
								currencyType = item._0024nHb(),
								info = item._0024MHb(),
								price = item._0024NHb(currServerTime),
								storeitemId = item._0024mHb(),
								storeitemIdx = m_itemdts.Count,
								showrefresh = item._0024XHb(),
								refreshTime = item._0024yHb(),
								limittimes = item._0024THb(),
								maxtimes = item._0024uHb(),
								refreshType = item.RefreshType,
								resetParam = item.ResetParam,
								lockedType = item.LockType,
								lockParam1 = item._0024dib(),
								lockLevel = item._0024Dib(),
								normalprice = item._0024tHb(),
								hasdiscount = item._0024PHb(currServerTime),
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
				GiftStoreItem giftStoreItem = PlayerContext.GamePlayer._0024lzD(value.ID);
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

	public int SortDefault(GiftWareItemData _1, GiftWareItemData _1)
	{
		if (_1.IsFixStoreItem && _1.IsFixStoreItem)
		{
			return _1.ItemGold.storeitemIdx - _1.ItemGold.storeitemIdx;
		}
		if (_1.IsFixStoreItem)
		{
			return -1;
		}
		if (_1.IsFixStoreItem)
		{
			return 1;
		}
		ConfigDataGiftStoreItemInfo _2 = null;
		GiftStoreItem _3 = null;
		DateTime currServerTime = PlayerContext.GetCurrServerTime();
		bool flag = StoreGiftWareItem.IsGiftItemSellOut(_1.StoreItem, _1.ItemCfg, ref _2, ref _3) || !(_1.EndSaleTime > currServerTime);
		bool flag2 = StoreGiftWareItem.IsGiftItemSellOut(_1.StoreItem, _1.ItemCfg, ref _2, ref _3) || !(_1.EndSaleTime > currServerTime);
		if (flag && !flag2)
		{
			return 1;
		}
		if (!flag & flag2)
		{
			return -1;
		}
		int num = _1.Sort - _1.Sort;
		if (num != 0)
		{
			return num;
		}
		return _1.ItemCfg.ID - _1.ItemCfg.ID;
	}

	public int SortForLevelGift(GiftWareItemData _1, GiftWareItemData _1)
	{
		int playerBuyMinLevel = _1.PlayerBuyMinLevel;
		int playerBuyMinLevel2 = _1.PlayerBuyMinLevel;
		if (playerBuyMinLevel != playerBuyMinLevel2)
		{
			return playerBuyMinLevel.CompareTo(playerBuyMinLevel2);
		}
		int num = ((!(_1.Price <= 0.0)) ? 1 : 0);
		int num2 = ((!(_1.Price <= 0.0)) ? 1 : 0);
		if (num != num2)
		{
			return num.CompareTo(num2);
		}
		int sort = _1.Sort;
		int sort2 = _1.Sort;
		if (sort != sort2)
		{
			return sort.CompareTo(sort2);
		}
		int num3 = (_1.IsFixStoreItem ? _1.ItemGold.itemfix.Cfg.ID : _1.ItemCfg.ID);
		int value = (_1.IsFixStoreItem ? _1.ItemGold.itemfix.Cfg.ID : _1.ItemCfg.ID);
		return num3.CompareTo(value);
	}

	public void OnBuy(StoreGiftWareItem _1)
	{
		if (BuyOperation != null)
		{
			BuyOperation(_1.m_data);
		}
	}

	public bool HasValidGoods(int _1, ref string _1)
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
