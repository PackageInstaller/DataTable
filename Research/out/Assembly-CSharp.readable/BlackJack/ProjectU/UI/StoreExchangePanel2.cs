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

	public void Init(int p1)
	{
		if (m_btnRefresh != null)
		{
			m_btnRefresh.onClick.AddListener(OnStoreRefreshReq);
		}
		Create(null, null, m_scrollrc.gameObject, m_goitemRoot, m_goitem, p1, 32, OnItemCreated);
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
			component.constraintCount = p1;
		}
		CreateeGeer(new Animator[1] { m_tweenAnimator }, m_loopscrollrc);
	}

	public override void OnRefresh()
	{
		UpdateView(p1: false);
	}

	public void UpdateContent(StoreId p1)
	{
		bool flag = StoreUITask.IsStoreUnlock(p1);
		if (flag && UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_Shop, (int)p1))
		{
			flag = false;
		}
		if (!flag)
		{
			p1 = StoreId.StoreId_Crystal;
		}
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)p1);
		if (configDataStoreInfo == null)
		{
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		if (configDataStoreInfo.Type == StoreType.StoreType_Random)
		{
			StoreSendGetRandomStoreNetTask storeSendGetRandomStoreNetTask = new StoreSendGetRandomStoreNetTask(p1);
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
					OnSelectStore(p1);
					MakeFocusTabInView();
				}
			};
			storeSendGetRandomStoreNetTask.Start();
		}
		else
		{
			OnSelectStore(p1);
			MakeFocusTabInView();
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
		return m_itemdt.Count;
	}

	public override void SelectGoods(int p1)
	{
		for (int i = 0; i < m_itemdt.Count; i++)
		{
			StoreExchangeItemData2 arg = m_itemdt.get_Item(i);
			if (arg.itemfix._0024sib() == p1 && !arg.sellout && arg.lockedType == StoreItemUnlockType.StoreItemUnlockType_None)
			{
				BuyOperation((int)m_showStoreId, arg);
				break;
			}
		}
	}

	public static bool IsShouldShow(FixedStoreItem p1)
	{
		if (!p1._0024MIb() || !IsItemCanShow(p1.LockType, p1._0024jIb()))
		{
			return false;
		}
		DateTime currServerTime = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GetCurrServerTime();
		if (currServerTime < p1.ShowStartTime)
		{
			return false;
		}
		if (currServerTime >= p1.ShowEndTime)
		{
			return false;
		}
		return true;
	}

	public void UpdateView(bool p1 = true)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)m_showStoreId);
		if (configDataStoreInfo == null)
		{
			return;
		}
		PlayerContext.GamePlayer._0024PUd();
		List<StoreExchangeItemData2> list = new List<StoreExchangeItemData2>(0);
		if (configDataStoreInfo.Type != StoreType.StoreType_Random)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024fvD((int)m_showStoreId);
			if (fixedStore != null)
			{
				int idx = 0;
				list = (from fixedStoreItem in fixedStore._0024qIb()
					where IsShouldShow(fixedStoreItem)
					select new StoreExchangeItemData2
					{
						materialItemInfos = GetExchangeItemNeedItem(fixedStoreItem),
						useItem = (fixedStoreItem._0024yib() != null && fixedStoreItem._0024yib().Count > 0),
						goodsItemInfo = fixedStoreItem._0024Sib(),
						currentExchangeTimes = fixedStoreItem._0024Zib(),
						maxLimitExchangeTimes = fixedStoreItem._0024aIb(),
						refreshType = fixedStoreItem.RefreshType,
						lockedType = fixedStoreItem.LockType,
						lockParam1 = fixedStoreItem._0024jIb(),
						lockLevel = fixedStoreItem._0024JIb(),
						satisfy = getSatify(fixedStoreItem),
						itemfix = fixedStoreItem,
						index = idx++
					}).ToList();
			}
			m_btnRefresh.SetActiveSafely(p2: false);
			m_goRefreshcost.SetActiveSafely(p2: false);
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
				return storeExchangeItemData.itemfix._0024sib() - storeExchangeItemData2.itemfix._0024sib();
			}
			int num5 = storeExchangeItemData.lockParam1 - storeExchangeItemData2.lockParam1;
			if (num5 != 0)
			{
				return num5;
			}
			num5 = storeExchangeItemData.lockLevel - storeExchangeItemData2.lockLevel;
			return (num5 != 0) ? num5 : (storeExchangeItemData.itemfix._0024sib() - storeExchangeItemData2.itemfix._0024sib());
		});
		int count = list.Count;
		m_itemdt = list;
		m_loopscrollrc.totalCount = count;
		if (p1)
		{
			m_loopscrollrc.RefillCells();
		}
		else
		{
			Vector2 normalizedPosition = m_loopscrollrc.normalizedPosition;
			m_loopscrollrc.RefillCells(m_loopscrollrc.StartItemIndex, p2: false);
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

	private List<ItemInfo> GetExchangeItemNeedItem(FixedStoreItem p1)
	{
		List<ItemInfo> list = p1._0024yib();
		if (list != null && list.Count > 0)
		{
			return list;
		}
		if (p1._0024tib() != CurrencyType.CurrencyType_Unknow)
		{
			return new List<ItemInfo>
			{
				new ItemInfo
				{
					ItemId = (int)p1._0024tib(),
					ItemType = ItemType.ItemType_Currency,
					Count = p1._0024Tib(GameStaticVar.gamePlayer._0024PUd())
				}
			};
		}
		return new List<ItemInfo>();
	}

	private bool getSatify(FixedStoreItem p1)
	{
		foreach (ItemInfo item in p1._0024yib())
		{
			if (item.ItemType == ItemType.ItemType_Currency)
			{
				if (PlayerContext.GamePlayer._0024ckD((CurrencyType)item.ItemId) < item.Count)
				{
					return false;
				}
			}
			else if (PlayerContext.GamePlayer._0024Sud(item.ItemId, item.ItemType) < item.Count)
			{
				return false;
			}
		}
		return true;
	}

	private void OnItemCreated(GameObject p1, bool p2)
	{
		if (p2)
		{
			StoreExchangeWareItem2 ctrl = GameObjectUtility.AddControllerToGameObject<StoreExchangeWareItem2>(p1);
			ctrl.BuyOperation = OnBuy;
			p1.GetComponent<PoolObject>().EventOnScrollCellIndex += (int p3) =>
			{
				FillItem(ctrl, p3);
			};
		}
	}

	public void FillItem(StoreExchangeWareItem2 p1, int p2)
	{
		if (p2 >= 0 && p2 < m_itemdt.Count)
		{
			p1.FillItem(m_itemdt.get_Item(p2));
		}
	}

	public void OnBuy(StoreExchangeWareItem2 p1)
	{
		BuyOperation((int)m_showStoreId, p1.m_data);
	}

	private static bool IsItemCanShow(StoreItemUnlockType p1, int p2)
	{
		if (p1 == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel && !GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024lyD((DistrictType)p2))
		{
			return false;
		}
		if (p1 != StoreItemUnlockType.StoreItemUnlockType_None && p1 != StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel && p1 != StoreItemUnlockType.StoreItemUnlockType_WayPointEvent)
		{
			return p1 == StoreItemUnlockType.StoreItemUnlockType_BuildingLevel;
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
		PlayerContext.GamePlayer._0024PUd();
		if (configDataStoreInfo.Type != StoreType.StoreType_Random)
		{
			return;
		}
		PlayerContext.GamePlayer._0024maD((int)m_showStoreId, out var p, out var p2);
		if (p == null)
		{
			return;
		}
		if (PlayerContext.GamePlayer._0024wYD(p, out p2))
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
			CommonUtility.ShowErrorCodeStringInfo(p2);
		}
	}

	public override void Update()
	{
		base.Update();
		if (m_btnRefresh != null && m_btnRefresh.gameObject.activeSelf)
		{
			DateTime currServerTime = PlayerContext.GetCurrServerTime();
			TimeSpan p = m_nextRefreshTime - currServerTime;
			if (p.Ticks > 0)
			{
				m_txtRefreshtime.text = UIUtility.TimeSpanToStringDay2(p);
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
		UpdateView(p1: false);
		m_bStartAutoRefresh = false;
	}

	public void CreateTabBtn(ScrollRect p1, Transform p2)
	{
		m_tabScrollRc = p1;
		for (int i = 0; i < p2.childCount; i++)
		{
			if (i < storeTab.Length)
			{
				StoreId storeTp = storeType[i];
				storeTab[i] = p2.GetChild(i).GetComponent<ButtonEx>();
				storeTab[i].onClick.AddListener(() =>
				{
					OnTabSelectStore(storeTp);
				});
				continue;
			}
			break;
		}
	}

	public void CurFocusCurTabPos(ref float p1, ref float p2)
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
				p1 = x / num;
				p2 = (x2 - width) / num;
				break;
			}
		}
	}

	public void MakeFocusTabInView()
	{
		if (!(m_tabScrollRc == null))
		{
			float p2;
			float p = (p2 = m_tabScrollRc.horizontalNormalizedPosition);
			CurFocusCurTabPos(ref p, ref p2);
			if (p < m_tabScrollRc.horizontalNormalizedPosition)
			{
				m_tabScrollRc.horizontalNormalizedPosition = p;
			}
			else if (p2 > m_tabScrollRc.horizontalNormalizedPosition)
			{
				m_tabScrollRc.horizontalNormalizedPosition = p2;
			}
		}
	}

	public void OnTabSelectStore(StoreId p1)
	{
		if (isActiveAndEnabled && !UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_Shop, (int)p1))
		{
			if (ContainStoreType.Contains(p1))
			{
				OnSelectStore(p1);
			}
			else if (EventOnChangeShowStore != null)
			{
				EventOnChangeShowStore(p1);
			}
		}
	}

	public void OnSelectStore(StoreId p1)
	{
		m_showStoreId = p1;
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
				storeTab[i].SetActiveSafely(p2: true);
				bool flag = storeType[i] == m_showStoreId;
				storeTab[i].GetComponent<CommonUIStateController>().SetToUIStateExtra(flag ? "Select" : "Unselect");
			}
			else
			{
				storeTab[i].SetActiveSafely(p2: false);
			}
		}
	}
}
