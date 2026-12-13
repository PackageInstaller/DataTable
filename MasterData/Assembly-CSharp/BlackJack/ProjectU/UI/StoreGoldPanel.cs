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

	public void Init(int _1)
	{
		if (m_btnRefresh != null)
		{
			m_btnRefresh.onClick.AddListener(OnStoreRefreshReq);
		}
		if (m_btnExchange != null)
		{
			m_btnExchange.onClick.AddListener(OnStoreExchange);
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
		TrySelectGoods(_1);
	}

	public bool TrySelectGoods(int _1)
	{
		return TrySelectGoods((GoldWareItemData goldWareItemData) => goldWareItemData.storeitemId == _1);
	}

	public bool TrySelectGoodsByItemId(int _1)
	{
		return TrySelectGoods((GoldWareItemData goldWareItemData) => goldWareItemData.info != null && goldWareItemData.info.ItemId == _1);
	}

	private bool TrySelectGoods(Func<GoldWareItemData, bool> _1)
	{
		if (m_itemdt == null)
		{
			return false;
		}
		for (int i = 0; i < m_itemdt.Count; i++)
		{
			GoldWareItemData goldWareItemData = m_itemdt.get_Item(i);
			if (_1(goldWareItemData) && IsSelectableGoods(goldWareItemData))
			{
				BuyOperation((int)m_showStoreId, goldWareItemData);
				return true;
			}
		}
		return false;
	}

	private static bool IsSelectableGoods(GoldWareItemData _1)
	{
		if (!_1.sellout)
		{
			return _1.lockedType == StoreItemUnlockType.StoreItemUnlockType_None;
		}
		return false;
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
		DateTime datetime = PlayerContext.GamePlayer._0024NTd();
		List<GoldWareItemData> list = new List<GoldWareItemData>(0);
		if (configDataStoreInfo.Type == StoreType.StoreType_Random)
		{
			PlayerContext.GamePlayer._0024kzd((int)m_showStoreId, out var _2, out var _);
			if (_2 == null)
			{
				return;
			}
			int idx = 0;
			list = _2.Items.Select((RandomStoreItem randomStoreItem) => new GoldWareItemData
			{
				currencyType = randomStoreItem._0024xkb(),
				info = randomStoreItem._0024ykb(),
				price = randomStoreItem._0024Xkb(),
				storeitemId = randomStoreItem.Id,
				storeitemIdx = idx++,
				showrefresh = false,
				limittimes = -1,
				lockedType = StoreItemUnlockType.StoreItemUnlockType_None,
				hasdiscount = false,
				itemrandom = randomStoreItem,
				itemfix = null
			}).ToList();
			m_btnRefresh.SetActiveSafely(_1: true);
			m_goRefreshcost.SetActiveSafely(_1: true);
			m_btnExchange.SetActiveSafely(_1: false);
			m_nextRefreshTime = _2.NextRefreshTime;
			m_txtRefreshcost.text = _2._0024tkb().ToString();
			int num = PlayerContext.GamePlayer._0024vXD();
			int manualRefreshNums = _2.ManualRefreshNums;
			m_txtRefrescount.text = $"{num - manualRefreshNums}/{num}";
		}
		else
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024duD((int)m_showStoreId);
			if (fixedStore != null)
			{
				int idx2 = 0;
				list = (from fixedStoreItem in fixedStore._0024kib()
					where IsShouldShow(fixedStoreItem)
					select new GoldWareItemData
					{
						currencyType = fixedStoreItem._0024nHb(),
						info = fixedStoreItem._0024MHb(),
						price = fixedStoreItem._0024NHb(datetime),
						storeitemId = fixedStoreItem._0024mHb(),
						storeitemIdx = idx2++,
						showrefresh = fixedStoreItem._0024XHb(),
						refreshTime = fixedStoreItem._0024yHb(),
						limittimes = fixedStoreItem._0024THb(),
						maxtimes = fixedStoreItem._0024uHb(),
						refreshType = fixedStoreItem.RefreshType,
						resetParam = fixedStoreItem.ResetParam,
						lockedType = fixedStoreItem.LockType,
						lockParam1 = fixedStoreItem._0024dib(),
						lockLevel = fixedStoreItem._0024Dib(),
						normalprice = fixedStoreItem._0024tHb(),
						hasdiscount = fixedStoreItem._0024PHb(datetime),
						itemrandom = null,
						itemfix = fixedStoreItem
					}).ToList();
			}
			m_btnRefresh.SetActiveSafely(_1: false);
			m_goRefreshcost.SetActiveSafely(_1: false);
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

	private void OnItemCreated(GameObject _1, bool _1)
	{
		if (_1)
		{
			StoreGoldWareItem ctrl = GameObjectUtility.AddControllerToGameObject<StoreGoldWareItem>(_1);
			ctrl.BuyOperation = OnBuy;
			_1.GetComponent<PoolObject>().EventOnScrollCellIndex += (int num) =>
			{
				FillItem(ctrl, num);
			};
		}
	}

	public void FillItem(StoreGoldWareItem _1, int _1)
	{
		if (_1 >= 0 && _1 < m_itemdt.Count)
		{
			_1.FillItem(m_itemdt.get_Item(_1));
		}
	}

	public void OnBuy(StoreGoldWareItem _1)
	{
		BuyOperation((int)m_showStoreId, _1.m_data);
	}

	private static bool IsItemCanShow(StoreItemUnlockType _1, int _1)
	{
		if (_1 == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel && !GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024jxD((DistrictType)_1))
		{
			return false;
		}
		if (_1 == StoreItemUnlockType.StoreItemUnlockType_NewPlayer)
		{
			DateTime dateTime = GameStaticVar.gamePlayer._0024DID(GameStaticVar.gamePlayer._0024cID()).AddDays(_1);
			if (GameStaticVar.gamePlayer._0024NTd() > dateTime)
			{
				return false;
			}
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
			if (!StoreExchangePanel2.ContainStoreType.Contains(_1))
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
