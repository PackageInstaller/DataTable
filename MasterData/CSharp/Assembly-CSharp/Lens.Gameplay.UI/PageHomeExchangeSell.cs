using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("PageHomeExchangeSell")]
public class PageHomeExchangeSell : Page, IModuleEventSystem<PageHomeExchangeSell.E_Event, int>, IUISystem
{
	public enum E_Event
	{
		SelectBagItem
	}

	protected const string ORDER_CLICK = "orderClick";

	protected const string NEWS_CLICK = "newsClick";

	protected const string BAG_GRID_VIEW_BIND = "bagGridViewBind";

	protected const string FILTER_ONCLICK = "filterOnclick";

	protected const string BOX_GRID_VIEW_BIND = "boxGridViewBind";

	protected const string SELL_IMMEDIATELY_CLICK = "sellImmediatelyClick";

	protected const string MASK_ACTIVE = "maskActive";

	protected const string ON_CLICK_RENOWN = "onClickRenown";

	protected const string TXT_TOTAL_PRICE1 = "txtTotalPrice1";

	protected const string TXT_TOTAL_PRICE2 = "txtTotalPrice2";

	protected const string TXT_WEEK_LIMIT = "txt_weekLimit";

	protected LButtonBinderWrap<UnityAction> m_orderClick;

	protected LButtonBinderWrap<UnityAction> m_newsClick;

	protected LGridViewBinderModuleWrap<CellHomeExchangeSellBagItem> m_bagGridViewBind;

	protected LButtonBinderWrap<UnityAction> m_filterOnclick;

	protected LGridViewBinderModuleWrap<CellHomeExchangeSellBoxItem> m_boxGridViewBind;

	protected LButtonBinderWrap<UnityAction> m_sellImmediatelyClick;

	protected GameObjectBinderWrapBool m_maskActive;

	protected LButtonBinderWrap<UnityAction> m_onClickRenown;

	protected LTextBinderWrap<string> m_txtTotalPrice1;

	protected LTextBinderWrap<string> m_txtTotalPrice2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtWeekLimit;

	protected const string SWITCH_BAGITEM_ANIMATION = "SwitchBagitemAnimation";

	protected const string RECT_TOTAL_PRICE_BG = "rectTotalPriceBg";

	protected const string RECT_TOTAL_PRICE = "rectTotalPrice";

	protected const string RECT_TOTAL_PRICE_SHOW_AREA = "rectTotalPriceShowArea";

	protected const string RECT_BAG_ITEM_VIEWPORT = "rectBagItemViewport";

	protected const string RECT_BAG_ITEM_CONTENT = "rectBagItemContent";

	protected const string BAG_GRID_VIEW = "bagGridView";

	protected const string BOX_GRID_VIEW = "boxGridView";

	protected const string TOGGLE_GROUP = "toggleGroup";

	protected const string MODULE_SORT_FILTER_WHITE = "moduleSortFilterWhite";

	protected const string ANIMATION = "animation";

	protected const string RECT_BAG_ITEM_TIP_ANCHOR = "rectBagItemTipAnchor";

	protected const string SORT_SWITCH = "sort_switch";

	protected Animation m_switchBagitemAnimation;

	protected RectTransform m_rectTotalPriceBg;

	protected RectTransform m_rectTotalPrice;

	protected RectTransform m_rectTotalPriceShowArea;

	protected RectTransform m_rectBagItemViewport;

	protected RectTransform m_rectBagItemContent;

	protected LGridView m_bagGridView;

	protected LGridView m_boxGridView;

	protected LToggleGroup m_toggleGroup;

	protected UIBinding m_moduleSortFilterWhite;

	protected LAnimation m_animation;

	protected RectTransform m_rectBagItemTipAnchor;

	protected LToggle m_sortSwitch;

	public static readonly string PageName = "PageHomeExchangeSell";

	public int selecstBagItemIdx = -1;

	private int _lastSelectedIdx = -1;

	private TimerComponent m_timer;

	private PageHomeExchangeSellAndOrderContent _contentPage;

	private List<HomeExchangeBagItemData> m_bagItems;

	private HomeExchangeBoxData m_boxData;

	private HomeStoreModule_Exchange m_exchangeModule;

	private const string WAIT_OPEN_BAG_ITEM_TIP_TIMER = "WaitOpenBagItemTipBubble";

	private const int WAIT_OPEN_BAG_ITEM_TIP_MAX_TICK = 30;

	private const float BAG_ITEM_TIP_SCROLL_SPEED = 1800f;

	private int m_waitOpenBagItemTipIndex = -1;

	private int m_waitOpenBagItemTipTick;

	private bool m_waitOpenBagItemTipWaitFirstTick;

	private const string DEFAULT_AREA_NAME = "Default";

	private const string SELLBAG_AREA_NAME = "AreaSellBag";

