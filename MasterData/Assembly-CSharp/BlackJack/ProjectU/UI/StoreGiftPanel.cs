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

	[AutoBind("./ItemListScrollView/Viewport/Content/ItemGroup/PackageItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goitem;

	[AutoBind("./BGImages/WheelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_tweenAnimator;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Create(m_goshelvesRoot, m_goshelvesItem, m_scrollrc.gameObject, m_goitemRoot, m_goitem, 4, 32, OnItemCreated);
		CreateeGeer(new Animator[1] { m_tweenAnimator }, m_scrollrc);
	}

	private void OnItemCreated(GameObject _1, bool _1)
	{
		if (_1)
		{
			StoreGiftWareItem ctrl = GameObjectUtility.AddControllerToGameObject<StoreGiftWareItem>(_1);
			ctrl.BuyOperation = OnBuy;
			_1.GetComponent<PoolObject>().EventOnScrollCellIndex += (int num) =>
			{
				FillItem(ctrl, num);
			};
		}
	}

	public void FillItem(StoreGiftWareItem _1, int _1)
	{
		if (_1 >= 0 && _1 < m_itemdts.Count)
		{
			_1.FillItem(m_itemdts.get_Item(_1));
		}
	}

	public void UpdateContent(StoreId _1)
	{
		gameObject.SetActiveSafely(_1: true);
		OnSelectStore(_1);
	}

	public void OnSelectStore(StoreId _1)
	{
		m_showStoreId = _1;
		if (!StoreGiftUtility.ShowFilterStoreIds.Contains(m_showStoreId))
		{
			m_currentFilter = null;
		}
		UpdateView();
	}

	public void ResetFilter(HashSet<int> _1, bool _1 = false)
	{
		m_currentFilter = _1;
		if (_1)
		{
			OnRefresh();
		}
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

	public static bool IsValidGiftGood(ConfigDataGiftStoreItemInfo _1, GiftStoreItem _1, DateTime _1, bool _1 = false)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext.GamePlayer._0024VdD() < _1.PlayerBuyMinLevel)
		{
			return false;
		}
		DateTime currServerTime = playerContext.GetCurrServerTime();
		if (_1.GiftType == GiftType.GiftType_BackFlow)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = playerContext.GamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_BackFlow);
			if (iLBOperationalActivityBase == null)
			{
				return false;
			}
			if (iLBOperationalActivityBase._0024gCe() < currServerTime || iLBOperationalActivityBase._0024FCe() > currServerTime)
			{
				return false;
			}
			LBBackFlowOperationalActivityBase backFlowActivityBase = OperateBackFlowUtil.GetBackFlowActivityBase();
			if (backFlowActivityBase == null)
			{
				return false;
			}
			if (backFlowActivityBase._0024tce() == null)
			{
				return false;
			}
			if (OperateBackFlowUtil.IsBackFlowActivityClosed())
			{
				return false;
			}
		}
		if (!_1 && _1.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_Forever && _1 != null && _1.Count > 0 && _1.BoughtNum >= _1.Count)
		{
			return false;
		}
		if (_1.ShowStartDateTime > _1 && _1.ShowPreview == 0)
		{
			return false;
		}
		bool flag = false;
		switch (_1.StoreItemUnlockType)
		{
		case StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel:
			flag = (int)playerContext.GamePlayer._0024rRD((DistrictType)_1.StoreItemUnlockParam1) < _1.StoreItemUnlockParam2;
			break;
		case StoreItemUnlockType.StoreItemUnlockType_PlayerLevel:
			flag = playerContext.GamePlayer._0024VdD() < _1.StoreItemUnlockParam1;
			break;
		case StoreItemUnlockType.StoreItemUnlockType_WayPointEvent:
			flag = !playerContext.GamePlayer._0024LrD(_1.StoreItemUnlockParam1);
			break;
		case StoreItemUnlockType.StoreItemUnlockType_BuildingLevel:
		{
			IHomeBuilding homeBuilding = playerContext.GamePlayer._0024iVD<IHomeBuilding>(_1.StoreItemUnlockParam1);
			if (homeBuilding != null)
			{
				flag = homeBuilding.GetLevel() < _1.StoreItemUnlockParam2;
			}
			break;
		}
		case StoreItemUnlockType.StoreItemUnlockType_NewPlayer:
		{
			int storeItemUnlockParam = _1.StoreItemUnlockParam1;
			DateTime dateTime = playerContext.GamePlayer._0024fDD(playerContext.GamePlayer._0024DDD()).AddDays(storeItemUnlockParam);
			flag = playerContext.GamePlayer._0024Jpd() > dateTime;
			break;
		}
		}
		if (flag)
		{
			return false;
		}
		return _1.ShowEndDateTime > _1;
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
		m_scrollrc.verticalNormalizedPosition = 1f;
		for (int i = 0; i < m_itemdts.Count; i++)
		{
			m_ItemList.m_ItemList.get_Item(i).BuyOperation = OnBuy;
		}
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

	private int SortForBackGift(GiftWareItemData _1, GiftWareItemData _1)
	{
		if (_1.SellOut ^ _1.SellOut)
		{
			return _1.SellOut.CompareTo(_1.SellOut);
		}
		m_backFlowGiftSortDict.TryGetValue(_1.ItemCfg.ID, out var value);
		m_backFlowGiftSortDict.TryGetValue(_1.ItemCfg.ID, out var value2);
		return value.CompareTo(value2);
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
