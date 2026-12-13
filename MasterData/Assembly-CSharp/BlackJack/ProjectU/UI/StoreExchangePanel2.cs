using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreExchangePanel2 : StoreNormalPanel<StoreExchangeWareItem2, StoreExchangeItemData2>, IStore
{
	public static StoreId[] storeType = StoreGoldPanel.storeType;

	private static StoreId[] m_containStoreType = new StoreId[1] { StoreId.StoreId_GateShop };

	private List<int> m_useItemList = new List<int>();

	public List<StoreExchangeItemData2> m_itemdt;

	public Action<int, StoreExchangeItemData2> BuyOperation;

	public Action OnContentChange;

	public ScrollRect m_tabScrollRc;

	public ButtonEx[] storeTab = new ButtonEx[storeType.Length];

	public bool m_bStartAutoRefresh;

	public DateTime m_nextRefreshTime;

	public LoopScrollRect m_loopscrollrc;

	public StoreId m_showStoreId;

	[AutoBind("./ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollrc;

	[AutoBind("./ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goitemRoot;

	[AutoBind("./ItemListScrollView/Viewport/Content/ShopItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goitem;

	[AutoBind("./BGImages/WheelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_tweenAnimator;

	public Text m_txtRefreshcost;

	public GameObject m_goRefreshcost;

	public ButtonEx m_btnRefresh;

	public Text m_txtRefreshtime;

	public Text m_txtRefrescount;

	public ButtonEx m_btnExchange;

	public List<int> UseItemList => m_useItemList;

	public static StoreId[] ContainStoreType => m_containStoreType;

	public event Action<StoreId> EventOnChangeShowStore;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CreateeGeer(new Animator[1] { m_tweenAnimator }, m_scrollrc);
	}

	public void Init(int _1)
	{
		if (m_btnRefresh != null)
		{
			m_btnRefresh.onClick.AddListener(OnStoreRefreshReq);
		}
		Create(null, null, m_scrollrc.gameObject, m_goitemRoot, m_goitem, _1, 32, OnItemCreated);
		m_loopscrollrc = m_ItemList.ReplaceByLoopScroll(m_scrollrc);
		if (!(m_loopscrollrc != null))
		{
			return;
		}
		m_scrollrc.enabled = false;
		GridLayoutGroup component = m_loopscrollrc.content.GetComponent<GridLayoutGroup>();
		if (component != null)
		{
			if (m_loopscrollrc.vertical)
			{
				component.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
			}
			else
			{
				component.constraint = GridLayoutGroup.Constraint.FixedRowCount;
			}
			component.constraintCount = _1;
		}
		CreateeGeer(new Animator[1] { m_tweenAnimator }, m_loopscrollrc);
	}

	public override void OnRefresh()
	{
		UpdateView(_1: false);
	}

	public void UpdateContent(StoreId _1)
	{
		bool flag = StoreUITask.IsStoreUnlock(_1);
		if (flag && UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_Shop, (int)_1))
		{
			flag = false;
		}
		if (!flag)
		{
			_1 = StoreId.StoreId_Crystal;
		}
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)_1);
		if (configDataStoreInfo == null)
		{
			return;
		}
		gameObject.SetActiveSafely(_1: true);
		if (configDataStoreInfo.Type == StoreType.StoreType_Random)
		{
			StoreSendGetRandomStoreNetTask storeSendGetRandomStoreNetTask = new StoreSendGetRandomStoreNetTask(_1);
			storeSendGetRandomStoreNetTask.EventOnStop += (Task task) =>
			{
				if (!(task is StoreSendGetRandomStoreNetTask storeSendGetRandomStoreNetTask2))
				{
					Debug.LogError("StoreSendGetRandomStoreNetTask == null");
				}
				else if (storeSendGetRandomStoreNetTask2.IsNetworkError)
				{
					Debug.LogError("StoreSendGetRandomStoreNetTask.IsNetworkError");
				}
				else if (storeSendGetRandomStoreNetTask2.Result == 0)
				{
					OnSelectStore(_1);
					MakeFocusTabInView();
				}
			};
			storeSendGetRandomStoreNetTask.Start();
		}
		else
		{
			OnSelectStore(_1);
			MakeFocusTabInView();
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
		return m_itemdt.Count;
	}

	public override void SelectGoods(int _1)
	{
		for (int i = 0; i < m_itemdt.Count; i++)
		{
			StoreExchangeItemData2 arg = m_itemdt.get_Item(i);
			if (arg.itemfix._0024mHb() == _1 && !arg.sellout && arg.lockedType == StoreItemUnlockType.StoreItemUnlockType_None)
			{
				BuyOperation((int)m_showStoreId, arg);
				break;
			}
		}
	}

	public static bool IsShouldShow(FixedStoreItem _1)
	{
		if (!_1._0024Gib() || !IsItemCanShow(_1.LockType, _1._0024dib()))
		{
			return false;
		}
		DateTime currServerTime = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GetCurrServerTime();
		if (currServerTime < _1.ShowStartTime)
		{
			return false;
		}
		if (currServerTime >= _1.ShowEndTime)
		{
			return false;
		}
		return true;
	}

	public void UpdateView(bool _1 = true)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)m_showStoreId);
		if (configDataStoreInfo == null)
		{
			return;
		}
		PlayerContext.GamePlayer._0024NTd();
		List<StoreExchangeItemData2> list = new List<StoreExchangeItemData2>(0);
		if (configDataStoreInfo.Type != StoreType.StoreType_Random)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024duD((int)m_showStoreId);
			if (fixedStore != null)
			{
				int idx = 0;
				list = (from fixedStoreItem in fixedStore._0024kib()
					where IsShouldShow(fixedStoreItem)
					select new StoreExchangeItemData2
					{
						materialItemInfos = GetExchangeItemNeedItem(fixedStoreItem),
						useItem = (fixedStoreItem._0024sHb() != null && fixedStoreItem._0024sHb().Count > 0),
						goodsItemInfo = fixedStoreItem._0024MHb(),
						currentExchangeTimes = fixedStoreItem._0024THb(),
						maxLimitExchangeTimes = fixedStoreItem._0024uHb(),
						refreshType = fixedStoreItem.RefreshType,
						lockedType = fixedStoreItem.LockType,
						lockParam1 = fixedStoreItem._0024dib(),
						lockLevel = fixedStoreItem._0024Dib(),
						satisfy = getSatify(fixedStoreItem),
						itemfix = fixedStoreItem,
						index = idx++
					}).ToList();
			}
			m_btnRefresh.SetActiveSafely(_1: false);
			m_goRefreshcost.SetActiveSafely(_1: false);
			m_btnExchange.SetActiveSafely(m_showStoreId == StoreId.StoreId_Memory);
		}
		list.Sort((StoreExchangeItemData2 storeExchangeItemData, StoreExchangeItemData2 storeExchangeItemData2) =>
		{
			if (m_showStoreId == StoreId.StoreId_PrestigeShop)
			{
				int num2 = (storeExchangeItemData.sellout ? 1 : 0) - (storeExchangeItemData2.sellout ? 1 : 0);
				if (num2 != 0)
				{
					return num2;
				}
			}
			int num3 = storeExchangeItemData.itemfix.Cfg.UISort - storeExchangeItemData2.itemfix.Cfg.UISort;
			if (num3 != 0)
			{
				return num3;
			}
			int num4 = storeExchangeItemData.lockedType - storeExchangeItemData2.lockedType;
			if (num4 != 0)
			{
				return num4;
			}
			if (storeExchangeItemData.lockedType == StoreItemUnlockType.StoreItemUnlockType_None)
			{
				return storeExchangeItemData.itemfix._0024mHb() - storeExchangeItemData2.itemfix._0024mHb();
			}
			int num5 = storeExchangeItemData.lockParam1 - storeExchangeItemData2.lockParam1;
			if (num5 != 0)
			{
				return num5;
			}
			num5 = storeExchangeItemData.lockLevel - storeExchangeItemData2.lockLevel;
			return (num5 != 0) ? num5 : (storeExchangeItemData.itemfix._0024mHb() - storeExchangeItemData2.itemfix._0024mHb());
		});
		int count = list.Count;
		m_itemdt = list;
		m_loopscrollrc.totalCount = count;
		if (_1)
		{
			m_loopscrollrc.RefillCells();
		}
		else
		{
			Vector2 normalizedPosition = m_loopscrollrc.normalizedPosition;
			m_loopscrollrc.RefillCells(m_loopscrollrc.StartItemIndex, _1: false);
			m_loopscrollrc.normalizedPosition = normalizedPosition;
		}
		m_useItemList.Clear();
		for (int num = 0; num < list.Count; num++)
		{
			foreach (ItemInfo materialItemInfo in list.get_Item(num).materialItemInfos)
			{
				if (!m_useItemList.Contains(materialItemInfo.ItemId))
				{
					m_useItemList.Add(materialItemInfo.ItemId);
				}
			}
		}
		if (OnContentChange != null)
		{
			OnContentChange();
		}
		if (OnStoreChange != null)
		{
			OnStoreChange(this);
		}
		m_bStartAutoRefresh = false;
	}

	private List<ItemInfo> GetExchangeItemNeedItem(FixedStoreItem _1)
	{
		List<ItemInfo> list = _1._0024sHb();
		if (list != null && list.Count > 0)
		{
			return list;
		}
		if (_1._0024nHb() != CurrencyType.CurrencyType_Unknow)
		{
			return new List<ItemInfo>
			{
				new ItemInfo
				{
					ItemId = (int)_1._0024nHb(),
					ItemType = ItemType.ItemType_Currency,
					Count = _1._0024NHb(GameStaticVar.gamePlayer._0024NTd())
				}
			};
		}
		return new List<ItemInfo>();
	}

	private bool getSatify(FixedStoreItem _1)
	{
		foreach (ItemInfo item in _1._0024sHb())
		{
			if (item.ItemType == ItemType.ItemType_Currency)
			{
				if (PlayerContext.GamePlayer._0024ajD((CurrencyType)item.ItemId) < item.Count)
				{
					return false;
				}
			}
			else if (PlayerContext.GamePlayer._0024Qtd(item.ItemId, item.ItemType) < item.Count)
			{
				return false;
			}
		}
		return true;
	}

	private void OnItemCreated(GameObject _1, bool _1)
	{
		if (_1)
		{
			StoreExchangeWareItem2 ctrl = GameObjectUtility.AddControllerToGameObject<StoreExchangeWareItem2>(_1);
			ctrl.BuyOperation = OnBuy;
			_1.GetComponent<PoolObject>().EventOnScrollCellIndex += (int num) =>
			{
				FillItem(ctrl, num);
			};
		}
	}

	public void FillItem(StoreExchangeWareItem2 _1, int _1)
	{
		if (_1 >= 0 && _1 < m_itemdt.Count)
		{
			_1.FillItem(m_itemdt.get_Item(_1));
		}
	}

	public void OnBuy(StoreExchangeWareItem2 _1)
	{
		BuyOperation((int)m_showStoreId, _1.m_data);
	}

	private static bool IsItemCanShow(StoreItemUnlockType _1, int _1)
	{
		if (_1 == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel && !GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024jxD((DistrictType)_1))
		{
			return false;
		}
		if (_1 != StoreItemUnlockType.StoreItemUnlockType_None && _1 != StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel && _1 != StoreItemUnlockType.StoreItemUnlockType_WayPointEvent)
		{
			return _1 == StoreItemUnlockType.StoreItemUnlockType_BuildingLevel;
		}
		return true;
	}

	private void OnStoreRefreshReq()
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)m_showStoreId);
		if (configDataStoreInfo == null)
		{
			return;
		}
		PlayerContext.GamePlayer._0024NTd();
		if (configDataStoreInfo.Type != StoreType.StoreType_Random)
		{
			return;
		}
		PlayerContext.GamePlayer._0024kzd((int)m_showStoreId, out var , out var _2);
		if ( == null)
		{
			return;
		}
		if (PlayerContext.GamePlayer._0024uXD(, out _2))
		{
			StoreSendRefreshNetTask storeSendRefreshNetTask = new StoreSendRefreshNetTask(m_showStoreId);
			storeSendRefreshNetTask.EventOnStop += (Task task) =>
			{
				if (!(task is StoreSendRefreshNetTask storeSendRefreshNetTask2))
				{
					Debug.LogError("StoreSendRefreshNetTask == null");
				}
				else if (storeSendRefreshNetTask2.IsNetworkError)
				{
					Debug.LogError("StoreSendRefreshNetTask.IsNetworkError");
				}
				else if (storeSendRefreshNetTask2.Result == 0)
				{
					OnRefresh();
				}
			};
			storeSendRefreshNetTask.Start();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
	}

	public override void Update()
	{
		base.Update();
		if (m_btnRefresh != null && m_btnRefresh.gameObject.activeSelf)
		{
			DateTime currServerTime = PlayerContext.GetCurrServerTime();
			TimeSpan timeSpan = m_nextRefreshTime - currServerTime;
			if (timeSpan.Ticks > 0)
			{
				m_txtRefreshtime.text = UIUtility.TimeSpanToStringDay2(timeSpan);
				return;
			}
			m_txtRefreshtime.text = "";
			if (!m_bStartAutoRefresh)
			{
				m_bStartAutoRefresh = true;
				StartCoroutine(AutoRefreshCoroutine());
			}
			return;
		}
		foreach (StoreExchangeWareItem2 showItem in m_ItemList.GetShowItemList())
		{
			if (showItem.m_bWaitRefresh && !m_bStartAutoRefresh)
			{
				m_bStartAutoRefresh = true;
				StartCoroutine(AutoRefreshCoroutine());
			}
		}
	}

	private IEnumerator AutoRefreshCoroutine()
	{
		yield return new WaitForSeconds(1f);
		UpdateView(_1: false);
		m_bStartAutoRefresh = false;
	}

	public void CreateTabBtn(ScrollRect _1, Transform _1)
	{
		m_tabScrollRc = _1;
		for (int i = 0; i < _1.childCount; i++)
		{
			if (i < storeTab.Length)
			{
				StoreId storeTp = storeType[i];
				storeTab[i] = _1.GetChild(i).GetComponent<ButtonEx>();
				storeTab[i].onClick.AddListener(() =>
				{
					OnTabSelectStore(storeTp);
				});
				continue;
			}
			break;
		}
	}

	public void CurFocusCurTabPos(ref float _1, ref float _1)
	{
		if (m_tabScrollRc == null)
		{
			return;
		}
		RectTransform obj = m_tabScrollRc.content.transform as RectTransform;
		float width = m_tabScrollRc.viewport.rect.width;
		float num = obj.rect.width - width;
		for (int i = 0; i < storeTab.Length; i++)
		{
			RectTransform obj2 = storeTab[i].transform as RectTransform;
			float x = obj2.offsetMin.x;
			float x2 = obj2.offsetMax.x;
			if (storeType[i] == m_showStoreId)
			{
				_1 = x / num;
				_1 = (x2 - width) / num;
				break;
			}
		}
	}

	public void MakeFocusTabInView()
	{
		if (!(m_tabScrollRc == null))
		{
			float _2;
			float  = (_2 = m_tabScrollRc.horizontalNormalizedPosition);
			CurFocusCurTabPos(ref , ref _2);
			if ( < m_tabScrollRc.horizontalNormalizedPosition)
			{
				m_tabScrollRc.horizontalNormalizedPosition = ;
			}
			else if (_2 > m_tabScrollRc.horizontalNormalizedPosition)
			{
				m_tabScrollRc.horizontalNormalizedPosition = _2;
			}
		}
	}

	public void OnTabSelectStore(StoreId _1)
	{
		if (isActiveAndEnabled && !UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_Shop, (int)_1))
		{
			if (ContainStoreType.Contains(_1))
			{
				OnSelectStore(_1);
			}
			else if (EventOnChangeShowStore != null)
			{
				EventOnChangeShowStore(_1);
			}
		}
	}

	public void OnSelectStore(StoreId _1)
	{
		m_showStoreId = _1;
		StoreUITask.UpdateRedPoint();
		UpdateView();
		RefreshTab();
	}

	public void RefreshTab()
	{
		if (m_tabScrollRc == null)
		{
			return;
		}
		for (int i = 0; i < storeType.Length; i++)
		{
			if (StoreUITask.IsStoreUnlock(storeType[i]))
			{
				storeTab[i].SetActiveSafely(_1: true);
				bool flag = storeType[i] == m_showStoreId;
				storeTab[i].GetComponent<CommonUIStateController>().SetToUIStateExtra(flag ? "Select" : "Unselect");
			}
			else
			{
				storeTab[i].SetActiveSafely(_1: false);
			}
		}
	}
}