	private LuaTable m_filterKeyDic;

	private int _lastBoxTotalPrice;

	private int _currentBoxTotalPrice;

	private Tween _priceTween;

	private LuaTable m_sortFilter;

	private ModuleSortFilter m_moduleSortFilter;

	private int m_bagRefreshCount;

	private int m_bagScrollToIndex = -1;

	private bool isSwitch;

	private bool _ShiftDown;

	private bool _CrtlDown;

	private bool _isFirstIn = true;

	private int _lastBoxItemCount = -1;

	private int _addBoxItemCount;

	private List<HomeExchangeBagItemData> m_bagSourceList = new List<HomeExchangeBagItemData>();

	private readonly HashSet<int> m_filterTypeSet = new HashSet<int>();

	private readonly HashSet<int> m_filterRaritySet = new HashSet<int>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_switchBagitemAnimation = bind.GetComponent<Animation>("SwitchBagitemAnimation");
		m_rectTotalPriceBg = bind.GetComponent<RectTransform>("rectTotalPriceBg");
		m_rectTotalPrice = bind.GetComponent<RectTransform>("rectTotalPrice");
		m_rectTotalPriceShowArea = bind.GetComponent<RectTransform>("rectTotalPriceShowArea");
		m_rectBagItemViewport = bind.GetComponent<RectTransform>("rectBagItemViewport");
		m_rectBagItemContent = bind.GetComponent<RectTransform>("rectBagItemContent");
		m_bagGridView = bind.GetComponent<LGridView>("bagGridView");
		m_boxGridView = bind.GetComponent<LGridView>("boxGridView");
		m_bagGridView.FirstFrameLoader.enabled = true;
		m_bagGridView.FirstFrameLoader.perCount = 1;
		m_bagGridView.FirstFrameLoader.perInterval = 0.03f;
		m_bagGridView.RefreshFrameLoader.enabled = false;
		m_boxGridView.FirstFrameLoader.enabled = true;
		m_boxGridView.FirstFrameLoader.perCount = 1;
		m_boxGridView.FirstFrameLoader.perInterval = 0.03f;
		m_boxGridView.RefreshFrameLoader.enabled = false;
		m_toggleGroup = bind.GetComponent<LToggleGroup>("toggleGroup");
		m_moduleSortFilterWhite = bind.GetComponent<UIBinding>("moduleSortFilterWhite");
		m_animation = bind.GetComponent<LAnimation>("animation");
		m_rectBagItemTipAnchor = bind.GetComponent<RectTransform>("rectBagItemTipAnchor");
		m_sortSwitch = bind.GetComponent<LToggle>("sort_switch");
		m_orderClick = new LButtonBinderWrap<UnityAction>("orderClick", bind);
		m_newsClick = new LButtonBinderWrap<UnityAction>("newsClick", bind);
		m_bagGridViewBind = new LGridViewBinderModuleWrap<CellHomeExchangeSellBagItem>("bagGridViewBind", bind, this);
		m_filterOnclick = new LButtonBinderWrap<UnityAction>("filterOnclick", bind);
		m_boxGridViewBind = new LGridViewBinderModuleWrap<CellHomeExchangeSellBoxItem>("boxGridViewBind", bind, this);
		m_sellImmediatelyClick = new LButtonBinderWrap<UnityAction>("sellImmediatelyClick", bind);
		m_maskActive = new GameObjectBinderWrapBool("maskActive", bind);
		m_onClickRenown = new LButtonBinderWrap<UnityAction>("onClickRenown", bind);
		m_txtTotalPrice1 = new LTextBinderWrap<string>("txtTotalPrice1", bind);
		m_txtTotalPrice2 = new LTextBinderWrap<string>("txtTotalPrice2", bind);
		m_txtWeekLimit = new LTextMeshProUGUIBinderWrap<string>("txt_weekLimit", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_bagGridViewBind.Dispose();
		m_boxGridViewBind.Dispose();
	}

