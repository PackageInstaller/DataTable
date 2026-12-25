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

public class StoreGoldPanel : StoreNormalPanel<StoreGoldWareItem, GoldWareItemData>, IStore
{
	public static StoreId[] storeType = new StoreId[7]
	{
		StoreId.StoreId_Crystal,
		StoreId.StoreId_OldWorldClassic,
		StoreId.StoreId_GateShop,
		StoreId.StoreId_SoulStone,
		StoreId.StoreId_Equipment,
		StoreId.StoreId_Memory,
		StoreId.StoreId_PrestigeShop
	};

	public List<GoldWareItemData> m_itemdt;

	public Action<int, GoldWareItemData> BuyOperation;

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
		if (m_btnExchange != null)
		{
			m_btnExchange.onClick.AddListener(OnStoreExchange);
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
		TrySelectGoods(p1);
	}

	public bool TrySelectGoods(int p1)
	{
		return TrySelectGoods((GoldWareItemData goldWareItemData) => goldWareItemData.storeitemId == p1);
	}

	public bool TrySelectGoodsByItemId(int p1)
	{
		return TrySelectGoods((GoldWareItemData goldWareItemData) => goldWareItemData.info != null && goldWareItemData.info.ItemId == p1);
	}

	private bool TrySelectGoods(Func<GoldWareItemData, bool> p1)
	{
		if (m_itemdt == null)
		{
			return false;
		}
		for (int i = 0; i < m_itemdt.Count; i++)
		{
			GoldWareItemData goldWareItemData = m_itemdt.get_Item(i);
			if (p1(goldWareItemData) && IsSelectableGoods(goldWareItemData))
			{
				BuyOperation((int)m_showStoreId, goldWareItemData);
				return true;
			}
		}
		return false;
	}

