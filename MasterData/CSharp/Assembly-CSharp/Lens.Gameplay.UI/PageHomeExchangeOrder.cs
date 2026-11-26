using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("PageHomeExchangeOrder")]
public class PageHomeExchangeOrder : Page, IModuleEventSystem<PageHomeExchangeOrder.E_Event, uint>, IUISystem
{
	public enum E_Event
	{
		SubmitOrder,
		RefreshOrder
	}

	private struct SlotData
	{
		public int index;

		public uint guid;

		public bool isValid;
	}

	protected const string EXCHANGE_CLICK = "exchangeClick";

	protected const string REPUTATION_CLICK = "reputationClick";

	protected const string NEWS_CLICK = "newsClick";

	protected const string REFRESH_TIMES = "refreshTimes";

	protected const string REFRESH_COUNT_DOWN = "refreshCountDown";

	protected const string ACTIVE_EMPTY = "active_Empty";

	protected const string LEAVE_EMPTY = "leaveEmpty";

	protected const string ORDER_NUM_LIMIT = "orderNumLimit";

	protected LButtonBinderWrap<UnityAction> m_exchangeClick;

	protected LButtonBinderWrap<UnityAction> m_reputationClick;

	protected LButtonBinderWrap<UnityAction> m_newsClick;

	protected LTextMeshProUGUIBinderWrap<string> m_refreshTimes;

	protected LTextMeshProUGUIBinderWrap<string> m_refreshCountDown;

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected GameObjectBinderWrapBool m_leaveEmpty;

	protected LTextMeshProUGUIBinderWrap<string> m_orderNumLimit;

	protected const string GRID_ORDER = "grid_order";

	protected const string MODULE_MONTHLY_CARD_BUFF = "moduleMonthlyCardBuff";

	protected const string ANIMATION = "animation";

	protected const string COIN = "coin";

	protected LGridView m_gridOrder;

	protected RectTransform m_moduleMonthlyCardBuff;

	protected Animation m_animation;

	protected ParticleSystem m_coin;

	public static readonly string PageName = "PageHomeExchangeOrder";

	private TimerComponent m_timer;

	private PageHomeExchangeSellAndOrderContent _contentPage;

	private ModuleMonthlyCardBuff m_monthlyCardBuffModule;

	private HomeStoreModule_Order m_orderModule;

	private int m_orderRefreshCount;

	private bool isSwitch;

	private bool _tempRefreshBan;

	private bool _isInSellAnima;

	private bool _isFirstIn = true;

	private TableComponent<CellHomeOrderItem> m_orderScrollBindCellHomeOrderItemTable;

	private int completedSlotId = -1;

	private int _orderNumLimit = 15;

	private const int ORDER_GRID_COLUMN_COUNT = 4;

	private const float NAV_SCROLL_SPEED = 5000f;

	private List<SlotData> m_slotData = new List<SlotData>();

	private int m_currentOrderCount;

	private const string DEFAULT_AREA_NAME = "Default";

	private const string REWARD_AREA_NAME = "AreaItem";

	private const string PAGE_AREA_NAME = "AreaPage";