	public override void Created()
	{
		TDSystemFiltertype data = TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetData(29);
		m_filterKeyDic = LuaManager.GetLuaEnv().NewTable();
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		for (int i = 0; i < data.filterContent.Count; i++)
		{
			luaTable.Set(i + 1, data.filterContent.get_Item(i));
		}
		m_filterKeyDic.Set(29, luaTable);
		LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
		luaTable2.Set(1, 0);
		luaTable2.Set(2, 1);
		luaTable2.Set(3, 2);
		luaTable2.Set(4, 3);
		luaTable2.Set(5, 4);
		m_filterKeyDic.Set(22, luaTable2);
		m_newsClick.Add = () =>
		{
			UIManager.Open(PageHomeExchangeNews.PageName);
		};
		m_orderClick.Add = () =>
		{
			isSwitch = true;
			UIManager.Close(name);
			PageHomeExchangeOption pageHomeExchangeOption2 = ClassManager.Get<PageHomeExchangeOption>();
			pageHomeExchangeOption2.ContentPage = _contentPage;
			UIManager.Open(PageHomeExchangeOrder.PageName, pageHomeExchangeOption2);
		};
		m_sellImmediatelyClick.Add = () =>
		{
			if (m_boxData != null && m_boxData.itemList.Count != 0)
			{
				if (HasBaseMaterialInBox())
				{
					ShowSellBaseMaterialTip();
				}
				else
				{
					ShowSellImmediatelyTip();
				}
			}
		};
		if (options != null && options is PageHomeExchangeOption pageHomeExchangeOption)
		{
			_contentPage = pageHomeExchangeOption.ContentPage;
		}
		m_onClickRenown.Add = OnClickRenown;
		_isFirstIn = true;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_txtTotalPrice1.Value = "0";
		m_txtTotalPrice2.Value = "0";
		isSwitch = false;
		HomeStoreModule_Exchange homeStoreModule_Exchange = (m_exchangeModule = StoreManager.GetStore<HomeStore>().ExchangeModule);
		m_timer = AddComponent<TimerComponent>();
		m_timer.AddTimer("Update", Update);
		m_boxData = homeStoreModule_Exchange.ExchangeBoxData;
		m_toggleGroup.selected = 1;
		m_bagGridViewBind.SetOnAddAction(OnBagItemAdd);
		LGridView bagGridView = m_bagGridView;
		bagGridView.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(bagGridView.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnItemUnUse));
		m_boxGridViewBind.SetOnAddAction(OnBoxItemAdd);
		m_moduleSortFilter = AddModule<ModuleSortFilter, GameObject>(this, m_moduleSortFilterWhite.gameObject);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeExchangeInfoRefresh, OnExchangeInfoRefresh);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeExchangeBoxItemRefresh, OnExchangeBoxDataRefresh);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeExchangeHistoryRefresh, OnHistoryRefresh);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, OnBagItemRefresh);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessoryPartChange, OnBagItemRefresh);
		InitSortFilterModule();
		InitSortSwitch();
		_contentPage?.PlayTimeline("Back");
		AudioManager.Play("Play_SFX_System_UI_Order_Open");
		CheckAndOpenNews();
		CheckAndOpenHistory();
		Refresh();
		InputManager.AddKeyListener(EInputKeyType.EPageHomeExchangeSellShift, OnShift);
		InputManager.AddKeyListener(EInputKeyType.EPageHomeExchangeSellCtrl, OnCtrl);
		ScreenTouch.OnUI_Touch += OnUITouch;
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_Option, OnSwitchToMode);
	}

	public override void OnShow()
	{
		base.OnShow();
		m_maskActive.Value = false;
		if (!_isFirstIn)
		{
			Refresh();
		}
		_isFirstIn = false;
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	public override void OnClose()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_Option, OnSwitchToMode);
		InputManager.RemoveKeyListener(EInputKeyType.EPageHomeExchangeSellShift, OnShift);
		InputManager.RemoveKeyListener(EInputKeyType.EPageHomeExchangeSellCtrl, OnCtrl);
		ScreenTouch.OnUI_Touch -= OnUITouch;
		if (m_sortSwitch != null)
		{
			m_sortSwitch.onValueChanged.RemoveListener(OnSortSwitchChanged);
		}
		m_timer?.ClearTimer();
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeExchangeInfoRefresh, OnExchangeInfoRefresh);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeExchangeBoxItemRefresh, OnExchangeBoxDataRefresh);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeExchangeHistoryRefresh, OnHistoryRefresh);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, OnBagItemRefresh);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.AccessoryPartChange, OnBagItemRefresh);
		m_filterKeyDic?.Dispose();
		m_filterKeyDic = null;
		m_sortFilter?.Dispose();
		m_sortFilter = null;
		DisposeBagFilterCache();
		_priceTween?.Kill();
		if (!isSwitch)
		{
			m_exchangeModule.ReqClearExchangeBoxItem();
			_contentPage?.ClosePage();
		}
		UIManager.Close(PageHomeExchangeNews.PageName);
		UIManager.Close(PageHomeExchangeIncomeHistory.PageName);
		base.OnClose();
	}

	private void InitSortFilterModule()
	{
		Action action = () =>
		{
			m_bagRefreshCount++;
			m_bagScrollToIndex = 0;
		};
		LuaTable table = LuaShitManager.GetTable("L_SortFilterManager");
		if (m_sortFilter == null)
		{
			m_sortFilter = table.DoFunc<int, Action, Action, LuaTable>("createSortFilter", 1301, action, action);
		}
		m_sortFilter.Set("filterKeyDic", m_filterKeyDic);
		m_sortFilter.DoAction("bindModule", m_moduleSortFilter.scriptObject);
	}

	private void InitSortSwitch()
	{
		if (!(m_sortSwitch == null))
		{
			m_sortSwitch.SetIsOnWithoutNotify(value: false);
			m_sortSwitch.onValueChanged.AddListener(OnSortSwitchChanged);
		}
	}

	private void OnSortSwitchChanged(bool isOn)
	{
		m_bagScrollToIndex = 0;
		RefreshBagItems();
	}

	private void RefreshFilterTypeSetIfDirty()
	{
		m_filterTypeSet.Clear();
		m_filterRaritySet.Clear();
		m_filterKeyDic = m_sortFilter.Get<LuaTable>("filterKeyDic");
		LuaTable luaTable = m_filterKeyDic.Get<int, LuaTable>(29);
		if (luaTable != null)
		{
			foreach (int key in luaTable.GetKeys<int>())
			{
				m_filterTypeSet.Add(luaTable.Get<int, int>(key));
			}
		}
		LuaTable luaTable2 = m_filterKeyDic.Get<int, LuaTable>(22);
		if (luaTable2 == null)
		{
			return;
		}
		foreach (int key2 in luaTable2.GetKeys<int>())
		{
			m_filterRaritySet.Add(luaTable2.Get<int, int>(key2));
		}
	}

	private void DisposeBagFilterCache()
	{
		m_bagSourceList.Clear();
		m_filterTypeSet.Clear();
		m_filterRaritySet.Clear();
	}

	private void EnsureBagItemsCapacity(int count)
	{
		while (m_bagItems.Count < count)
		{
			m_bagItems.Add(default);
		}
	}

	private void TrimBagItems(int count)
	{
		if (m_bagItems.Count > count)
		{
			m_bagItems.RemoveRange(count, m_bagItems.Count - count);
		}
	}

	private bool PassBagItemFilter(HomeExchangeBagItemData item)
	{
		if (m_filterTypeSet.Count > 0)
		{
			int item2 = 0;
			if (item.config.type == 3)
			{
				item2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(item.config.itemId).type;
			}
			if (!m_filterTypeSet.Contains(item2))
			{
				return false;
			}
		}
		if (m_filterRaritySet.Count > 0)
		{
			int itemQuality = AzurWorld.ItemMgr.GetItemQuality(item.config.type, item.config.itemId);
			if (!m_filterRaritySet.Contains(itemQuality))
			{
				return false;
			}
		}
		return true;
	}

	private static int CompareBagItemsBySortord(HomeExchangeBagItemData a, HomeExchangeBagItemData b)
	{
		int num = a.config.sortord.CompareTo(b.config.sortord);
		if (num != 0)
		{
			return num;
		}
		return a.id.CompareTo(b.id);
	}

	private static int CompareBagItemsByRate(HomeExchangeBagItemData a, HomeExchangeBagItemData b)
	{
		int num = b.finalPriceChangePercent.CompareTo(a.finalPriceChangePercent);
		if (num != 0)
		{
			return num;
		}
		return CompareBagItemsBySortord(a, b);
	}

	private void SortBagItems()
	{
		if (m_sortSwitch != null && m_sortSwitch.isOn)
		{
			m_bagItems.Sort(CompareBagItemsByRate);
		}
		else
		{
			m_bagItems.Sort(CompareBagItemsBySortord);
		}
	}

	public void OnModuleEvent(UIEntity sender, E_Event eve, int index)
	{
		if (eve == E_Event.SelectBagItem)
		{
			SelectBagItem(index);
		}
	}

	private void OnSwitchToMode(bool down)
	{
		if (!(m_toggleGroup == null))
		{
			if (m_toggleGroup.selected == 1)
			{
				m_toggleGroup.selected = 0;
			}
			else
			{
				m_toggleGroup.selected = 1;
			}
			AudioManager.Play("Play_SFX_System_UI_General_Icon_Dot_Click_L4");
		}
	}

	private void OnShift(bool down)
	{
		_ShiftDown = down;
	}

	private void OnCtrl(bool down)
	{
		_CrtlDown = down;
	}

	private void OnUITouch(Gesture gesture)
	{
		_lastSelectedIdx = -1;
	}

	private static bool IsCtrlKeyPressed()
	{
		if (InputManager.GetCurrentDevice(includeVirtualMouse: false) is Gamepad gamepad && InputManager.IsEnableGamePad)
		{
			if (!gamepad.rightTrigger.isPressed)
			{
				return gamepad.rightTrigger.ReadValue() > 0.1f;
			}
			return true;
		}
		if (!Input.GetKey(KeyCode.LeftControl))
		{
			return Input.GetKey(KeyCode.RightControl);
		}
		return true;
	}

	private static bool IsShiftKeyPressed()
	{
		if (InputManager.GetCurrentDevice(includeVirtualMouse: false) is Gamepad gamepad && InputManager.IsEnableGamePad)
		{
			if (!gamepad.rightShoulder.isPressed)
			{
				return gamepad.rightTrigger.ReadValue() > 0.1f;
			}
			return true;
		}
		return Input.GetKey(KeyCode.LeftShift);
	}

	public void Refresh()
	{
		RefreshBoxItems();
		RefreshBagItems();
	}

	public void RefreshBoxItems()
	{
		int count = m_exchangeModule.ExchangeBoxData.itemList.Count;
		if (InputManager.IsEnableGamePad && count <= 0 && UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "AreaSellBag" })
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "Default", isReplace: true);
		}
		if (_lastBoxItemCount < 0)
		{
			_lastBoxItemCount = count;
		}
		if (_lastBoxItemCount < count)
		{
			_addBoxItemCount = count - _lastBoxItemCount;
		}
		else
		{
			_addBoxItemCount = 0;
		}
		_lastBoxItemCount = count;
		double num = Math.Ceiling((float)count / 16f);
		if (num < 1.0)
		{
			num = 1.0;
		}
		int num2 = (int)num * 16 + 4;
		m_boxGridView.IsRefreshType = m_boxGridView.totalCount > 0;
		if (m_boxGridView.totalCount == 0)
		{
			m_boxGridView.totalCount = num2;
			m_boxGridView.ReloadData();
		}
		else
		{
			if (m_boxGridView.totalCount != num2)
			{
				m_boxGridView.ReloadDataAndKeepView(num2);
			}
			for (int i = 0; i < m_boxGridView.totalCount; i++)
			{
				if (m_boxGridView.GetCSharpItemById(i) is CellHomeExchangeSellBoxItem cellHomeExchangeSellBoxItem)
				{
					OnBoxItemAdd(cellHomeExchangeSellBoxItem.gameObject, i, isAnim: false, cellHomeExchangeSellBoxItem);
				}
			}
		}
		RefreshTotalPrice();
		m_txtWeekLimit.Value = string.Format(TDWordsTable.GetValue("ui_exchange_order_weeklimit"), m_exchangeModule.ExchangeBoxData.weekIncome, m_exchangeModule.weekLimitIncome);
	}

	private void RefreshTotalPrice()
	{
		int num = m_boxData.CalculateItemsPrice();
		if (_lastBoxTotalPrice != num)
		{
			_priceTween?.Kill();
			if (num > _lastBoxTotalPrice)
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_Exchange_ExpectedIncome");
			}
			m_animation.playAnimation = "anim_home_exchange_sell_switch";
			_lastBoxTotalPrice = num;
			_priceTween = DOTween.To(() => _currentBoxTotalPrice, (int v) =>
			{
				_currentBoxTotalPrice = v;
				m_txtTotalPrice1.Value = $"{_currentBoxTotalPrice}";
				m_txtTotalPrice2.Value = $"{_currentBoxTotalPrice}";
			}, _lastBoxTotalPrice, 0.333f).SetEase(Ease.InOutSine);
		}
	}

	private void GetBagItemList()
	{
		if (m_bagItems == null)
		{
			m_bagItems = new List<HomeExchangeBagItemData>();
		}
		m_exchangeModule.FillAllExchangeItem(m_bagSourceList);
		RefreshFilterTypeSetIfDirty();
		int count = 0;
		EnsureBagItemsCapacity(m_bagSourceList.Count);
		for (int i = 0; i < m_bagSourceList.Count; i++)
		{
			HomeExchangeBagItemData homeExchangeBagItemData = m_bagSourceList.get_Item(i);
			if (homeExchangeBagItemData.id != 0 && PassBagItemFilter(homeExchangeBagItemData))
			{
				m_bagItems.set_Item(count++, homeExchangeBagItemData);
			}
		}
		TrimBagItems(count);
		SortBagItems();
	}

	public void RefreshBagItems()
	{
		m_bagRefreshCount = 0;
		GetBagItemList();
		if (m_bagGridView.totalCount != m_bagItems.Count)
		{
			SelectBagItem(-1);
		}
		int totalCount = m_bagGridView.totalCount;
		m_bagGridView.IsRefreshType = totalCount != 0;
		m_bagGridView.totalCount = m_bagItems.Count;
		if (m_bagScrollToIndex >= 0 && m_bagGridView.totalCount > 0)
		{
			m_bagGridView.ScrollToCellImmediate(m_bagScrollToIndex);
			m_bagScrollToIndex = -1;
		}
		else if (totalCount == 0)
		{
			m_bagGridView.ReloadData();
		}
		else
		{
			m_bagGridView.RefreshCells();
		}
	}

	private void Update(float dt = 0f)
	{
		if (m_bagRefreshCount > 0)
		{
			RefreshBagItems();
		}
	}

	private void OnExchangeInfoRefresh(EHomeStoreEvent id, VarList data)
	{
		RefreshBoxItems();
		m_bagRefreshCount++;
	}

	private void OnHistoryRefresh(EHomeStoreEvent id, VarList data)
	{
		CheckAndOpenHistory();
	}

	private void OnExchangeBoxDataRefresh(EHomeStoreEvent id, VarList data)
	{
		RefreshBoxItems();
	}

	private void OnBagItemRefresh(EBagEvent id, VarList data)
	{
		m_bagRefreshCount++;
	}

	private void OnBagItemAdd(GameObject go, int idx, bool isAnim, CellHomeExchangeSellBagItem cell)
	{
		cell.SetData(m_bagItems.get_Item(idx), idx);
		m_bagGridView.SetTableComponent(bAdd: true, idx, cell);
	}

	private void OnItemUnUse(LTableViewCell cell)
	{
		m_bagGridView.SetTableComponent(bAdd: false, cell.id);
	}

	private void OnBoxItemAdd(GameObject go, int idx, bool isAnim, CellHomeExchangeSellBoxItem cell)
	{
		int count = m_boxData.itemList.Count;
		if (idx < count)
		{
			cell.SetData(m_boxData.itemList.get_Item(idx), idx >= count - _addBoxItemCount);
		}
		else
		{
			cell.SetEmpty();
		}
	}

	private void CheckAndOpenNews()
	{
		if (!StoreManager.GetStore<HomeStore>().ExchangeModule.IsNewsPanelOpenedToday() && UIManager.GetPage(PageHomeExchangeNews.PageName) == null)
		{
			UIManager.Open(PageHomeExchangeNews.PageName);
		}
	}

	private void CheckAndOpenHistory()
	{
		if (!StoreManager.GetStore<HomeStore>().ExchangeModule.IsIncomeHistoryOpenedToday() && UIManager.GetPage(PageHomeExchangeIncomeHistory.PageName) == null)
		{
			StoreManager.GetStore<HomeStore>().ExchangeModule.OpenHistoyPanel(needTip: false);
		}
	}

	private void ExecuteBagItemShortcut(int index, bool addAll)
	{
		HomeExchangeBagItemData itemData = m_bagItems.get_Item(index);
		int maxAddableNum = m_exchangeModule.GetMaxAddableNum(itemData);
		if (maxAddableNum == 0)
		{
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.Get("tips_exchange_sell_limit"));
			return;
		}
		int num = (addAll ? maxAddableNum : Math.Min(maxAddableNum, itemData.num / 2));
		m_exchangeModule.ReqAddExchangeBoxItem(itemData.id, num, itemData.guid, AfterAddToBox);
	}

	private void SelectBagItem(int index)
	{
		if (index == _lastSelectedIdx)
		{
			_lastSelectedIdx = -1;
			return;
		}
		_lastSelectedIdx = -1;
		_CrtlDown = IsCtrlKeyPressed();
		_ShiftDown = IsShiftKeyPressed();
		int num = selecstBagItemIdx;
		if (index >= 0)
		{
			bool flag = false;
			if (AppConfigManager.IsPcPlatformForUI || (AppConfigManager.IsMobilePlatformForUI && InputManager.IsEnableGamePad))
			{
				if (_CrtlDown)
				{
					flag = true;
					selecstBagItemIdx = -1;
					ExecuteBagItemShortcut(index, addAll: true);
				}
				else if (_ShiftDown)
				{
					flag = true;
					selecstBagItemIdx = -1;
					ExecuteBagItemShortcut(index, addAll: false);
				}
			}
			if (!flag)
			{
				if (m_toggleGroup.selected == 0)
				{
					if (index == selecstBagItemIdx)
					{
						selecstBagItemIdx = -1;
					}
					else
					{
						selecstBagItemIdx = index;
					}
				}
				else
				{
					selecstBagItemIdx = -1;
					HomeExchangeBagItemData itemData = m_bagItems.get_Item(index);
					int maxAddableNum = m_exchangeModule.GetMaxAddableNum(itemData);
					if (maxAddableNum == 0)
					{
						AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.Get("tips_exchange_sell_limit"));
						return;
					}
					m_exchangeModule.ReqAddExchangeBoxItem(itemData.id, maxAddableNum, itemData.guid, AfterAddToBox);
				}
			}
			if (num >= 0 && TryGetBagCell(num, out var cell))
			{
				cell.OnSelectItem(selecstBagItemIdx);
				num = -1;
			}
		}
		else
		{
			selecstBagItemIdx = -1;
		}
		if (selecstBagItemIdx >= 0)
		{
			if (TryGetBagCell(selecstBagItemIdx, out var cell2))
			{
				cell2.OnSelectItem(selecstBagItemIdx);
			}
			StartWaitOpenBagItemTipTimer(selecstBagItemIdx);
		}
		else
		{
			if (num >= 0 && TryGetBagCell(num, out var cell3))
			{
				cell3.OnSelectItem(selecstBagItemIdx);
			}
			StopWaitOpenBagItemTipTimer();
		}
	}

	private bool TryGetBagCell(int index, out CellHomeExchangeSellBagItem cell)
	{
		cell = m_bagGridView?.GetCSharpItemById(index) as CellHomeExchangeSellBagItem;
		return cell != null;
	}

	private void StartWaitOpenBagItemTipTimer(int index)
	{
		StopWaitOpenBagItemTipTimer();
		m_waitOpenBagItemTipIndex = index;
		m_waitOpenBagItemTipTick = 0;
		m_waitOpenBagItemTipWaitFirstTick = true;
		m_maskActive.Value = true;
		m_timer?.AddTimer("WaitOpenBagItemTipBubble", WaitOpenBagItemTipBubble, 0.016f);
	}

	private void StopWaitOpenBagItemTipTimer()
	{
		m_timer?.RemoveTimer("WaitOpenBagItemTipBubble");
		m_waitOpenBagItemTipIndex = -1;
		m_waitOpenBagItemTipTick = 0;
		m_waitOpenBagItemTipWaitFirstTick = false;
		m_maskActive.Value = false;
	}

	private void WaitOpenBagItemTipBubble(float dt = 0f)
	{
		if (m_waitOpenBagItemTipWaitFirstTick)
		{
			m_waitOpenBagItemTipWaitFirstTick = false;
			return;
		}
		int waitOpenBagItemTipIndex = m_waitOpenBagItemTipIndex;
		if (waitOpenBagItemTipIndex < 0 || waitOpenBagItemTipIndex != selecstBagItemIdx)
		{
			StopWaitOpenBagItemTipTimer();
			return;
		}
		if (TryGetBagCell(waitOpenBagItemTipIndex, out var cell))
		{
			RectTransform cellRect = cell.gameObject.transform as RectTransform;
			if (IsCellFullyVisibleInViewport(cellRect) || Mathf.Abs(GetCellMoveDeltaYToViewport(cellRect)) <= 0.01f)
			{
				OpenBagItemTipBubble(waitOpenBagItemTipIndex, cell);
				StopWaitOpenBagItemTipTimer();
				return;
			}
			MoveContentTowardsViewport(cellRect, dt);
		}
		m_waitOpenBagItemTipTick++;
		if (m_waitOpenBagItemTipTick >= 30)
		{
			if (waitOpenBagItemTipIndex == selecstBagItemIdx && TryGetBagCell(waitOpenBagItemTipIndex, out cell))
			{
				OpenBagItemTipBubble(waitOpenBagItemTipIndex, cell);
			}
			StopWaitOpenBagItemTipTimer();
		}
	}

	private void AfterAddToBox()
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_Exchange_PutInBag");
	}

	private void ShowSellBaseMaterialTip()
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.Get("notice_exchange_sell_base_material");
		pageCommonTipParams.hideConfirm = false;
		pageCommonTipParams.hideCancel = false;
		pageCommonTipParams.showNoMoreType = EShowNoMoreType.CurLogin;
		pageCommonTipParams.showNoMoreKey = "pageHomeExchangeSellBaseMaterial";
		pageCommonTipParams.confirmCallback = () =>
		{
			m_exchangeModule.ReqSettleImmediately();
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void ShowSellImmediatelyTip()
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.Get("notice_exchange_sell_immediately");
		pageCommonTipParams.hideConfirm = false;
		pageCommonTipParams.hideCancel = false;
		pageCommonTipParams.showNoMoreType = EShowNoMoreType.CurLogin;
		pageCommonTipParams.showNoMoreKey = "pageHomeExchangeSell";
		pageCommonTipParams.confirmCallback = () =>
		{
			m_exchangeModule.ReqSettleImmediately();
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private bool HasBaseMaterialInBox()
	{
		foreach (HomeExchangeBoxItemData item in m_boxData.itemList)
		{
			TDHomeExchangeItem exchangeTpl = item.exchangeTpl;
			if (exchangeTpl.type != 3)
			{
				continue;
			}
			exchangeTpl = item.exchangeTpl;
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(exchangeTpl.itemId, showErrorTips: false);
			if (data.rowOffset != 0)
			{
				switch (data.type)
				{
				case 300:
				case 301:
				case 302:
				case 303:
				case 305:
				case 308:
				case 309:
					return true;
				}
			}
		}
		return false;
	}

	private bool IsCellFullyVisibleInViewport(RectTransform cellRect)
	{
		if (cellRect == null || m_bagGridView == null || m_bagGridView.viewport == null)
		{
			return false;
		}
		RectTransform viewport = m_bagGridView.viewport;
		Rect rect = viewport.rect;
		Matrix4x4 worldToLocalMatrix = viewport.worldToLocalMatrix;
		Vector3[] array = new Vector3[4];
		cellRect.GetWorldCorners(array);
		float num = float.MaxValue;
		float num2 = float.MinValue;
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector = worldToLocalMatrix.MultiplyPoint3x4(array[i]);
			num = Mathf.Min(num, vector.y);
			num2 = Mathf.Max(num2, vector.y);
		}
		if (num >= rect.yMin - 0.5f)
		{
			return num2 <= rect.yMax + 0.5f;
		}
		return false;
	}

	private void MoveContentTowardsViewport(RectTransform cellRect, float dt)
	{
		if (!(cellRect == null) && !(m_bagGridView == null) && !(m_bagGridView.viewport == null) && !(m_bagGridView.content == null))
		{
			float cellMoveDeltaYToViewport = GetCellMoveDeltaYToViewport(cellRect);
			if (!(Mathf.Abs(cellMoveDeltaYToViewport) <= 0.01f))
			{
				float num = ((dt > 0f) ? dt : 0.016f);
				float num2 = 1800f * num;
				float num3 = Mathf.Clamp(cellMoveDeltaYToViewport, 0f - num2, num2);
				m_bagGridView.StopMovement();
				Vector2 anchoredPosition = m_bagGridView.content.anchoredPosition;
				anchoredPosition.y += num3;
				m_bagGridView.content.anchoredPosition = anchoredPosition;
			}
		}
	}

	private float GetCellMoveDeltaYToViewport(RectTransform cellRect)
	{
		if (cellRect == null || m_bagGridView == null || m_bagGridView.viewport == null)
		{
			return 0f;
		}
		RectTransform viewport = m_bagGridView.viewport;
		Rect rect = viewport.rect;
		Matrix4x4 worldToLocalMatrix = viewport.worldToLocalMatrix;
		Vector3[] array = new Vector3[4];
		cellRect.GetWorldCorners(array);
		float num = float.MaxValue;
		float num2 = float.MinValue;
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector = worldToLocalMatrix.MultiplyPoint3x4(array[i]);
			num = Mathf.Min(num, vector.y);
			num2 = Mathf.Max(num2, vector.y);
		}
		if (num2 > rect.yMax)
		{
			return rect.yMax - num2;
		}
		if (num < rect.yMin)
		{
			return rect.yMin - num;
		}
		return 0f;
	}

	private void OpenBagItemTipBubble(int index, CellHomeExchangeSellBagItem cell)
	{
		if (cell != null && index >= 0 && index < m_bagItems.Count && !(m_rectBagItemTipAnchor == null))
		{
			HomeExchangeBagItemData homeExchangeBagItemData = m_bagItems.get_Item(index);
			int maxAddableNum = m_exchangeModule.GetMaxAddableNum(homeExchangeBagItemData);
			if (maxAddableNum == 0)
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.Get("tips_exchange_sell_limit"));
				return;
			}
			UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
			uITipBubbleParams.prefabPath = "UI/Pages/Home/HomeExchange/moduleExchangeNumOperate.prefab";
			uITipBubbleParams.moduleType = typeof(ModuleExchangeNumOperate);
			uITipBubbleParams.trans = m_rectBagItemTipAnchor;
			uITipBubbleParams.pointTo = 2;
			uITipBubbleParams.bCanTouch = true;
			uITipBubbleParams.alpha = 0f;
			uITipBubbleParams.borderDistance = new Vector2(0f, 0f);
			uITipBubbleParams.transSize = new Vector2(0f, 0f);
			uITipBubbleParams.bHideArrow = true;
			uITipBubbleParams.posOffset = new Vector2(0f, 68f);
			ModuleExchangeNumOperateOption moduleExchangeNumOperateOption = ClassManager.Get<ModuleExchangeNumOperateOption>();
			moduleExchangeNumOperateOption.data = homeExchangeBagItemData;
			moduleExchangeNumOperateOption.maxNum = maxAddableNum;
			moduleExchangeNumOperateOption.OnCloseCallback = OnTipBubbleClose;
			uITipBubbleParams.moduleOptions = moduleExchangeNumOperateOption;
			UIManager.Open("pageTipBubbleNew", uITipBubbleParams);
		}
	}

	private void OnTipBubbleClose()
	{
		int lastSelectedIdx = selecstBagItemIdx;
		SelectBagItem(selecstBagItemIdx);
		_lastSelectedIdx = lastSelectedIdx;
	}

	private void OnClickRenown()
	{
		UIManager.Open("pageReputation");
	}
}