	private static bool IsSelectableGoods(GoldWareItemData p1)
	{
		if (!p1.sellout)
		{
			return p1.lockedType == StoreItemUnlockType.StoreItemUnlockType_None;
		}
		return false;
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
		DateTime datetime = PlayerContext.GamePlayer._0024PUd();
		List<GoldWareItemData> list = new List<GoldWareItemData>(0);
		if (configDataStoreInfo.Type == StoreType.StoreType_Random)
		{
			PlayerContext.GamePlayer._0024maD((int)m_showStoreId, out var p2, out var _);
			if (p2 == null)
			{
				return;
			}
			int idx = 0;
			list = p2.Items.Select((RandomStoreItem randomStoreItem) => new GoldWareItemData
			{
				currencyType = randomStoreItem._0024dlb(),
				info = randomStoreItem._0024elb(),
				price = randomStoreItem._0024Dlb(),
				storeitemId = randomStoreItem.Id,
				storeitemIdx = idx++,
				showrefresh = false,
				limittimes = -1,
				lockedType = StoreItemUnlockType.StoreItemUnlockType_None,
				hasdiscount = false,
				itemrandom = randomStoreItem,
				itemfix = null
			}).ToList();
			m_btnRefresh.SetActiveSafely(p2: true);
			m_goRefreshcost.SetActiveSafely(p2: true);
			m_btnExchange.SetActiveSafely(p2: false);
			m_nextRefreshTime = p2.NextRefreshTime;
			m_txtRefreshcost.text = p2._0024zKb().ToString();
			int num = PlayerContext.GamePlayer._0024xYD();
			int manualRefreshNums = p2.ManualRefreshNums;
			m_txtRefrescount.text = $"{num - manualRefreshNums}/{num}";
		}
		else
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024fvD((int)m_showStoreId);
			if (fixedStore != null)
			{
				int idx2 = 0;
				list = (from fixedStoreItem in fixedStore._0024qIb()
					where IsShouldShow(fixedStoreItem)
					select new GoldWareItemData
					{
						currencyType = fixedStoreItem._0024tib(),
						info = fixedStoreItem._0024Sib(),
						price = fixedStoreItem._0024Tib(datetime),
						storeitemId = fixedStoreItem._0024sib(),
						storeitemIdx = idx2++,
						showrefresh = fixedStoreItem._0024DIb(),
						refreshTime = fixedStoreItem._0024eIb(),
						limittimes = fixedStoreItem._0024Zib(),
						maxtimes = fixedStoreItem._0024aIb(),
						refreshType = fixedStoreItem.RefreshType,
						resetParam = fixedStoreItem.ResetParam,
						lockedType = fixedStoreItem.LockType,
						lockParam1 = fixedStoreItem._0024jIb(),
						lockLevel = fixedStoreItem._0024JIb(),
						normalprice = fixedStoreItem._0024zib(),
						hasdiscount = fixedStoreItem._0024Vib(datetime),
						itemrandom = null,
						itemfix = fixedStoreItem
					}).ToList();
			}
			m_btnRefresh.SetActiveSafely(p2: false);
			m_goRefreshcost.SetActiveSafely(p2: false);
			m_btnExchange.SetActiveSafely(m_showStoreId == StoreId.StoreId_Memory);
		}
		list.Sort((GoldWareItemData goldWareItemData, GoldWareItemData goldWareItemData2) =>
		{
			if (m_showStoreId == StoreId.StoreId_PrestigeShop)
			{
				int num3 = (goldWareItemData.sellout ? 1 : 0) - (goldWareItemData2.sellout ? 1 : 0);
				if (num3 != 0)
				{
					return num3;
				}
			}
			int num4 = goldWareItemData.itemfix.Cfg.UISort - goldWareItemData2.itemfix.Cfg.UISort;
			if (num4 != 0)
			{
				return num4;
			}
			int num5 = goldWareItemData.lockedType - goldWareItemData2.lockedType;
			if (num5 != 0)
			{
				return num5;
			}
			if (goldWareItemData.lockedType == StoreItemUnlockType.StoreItemUnlockType_None)
			{
				return goldWareItemData.storeitemIdx - goldWareItemData2.storeitemIdx;
			}
			int num6 = goldWareItemData.lockParam1 - goldWareItemData2.lockParam1;
			if (num6 != 0)
			{
				return num6;
			}
			num6 = goldWareItemData.lockLevel - goldWareItemData2.lockLevel;
			return (num6 != 0) ? num6 : (goldWareItemData.storeitemIdx - goldWareItemData2.storeitemIdx);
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
		useCurrency.Clear();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (!useCurrency.Contains(list.get_Item(num2).currencyType))
			{
				useCurrency.Add(list.get_Item(num2).currencyType);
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

	private void OnItemCreated(GameObject p1, bool p2)
	{
		if (p2)
		{
			StoreGoldWareItem ctrl = GameObjectUtility.AddControllerToGameObject<StoreGoldWareItem>(p1);
			ctrl.BuyOperation = OnBuy;
			p1.GetComponent<PoolObject>().EventOnScrollCellIndex += (int p3) =>
			{
				FillItem(ctrl, p3);
			};
		}
	}

	public void FillItem(StoreGoldWareItem p1, int p2)
	{
		if (p2 >= 0 && p2 < m_itemdt.Count)
		{
			p1.FillItem(m_itemdt.get_Item(p2));
		}
	}

	public void OnBuy(StoreGoldWareItem p1)
	{
		BuyOperation((int)m_showStoreId, p1.m_data);
	}

	private static bool IsItemCanShow(StoreItemUnlockType p1, int p2)
	{
		if (p1 == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel && !GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024lyD((DistrictType)p2))
		{
			return false;
		}
		if (p1 == StoreItemUnlockType.StoreItemUnlockType_NewPlayer)
		{
			DateTime dateTime = GameStaticVar.gamePlayer._0024FJD(GameStaticVar.gamePlayer._0024eJD()).AddDays(p2);
			if (GameStaticVar.gamePlayer._0024PUd() > dateTime)
			{
				return false;
			}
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

	private void OnStoreExchange()
	{
		HeroPieceExchangeUITask.StartUITask();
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
		foreach (StoreGoldWareItem showItem in m_ItemList.GetShowItemList())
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
			if (!StoreExchangePanel2.ContainStoreType.Contains(p1))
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
