using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreGiftPanel : StoreNormalPanel<StoreGiftWareItem, GiftWareItemData>, IStore
{
	private UIItemList<StoreGiftWareItem> m_normalItemList;

	private UIItemList<ShevlesUI> m_normalShelvesList;

	private UIItemList<StoreGiftWareItem> m_everyDayItemList = new UIItemList<StoreGiftWareItem>();

	private UIItemList<ShevlesUI> m_everyDayShelvesList = new UIItemList<ShevlesUI>();

	[AutoBind("./ItemListScrollViewEveryDay", AutoBindAttribute.InitState.NotInit, true)]
	private ScrollRect m_everyDayScrollrc;

	[AutoBind("./ItemListScrollViewEveryDay/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.NotInit, true)]
	private GameObject m_everyDayItemRoot;

	[AutoBind("./ItemListScrollViewEveryDay/Viewport/Content/LineGroup", AutoBindAttribute.InitState.NotInit, true)]
	private GameObject m_everyDayShelvesRoot;

	[AutoBind("./ItemListScrollViewEveryDay/Viewport/Content/LineGroup/Line", AutoBindAttribute.InitState.NotInit, true)]
	private GameObject m_everyDayShelvesItem;

	private HashSet<int> m_currentFilter;

	private Dictionary<int, int> m_backFlowGiftSortDict = new Dictionary<int, int>();

	public Action<GiftWareItemData> BuyOperation;

	public float m_fRefreshTimer;

	public StoreId m_showStoreId;

	public List<GiftWareItemData> m_itemdts = new List<GiftWareItemData>(32);

	public LoopScrollRect m_loopscrollrc;

	[AutoBind("./ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollrc;

	[AutoBind("./ItemListScrollView/Viewport/Content/LineGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goshelvesRoot;

	[AutoBind("./ItemListScrollView/Viewport/Content/LineGroup/Line", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goshelvesItem;

	[AutoBind("./ItemListScrollView/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goitemRoot;

	[AutoBind("./Prefab/PackageItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goitem;

	[AutoBind("./BGImages/WheelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_tweenAnimator;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Create(m_goshelvesRoot, m_goshelvesItem, m_scrollrc.gameObject, m_goitemRoot, m_goitem, 4, 12, OnItemCreated);
		CreateeGeer(new Animator[1] { m_tweenAnimator }, m_scrollrc);
		m_normalItemList = m_ItemList;
		m_normalShelvesList = m_ItemShelvesList;
		if (m_everyDayScrollrc != null)
		{
			m_everyDayItemList.Create(m_everyDayScrollrc.gameObject, m_everyDayItemRoot.transform, m_goitem, 3, p5: false, OnItemCreated);
			m_everyDayShelvesList.Create(m_everyDayShelvesRoot, m_everyDayShelvesRoot.transform, m_everyDayShelvesItem, 2);
		}
	}

	private void OnItemCreated(GameObject p1, bool p2)
	{
		if (p2)
		{
			StoreGiftWareItem ctrl = GameObjectUtility.AddControllerToGameObject<StoreGiftWareItem>(p1);
			ctrl.BuyOperation = OnBuy;
			p1.GetComponent<PoolObject>().EventOnScrollCellIndex += (int p3) =>
			{
				FillItem(ctrl, p3);
			};
		}
	}

	public void FillItem(StoreGiftWareItem p1, int p2)
	{
		if (p2 >= 0 && p2 < m_itemdts.Count)
		{
			p1.FillItem(m_itemdts.get_Item(p2));
		}
	}

	public void UpdateContent(StoreId p1)
	{
		gameObject.SetActiveSafely(p2: true);
		OnSelectStore(p1);
	}

	public void OnSelectStore(StoreId p1)
	{
		m_showStoreId = p1;
		bool flag = p1 == StoreId.StoreId_EveryStore && m_everyDayScrollrc != null;
		m_scrollrc.SetActiveSafely(!flag);
		m_everyDayScrollrc.SetActiveSafely(flag);
		m_ItemList = (flag ? m_everyDayItemList : m_normalItemList);
		m_ItemShelvesList = (flag ? m_everyDayShelvesList : m_normalShelvesList);
		m_iItemColumnCount = (flag ? 3 : 4);
		CreateeGeer(new Animator[1] { m_tweenAnimator }, flag ? m_everyDayScrollrc : m_scrollrc);
		if (!StoreGiftUtility.ShowFilterStoreIds.Contains(m_showStoreId))
		{
			m_currentFilter = null;
		}
		UpdateView();
	}

	public void ResetFilter(HashSet<int> p1, bool p2 = false)
	{
		m_currentFilter = p1;
		if (p2)
		{
			OnRefresh();
		}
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

	public static bool IsValidGiftGood(ConfigDataGiftStoreItemInfo p1, GiftStoreItem p2, DateTime p3, bool p4 = false)
	{
		if (p1.StoreId == StoreId.StoreId_SpGift)
		{
			ConfigDataGiftStoreItemInfo p5 = null;
			GiftStoreItem p6 = null;
			if (StoreGiftWareItem.IsGiftItemSellOut(p2, p1, ref p5, ref p6))
			{
				return false;
			}
		}
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext.GamePlayer._0024wjD() < p1.PlayerBuyMinLevel)
		{
			return false;
		}
		DateTime currServerTime = playerContext.GetCurrServerTime();
		if (p1.GiftType == GiftType.GiftType_BackFlow)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = playerContext.GamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_BackFlow);
			if (iLBOperationalActivityBase == null)
			{
				return false;
			}
			if (iLBOperationalActivityBase._0024hke() < currServerTime || iLBOperationalActivityBase._0024Gke() > currServerTime)
			{
				return false;
			}
			LBBackFlowOperationalActivityBase backFlowActivityBase = OperateBackFlowUtil.GetBackFlowActivityBase();
			if (backFlowActivityBase == null)
			{
				return false;
			}
			if (backFlowActivityBase._0024uJe() == null)
			{
				return false;
			}
			if (OperateBackFlowUtil.IsBackFlowActivityClosed())
			{
				return false;
			}
		}
		if (!p4 && p1.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_Forever && p2 != null && p1.Count > 0 && p2.BoughtNum >= p1.Count)
		{
			return false;
		}
		if (p1.ShowStartDateTime > p3 && p1.ShowPreview == 0)
		{
			return false;
		}
		bool flag = false;
		switch (p1.StoreItemUnlockType)
		{
		case StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel:
			flag = (int)playerContext.GamePlayer._0024KyD((DistrictType)p1.StoreItemUnlockParam1) < p1.StoreItemUnlockParam2;
			break;
		case StoreItemUnlockType.StoreItemUnlockType_PlayerLevel:
			flag = playerContext.GamePlayer._0024wjD() < p1.StoreItemUnlockParam1;
			break;
		case StoreItemUnlockType.StoreItemUnlockType_WayPointEvent:
			flag = !playerContext.GamePlayer._0024fXD(p1.StoreItemUnlockParam1);
			break;
		case StoreItemUnlockType.StoreItemUnlockType_BuildingLevel:
		{
			IHomeBuilding homeBuilding = playerContext.GamePlayer._0024Bce<IHomeBuilding>(p1.StoreItemUnlockParam1);
			if (homeBuilding != null)
			{
				flag = homeBuilding.GetLevel() < p1.StoreItemUnlockParam2;
			}
			break;
		}
		case StoreItemUnlockType.StoreItemUnlockType_NewPlayer:
		{
			int storeItemUnlockParam = p1.StoreItemUnlockParam1;
			DateTime dateTime = playerContext.GamePlayer._0024FJD(playerContext.GamePlayer._0024eJD()).AddDays(storeItemUnlockParam);
			flag = playerContext.GamePlayer._0024PUd() > dateTime;
			break;
		}
		}
		if (flag)
		{
			return false;
		}
		return p1.ShowEndDateTime > p3;
	}

	public void UpdateView()
	{
		m_fRefreshTimer = 0f;
		m_itemdts.Clear();
		StoreGiftUtility.GetValidGiftWareItems(m_showStoreId, out m_itemdts, m_currentFilter);
		if (m_showStoreId == StoreId.StoreId_LevelGift)
		{
			m_itemdts.Sort(SortForLevelGift);
		}
		else if (m_showStoreId == StoreId.StoreId_NewPlayerLimitGift)
		{
			m_itemdts.Sort(NewPlayerGiftUtility.SortForNewPlayerLimitGift);
		}
		else if (m_showStoreId == StoreId.StoreId_BackGift)
		{
			m_backFlowGiftSortDict = OperateBackFlowUtil.GetBackFlowGiftSortIdx();
			m_itemdts.Sort(SortForBackGift);
		}
		else
		{
			m_itemdts.Sort(SortDefault);
		}
		FillContent(m_itemdts);
		if (m_showStoreId == StoreId.StoreId_EveryStore && m_everyDayScrollrc != null)
		{
			m_everyDayScrollrc.verticalNormalizedPosition = 1f;
		}
		else
		{
			m_scrollrc.verticalNormalizedPosition = 1f;
		}
		if (m_showStoreId == StoreId.StoreId_EveryStore)
		{
			StoreUITask.UpdateRedPoint();
		}
		for (int i = 0; i < m_itemdts.Count; i++)
		{
			m_ItemList.m_ItemList.get_Item(i).BuyOperation = OnBuy;
		}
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

	private int SortForBackGift(GiftWareItemData p1, GiftWareItemData p2)
	{
		if (p1.SellOut ^ p2.SellOut)
		{
			return p1.SellOut.CompareTo(p2.SellOut);
		}
		m_backFlowGiftSortDict.TryGetValue(p1.ItemCfg.ID, out var value);
		m_backFlowGiftSortDict.TryGetValue(p2.ItemCfg.ID, out var value2);
		return value.CompareTo(value2);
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
		if (m_showStoreId == StoreId.StoreId_None)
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