	public bool canSwitchToReward { get; set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_gridOrder = bind.GetComponent<LGridView>("grid_order");
		m_moduleMonthlyCardBuff = bind.GetComponent<RectTransform>("moduleMonthlyCardBuff");
		m_animation = bind.GetComponent<Animation>("animation");
		m_coin = bind.GetComponent<ParticleSystem>("coin");
		m_exchangeClick = new LButtonBinderWrap<UnityAction>("exchangeClick", bind);
		m_reputationClick = new LButtonBinderWrap<UnityAction>("reputationClick", bind);
		m_newsClick = new LButtonBinderWrap<UnityAction>("newsClick", bind);
		m_refreshTimes = new LTextMeshProUGUIBinderWrap<string>("refreshTimes", bind);
		m_refreshCountDown = new LTextMeshProUGUIBinderWrap<string>("refreshCountDown", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("active_Empty", bind);
		m_leaveEmpty = new GameObjectBinderWrapBool("leaveEmpty", bind);
		m_orderNumLimit = new LTextMeshProUGUIBinderWrap<string>("orderNumLimit", bind);
	}

	public override void Created()
	{
		m_orderScrollBindCellHomeOrderItemTable = AddComponent<TableComponent<CellHomeOrderItem>>();
		m_monthlyCardBuffModule = AddModule<ModuleMonthlyCardBuff, GameObject>(this, m_moduleMonthlyCardBuff.gameObject);
		LGridView gridOrder = m_gridOrder;
		gridOrder.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridOrder.cellOnUseDelegate, new CellOnUseDelegate(OnGridOrderItemUse));
		LGridView gridOrder2 = m_gridOrder;
		gridOrder2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(gridOrder2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnGridOrderItemUnUse));
		m_newsClick.Add = () =>
		{
			UIManager.Open(PageHomeExchangeNews.PageName);
		};
		m_exchangeClick.Add = () =>
		{
			isSwitch = true;
			Close();
			PageHomeExchangeOption pageHomeExchangeOption2 = ClassManager.Get<PageHomeExchangeOption>();
			pageHomeExchangeOption2.ContentPage = _contentPage;
			UIManager.Open(PageHomeExchangeSell.PageName, pageHomeExchangeOption2);
		};
		m_reputationClick.Add = () =>
		{
			UIManager.Open("pageReputation");
		};
		if (options != null && options is PageHomeExchangeOption pageHomeExchangeOption)
		{
			_contentPage = pageHomeExchangeOption.ContentPage;
		}
		_isFirstIn = true;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		_orderNumLimit = TDGameTable.GetDataByDefaultInt("HOME_ORDER_LIMIT", _orderNumLimit);
		m_coin.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
		isSwitch = false;
		HomeStoreModule_Order orderModule = StoreManager.GetStore<HomeStore>().OrderModule;
		m_orderModule = orderModule;
		m_timer = AddComponent<TimerComponent>();
		RebuildSlotData();
		Refresh();
		RefreshTopBar();
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeExchangeOrderBoardRefresh, OnOrderRefresh);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, OnBagItemRefresh);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessoryPartChange, OnBagItemRefresh);
		LuaShitManager.L_GameEventStore.DoStoreListenCallFunc("gameStore_refreshDayChange", OnDayChange);
		_contentPage?.PlayTimeline("Front");
		AudioManager.Play("Play_SFX_System_UI_Order_Open");
		StoreManager.GetStore<HomeStore>().OrderModule.ReqExchangeOrderBoard();
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L1, OnSwitchToPage);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L3, OnSwitchToReward);
	}

	public override void OnShow()
	{
		base.OnShow();
		m_coin.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
		m_timer.AddTimer("SecondCountDown", CountDownRefresh, 1f);
		m_timer.AddTimer("Update", Update);
		if (!_isFirstIn)
		{
			Refresh();
		}
		RefreshTopBar();
		_isFirstIn = false;
		UIPageAreaStateMachine.instance.TryRestorePageAreaStates(name);
		if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && pageAreaState.areaName != "Default")
		{
			UIPageAreaStateMachine.instance.Pop();
			UIPageAreaStateMachine.instance.GetPageAreaState(name, "Default")?.SetSelectedIndex(0);
		}
	}

	public override void OnTopChange()
	{
		base.OnTopChange();
		if (!UIManager.IsPageInStackTop(PageName))
		{
			m_coin.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
		}
	}

	private void RefreshTopBar()
	{
	}

	public override void OnHide()
	{
		base.OnHide();
		m_timer?.ClearTimer();
		_tempRefreshBan = false;
		_isInSellAnima = false;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer?.ClearTimer();
		LGridView gridOrder = m_gridOrder;
		gridOrder.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(gridOrder.refreshCellsFinish, new RefreshCellsFinish(OnGridOrderRefreshFinish));
		LuaShitManager.L_GameEventStore.DoStoreListenCallFunc("gameStore_refreshDayChange", OnDayChange);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeExchangeOrderBoardRefresh, OnOrderRefresh);
		if (!isSwitch)
		{
			StoreManager.GetStore<HomeStore>().ExchangeModule.ReqClearExchangeBoxItem();
			_contentPage?.ClosePage();
		}
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L1, OnSwitchToPage);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L3, OnSwitchToReward);
		UIManager.Close(PageHomeExchangeNews.PageName);
		UIManager.Close(PageHomeExchangeIncomeHistory.PageName);
	}

	private void OnSwitchToPage(bool isPressed)
	{
		if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "Default" })
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "AreaPage");
		}
	}

	private void OnSwitchToReward(bool isPressed)
	{
		if (canSwitchToReward && UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "Default" })
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "AreaItem", isReplace: false, 0, 0);
		}
	}

	public void OnModuleEvent(UIEntity sender, E_Event eve, uint guid)
	{
		switch (eve)
		{
		case E_Event.SubmitOrder:
			if (!_isInSellAnima && m_slotData.FindIndex((SlotData x) => x.guid == guid) >= 0)
			{
				_tempRefreshBan = true;
				m_orderModule.ReqFinishOrder(guid, () =>
				{
					GameAudioManager.PlaySound("Play_SFX_System_UI_Exchange_SubmitOrder");
					OnOrderFinish(guid);
				}, CancelRefreshBan);
			}
			break;
		case E_Event.RefreshOrder:
		{
			if (_tempRefreshBan)
			{
				break;
			}
			uint num = 0u;
			HomeStoreModule_Order orderModule = StoreManager.GetStore<HomeStore>().OrderModule;
			if (orderModule?.OrderBoardData != null)
			{
				num = orderModule.OrderBoardData.refreshTimes;
			}
			if (num != 0)
			{
				_tempRefreshBan = true;
				int orderIndex = m_slotData.FindIndex((SlotData x) => x.guid == guid);
				StoreManager.GetStore<HomeStore>().OrderModule.ReqRefreshOneOrder(guid, () =>
				{
					GameAudioManager.PlaySound("Play_SFX_System_UI_Exchange_ChangeOrder");
					OnOrderRefresh(orderIndex);
				}, CancelRefreshBan);
			}
			else
			{
				WorldAdapter.ShowFlyMsg("ui_order_change_limit", isWordsKey: true);
			}
			break;
		}
		}
	}

	private void OnDayChange()
	{
		RefreshOrderList();
	}

	private void OnOrderFinish(uint guid)
	{
		foreach (var (num2, uIModule2) in m_gridOrder.tableComponent)
		{
			if (uIModule2 is CellHomeOrderItem cellHomeOrderItem && guid == cellHomeOrderItem.Guid)
			{
				cellHomeOrderItem.PlaySubmitAnimation();
				completedSlotId = num2;
				break;
			}
		}
		LGridView gridOrder = m_gridOrder;
		gridOrder.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(gridOrder.refreshCellsFinish, new RefreshCellsFinish(OnGridOrderRefreshFinish));
		LGridView gridOrder2 = m_gridOrder;
		gridOrder2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(gridOrder2.refreshCellsFinish, new RefreshCellsFinish(OnGridOrderRefreshFinish));
		if (!_isInSellAnima)
		{
			m_timer.RemoveTimer("OnSellAnimaEnd");
			m_timer.AddTimerOnce("OnSellAnimaEnd", OnSellAnimaEnd, 1.63f);
		}
		if (_contentPage.IsPlayingFinishOrder())
		{
			return;
		}
		_contentPage.PlayTimeline("FinishOrder");
		m_timer.RemoveTimer("CoinAnimation");
		m_timer.AddTimerOnce("CoinAnimation", (float dt) =>
		{
			if (UIManager.IsPageInStackTop(PageName))
			{
				m_coin.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
				m_coin.Play(withChildren: true);
			}
		}, 1.63f);
	}

	private void OnOrderRefresh(int orderIndex)
	{
		HomeExchangeOrderData data = m_orderModule.OrderBoardData.orderList.get_Item(m_slotData.get_Item(orderIndex).index);
		CellHomeOrderItem cell = m_gridOrder.tableComponent.get_Item(orderIndex) as CellHomeOrderItem;
		cell?.PlayRefreshAnimation();
		m_animation.Play("anim_home_exchange_order_fresh");
		m_timer.RemoveTimer("RefreshCellData");
		m_timer.AddTimerOnce("RefreshCellData", (float dt) =>
		{
			cell?.SetData(data, isValid: true);
		}, 0.433f);
		m_timer.RemoveTimer("RecoverRefresh");
		m_timer.AddTimerOnce("RecoverRefresh", CancelRefreshBanTimer, 1f);
	}

	private void RebuildSlotData()
	{
		m_slotData.Clear();
		m_currentOrderCount = m_orderModule.OrderBoardData.orderList.Count;
		for (int i = 0; i < m_currentOrderCount; i++)
		{
			HomeExchangeOrderData homeExchangeOrderData = m_orderModule.OrderBoardData.orderList.get_Item(i);
			m_slotData.Add(new SlotData
			{
				index = i,
				guid = homeExchangeOrderData.guid,
				isValid = true
			});
		}
	}

	private void OnSellAnimaEnd(float dt)
	{
		_isInSellAnima = true;
		CancelRefreshBanTimer();
	}

	private void CancelRefreshBanTimer(float dt = 0f)
	{
		CancelRefreshBan();
		RefreshOrderList();
	}

	private void CancelRefreshBan()
	{
		_isInSellAnima = false;
		_tempRefreshBan = false;
	}

	public void Refresh()
	{
		RefreshOrderList();
		CountDownRefresh();
	}

	public void RefreshOrderList()
	{
		m_orderRefreshCount = 0;
		m_refreshTimes.Value = string.Format(TDWordsTable.Get("ui_exchange_order_refresh_num"), m_orderModule.OrderBoardData.refreshTimes);
		if (!_tempRefreshBan)
		{
			m_orderNumLimit.Value = StringTool.Format(TDWordsTable.Get("ui_home_exchange_order_limit"), m_orderModule.OrderBoardData.orderList.Count, _orderNumLimit);
			int count = m_slotData.Count;
			if (m_gridOrder.totalCount == 0)
			{
				m_gridOrder.totalCount = count;
				m_gridOrder.ReloadData();
			}
			else
			{
				m_gridOrder.totalCount = count;
				m_gridOrder.RefreshCells();
			}
			m_activeEmpty.Value = m_orderModule.OrderBoardData.orderList.Count == 0;
		}
	}

	private void Update(float dt = 0f)
	{
		if (m_orderRefreshCount > 0)
		{
			RefreshOrderList();
		}
	}

	private void CountDownRefresh(float dt = 0f)
	{
		m_refreshCountDown.Value = string.Format(TDWordsTable.Get("ui_challenge_02"), TimeUtility.LeftCountdownShow(m_orderModule.OrderBoardData.endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD));
	}

	private void OnGridOrderItemUse(LTableViewCell cell, bool isStart, bool isReload)
	{
		CellHomeOrderItem cellHomeOrderItem = m_orderScrollBindCellHomeOrderItemTable.Spawn(cell.gameObject, cell.id);
		SlotData slotData = m_slotData.get_Item(cell.id);
		if (!slotData.isValid)
		{
			cellHomeOrderItem.SetData(default, isValid: false);
		}
		else
		{
			cellHomeOrderItem.SetData(m_orderModule.OrderBoardData.orderList.get_Item(slotData.index), isValid: true);
		}
		m_gridOrder.SetTableComponent(bAdd: true, cell.id, cellHomeOrderItem);
		cellHomeOrderItem.BtnGamepad.OnFindSelectable += OnBtnGampadNavigation;
	}

	private void OnGridOrderItemUnUse(LTableViewCell cell)
	{
		m_gridOrder.tableComponent.TryGetValue(cell.id, out var value);
		(value as CellHomeOrderItem).BtnGamepad.OnFindSelectable -= OnBtnGampadNavigation;
		m_orderScrollBindCellHomeOrderItemTable.Despawn(cell.id);
		m_gridOrder.SetTableComponent(bAdd: false, cell.id);
	}

	private void OnOrderRefresh(EHomeStoreEvent id, VarList data)
	{
		if (m_currentOrderCount == m_orderModule.OrderBoardData.orderList.Count)
		{
			int num = 0;
			for (int i = 0; i < m_slotData.Count; i++)
			{
				SlotData value = m_slotData.get_Item(i);
				if (value.isValid && value.guid != m_orderModule.OrderBoardData.orderList.get_Item(value.index).guid)
				{
					num++;
					value.guid = m_orderModule.OrderBoardData.orderList.get_Item(value.index).guid;
					m_slotData.set_Item(i, value);
				}
			}
			if (num > 1)
			{
				RebuildSlotData();
			}
		}
		else if (m_currentOrderCount > m_orderModule.OrderBoardData.orderList.Count)
		{
			List<HomeExchangeOrderData> orderList = m_orderModule.OrderBoardData.orderList;
			int num2 = 0;
			for (int j = 0; j < m_slotData.Count; j++)
			{
				SlotData slot = m_slotData.get_Item(j);
				if (slot.isValid)
				{
					int num3 = orderList.FindIndex((HomeExchangeOrderData x) => x.guid == slot.guid);
					if (num3 == -1)
					{
						slot.isValid = false;
						slot.guid = 0u;
					}
					else
					{
						slot.index = num3;
						num2++;
					}
					m_slotData.set_Item(j, slot);
				}
			}
			if (num2 != orderList.Count)
			{
				RebuildSlotData();
			}
		}
		else
		{
			RebuildSlotData();
		}
		m_currentOrderCount = m_orderModule.OrderBoardData.orderList.Count;
		m_orderRefreshCount++;
	}

	private void OnBagItemRefresh(EBagEvent id, VarList data)
	{
		m_orderRefreshCount++;
	}

	private bool TryGetOrderCell(int index, out CellHomeOrderItem cell)
	{
		cell = m_orderScrollBindCellHomeOrderItemTable.GetCellByIndex(index);
		return cell != null;
	}

	public void Close()
	{
		UIManager.Close("PageHomeExchangeOrder");
	}

	private void OnBtnGampadNavigation(MoveDirection direction, Selectable selectable)
	{
		if (selectable != null)
		{
			return;
		}
		GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
		if (currentSelectedGameObject == null)
		{
			return;
		}
		int id = currentSelectedGameObject.GetComponentInParent<LTableViewCell>().id;
		switch (direction)
		{
		case MoveDirection.Up:
		{
			for (int num = id - 4; num >= 0; num -= 4)
			{
				if (m_slotData.get_Item(num).isValid)
				{
					ScrollToCellAndSelect(num);
					break;
				}
			}
			break;
		}
		case MoveDirection.Down:
		{
			for (int i = id + 4; i < m_slotData.Count; i += 4)
			{
				if (m_slotData.get_Item(i).isValid)
				{
					ScrollToCellAndSelect(i);
					break;
				}
			}
			break;
		}
		}
	}

	private void OnGridOrderRefreshFinish()
	{
		if (completedSlotId < 0)
		{
			LGridView gridOrder = m_gridOrder;
			gridOrder.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(gridOrder.refreshCellsFinish, new RefreshCellsFinish(OnGridOrderRefreshFinish));
		}
		else
		{
			if (!m_gridOrder.tableComponent.TryGetValue(completedSlotId, out var value) || !(value is CellHomeOrderItem { IsValid: false }))
			{
				return;
			}
			LGridView gridOrder2 = m_gridOrder;
			gridOrder2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(gridOrder2.refreshCellsFinish, new RefreshCellsFinish(OnGridOrderRefreshFinish));
			UIModule value2;
			int i;
			for (i = completedSlotId + 1; m_gridOrder.tableComponent.TryGetValue(i, out value2); i++)
			{
				if (value2 is CellHomeOrderItem { IsValid: not false } cellHomeOrderItem2)
				{
					completedSlotId = -1;
					cellHomeOrderItem2.BtnGamepad.Select();
					return;
				}
			}
			for (; i < m_slotData.Count; i++)
			{
				if (m_slotData.get_Item(i).isValid)
				{
					completedSlotId = -1;
					ScrollToCellAndSelect(i);
					return;
				}
			}
			i = completedSlotId - 1;
			UIModule value3;
			while (m_gridOrder.tableComponent.TryGetValue(i, out value3))
			{
				if (value3 is CellHomeOrderItem { IsValid: not false } cellHomeOrderItem3)
				{
					completedSlotId = -1;
					cellHomeOrderItem3.BtnGamepad.Select();
					return;
				}
				i--;
			}
			while (i >= 0)
			{
				if (m_slotData.get_Item(i).isValid)
				{
					completedSlotId = -1;
					ScrollToCellAndSelect(i);
					return;
				}
				i--;
			}
			completedSlotId = -1;
			navigationBinding.ResetCurrentArea();
		}
	}

	private void ScrollToCellAndSelect(int cellId)
	{
		m_gridOrder.ScrollToCell(cellId, 5000f, null, (int _) =>
		{
			if (m_gridOrder.tableComponent.TryGetValue(cellId, out var value) && value is CellHomeOrderItem cellHomeOrderItem)
			{
				cellHomeOrderItem.BtnGamepad.Select();
			}
		});
	}
}
