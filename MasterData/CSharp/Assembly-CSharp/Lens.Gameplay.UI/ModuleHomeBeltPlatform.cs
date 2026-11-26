using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleHomeBeltPlatform : UIModule
{
	public enum DisplayState
	{
		INIT,
		SHOWING,
		HIDING
	}

	public enum ECtrlShortCutSource
	{
		ModuleMainCityHome,
		InputMap,
		PageHomeBag,
		PageHomePlayerEdit
	}

	private bool m_isInitPlatform;

	public Action<int, int> OnClickCell;

	public Action<int, int> OnEnterCell;

	public Action<int, int> OnExitCell;

	public Action<int, int> OnPressCell;

	public Action OnChangeEmpty;

	public Action<int, int> OnTouchCell;

	public Action<int, int> OnDragCell;

	public Action<int, int> OnDragEndCell;

	private LList m_beltList;

	private TableComponent<CellIconHomeBelt> m_beltListTableComponent;

	private LList m_beltPageList;

	private TableComponent<CellHomeBeltNum> m_beltPageListTableComponent;

	private RectTransform m_rect_drag;

	private RectTransform m_tab_list;

	private RectTransform m_platformTrans;

	private Action m_refreshView;

	private int m_selectedViewIndex = -1;

	private bool m_isLongDrag;

	private int m_holdItemViewIndex = -1;

	private int m_endItemViewIndex = -1;

	private bool m_isDragging;

	private Vector2 m_dragStartPos = -1f * Vector2.one;

	private bool m_isHasAddBagShortCut;

	private TimerComponent m_timer;

	private int m_curPage;

	private HomeStore m_homeStore;

	private bool m_isBagPageShortCutRegistered;

	private IEventDispatcher<EHomeStoreEvent>.Listener m_onHomeStoreRefresh;

	private DisplayState m_displayState;

	private bool m_isHasSetBelt;

	private HomeShortcutBarType m_beltType = HomeShortcutBarType.HsbtCrop;

	private bool m_isCanSelect;

	private bool m_isGamepadCanSelect;

	private Dictionary<int, EInputKeyType> m_pageNumViewIndex2EInputKeyType = new Dictionary<int, EInputKeyType>
	{
		[1] = EInputKeyType.EMainNumber1,
		[2] = EInputKeyType.EMainNumber2,
		[3] = EInputKeyType.EMainNumber3,
		[4] = EInputKeyType.EMainNumber4,
		[5] = EInputKeyType.EMainNumber5,
		[6] = EInputKeyType.EMainNumber6,
		[7] = EInputKeyType.EMainNumber7,
		[8] = EInputKeyType.EMainNumber8
	};

	private RectTransform m_pcTrans;

	private LList m_pcBeltList;

	private LList m_pcBeltPageList;

	private LTabGroup m_pcBeltPageTabGroup;

	private LScrollView m_pcScrollView;

	private LImage m_pcDragImg;

	private LButton m_pcCropBagBtn;

	private LButton m_pcBuildBagBtn;

	private RectTransform m_mobileTrans;

	private LList m_mobileBeltList;

	private LList m_mobileBeltPageList;

	private LTabGroup m_mobileBeltPageTabGroup;

	private LScrollView m_mobileScrollView;

	private LImage m_mobileDragImg;

	private LButton m_mobileCropBagBtn;

	private LButton m_mobileBuildBagBtn;

	private LButton m_nextTabBtn;

	private LButton m_lastPageBtn;

	private LButton m_nextPageBtn;

	private RectTransform m_rect_content;

	private RectTransform m_rect_drag_pc;

	private RectTransform m_rect_drag_mobile;

	private RectTransform m_tip_pc;

	private RectTransform m_tip_mobile;

	private RectTransform m_tab_list_pc;

	private RectTransform m_tab_list_mobile;

	private RectTransform m_bagKeyNode;

	private Animation m_animation;

	private RectTransform m_activeBagKeyNode;

	private RectTransform m_activeGamepadTipsPC;

	private RectTransform m_rect_gamepadTipsReturn;

	private LTextMeshProUGUI m_txtGamepadTipsReturnPC;

	public bool isHasRegisterShortCut { get; private set; }

	public HashSet<ECtrlShortCutSource> registerShortCutSourceSet { get; private set; } = new HashSet<ECtrlShortCutSource>();

	public override void Created()
	{
		InitBindComponents();
		m_beltListTableComponent = AddComponent<TableComponent<CellIconHomeBelt>>();
		m_beltPageListTableComponent = AddComponent<TableComponent<CellHomeBeltNum>>();
		m_timer = AddComponent<TimerComponent>();
	}

	public void InitPlatformBind()
	{
		if (!m_isInitPlatform)
		{
			bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
			m_pcTrans.ActiveTrans(isPcPlatformForUI);
			m_mobileTrans.ActiveTrans(!isPcPlatformForUI);
			m_platformTrans = (isPcPlatformForUI ? m_pcTrans : m_mobileTrans);
			if (isPcPlatformForUI)
			{
				m_beltList = m_pcBeltList;
				m_beltPageList = m_pcBeltPageList;
				m_rect_drag = m_rect_drag_pc;
				m_tab_list = m_tab_list_pc;
			}
			else
			{
				m_beltList = m_mobileBeltList;
				m_beltPageList = m_mobileBeltPageList;
				m_rect_drag = m_rect_drag_mobile;
				m_tab_list = m_tab_list_mobile;
			}
			m_tab_list.ActiveTrans(isActive: true);
			m_pcCropBagBtn.transform.ActiveTrans(isActive: false);
			m_pcBuildBagBtn.transform.ActiveTrans(isActive: false);
			m_activeBagKeyNode.ActiveTrans(isActive: false);
			m_mobileCropBagBtn.transform.ActiveTrans(isActive: false);
			m_mobileBuildBagBtn.transform.ActiveTrans(isActive: false);
		}
	}

	public override void OnOpen()
	{
		m_homeStore = HomeStore.GetStore();
		m_displayState = DisplayState.INIT;
		gameObject.ActiveTrans(isActive: false);
		InitAnimationData();
		InitPlatformBind();
		int lineGridNum = m_homeStore.GetLineGridNum();
		m_beltList.onAddHandler = OnBeltListAddCell;
		m_beltList.totalCount = lineGridNum;
		m_beltList.ReloadData();
		int beltMaxPage = m_homeStore.GetBeltMaxPage();
		m_beltPageList.onAddHandler = OnBeltPageListAddCell;
		m_beltPageList.totalCount = beltMaxPage;
		m_beltPageList.ReloadData();
		m_refreshView = () =>
		{
			RefreshView(isCheckContentAni: true);
			if (m_selectedViewIndex != -1)
			{
				OnBeltClick(m_selectedViewIndex);
			}
		};
		m_onHomeStoreRefresh = (EHomeStoreEvent _, VarList __) =>
		{
			m_refreshView?.Invoke();
		};
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, onEvent_refreshBag);
		m_homeStore.RegisterEvent(EHomeStoreEvent.RefreshBelt, m_onHomeStoreRefresh);
		m_homeStore.RegisterEvent(EHomeStoreEvent.RefreshBuildingBag, m_onHomeStoreRefresh);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnInputMapChange, OnInputMapChange);
		m_isLongDrag = false;
		m_isDragging = false;
		EndDrag();
		ScreenTouch.OnUI_DragStart += OnUIDragStart;
		ScreenTouch.OnUI_Drag += OnUIDrag;
		ScreenTouch.OnUI_DragEnd += OnUIDragEnd;
		ScreenTouch.OnUI_LongTapStart += OnUILongTapStart;
		ScreenTouch.OnUI_LongTapEnd += OnUILongTapEnd;
	}

	public override void OnClose()
	{
		m_isInitPlatform = false;
		m_isLongDrag = false;
		m_isDragging = false;
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, onEvent_refreshBag);
		if (m_homeStore != null && m_onHomeStoreRefresh != null)
		{
			m_homeStore.UnregisterEvent(EHomeStoreEvent.RefreshBelt, m_onHomeStoreRefresh);
			m_homeStore.UnregisterEvent(EHomeStoreEvent.RefreshBuildingBag, m_onHomeStoreRefresh);
		}
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnInputMapChange, OnInputMapChange);
		ScreenTouch.OnUI_DragStart -= OnUIDragStart;
		ScreenTouch.OnUI_Drag -= OnUIDrag;
		ScreenTouch.OnUI_DragEnd -= OnUIDragEnd;
		ScreenTouch.OnUI_LongTapStart -= OnUILongTapStart;
		ScreenTouch.OnUI_LongTapEnd -= OnUILongTapEnd;
		UnregisterShortCut();
		registerShortCutSourceSet.Clear();
		registerShortCutSourceSet = null;
	}

	public void onEvent_refreshBag(EBagEvent events, VarList varList)
	{
		RefreshView(isCheckContentAni: true);
		if (m_selectedViewIndex != -1)
		{
			OnBeltClick(m_selectedViewIndex);
		}
	}

	public void InitAnimationData()
	{
		if ((object)m_animation == null)
		{
			m_animation = gameObject.GetComponent<Animation>();
		}
	}

	public void RefreshBagShow(HomeShortcutBarType beltType)
	{
		InitPlatformBind();
		int systemId = 703;
		bool systemIsOpen = StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(systemId);
		bool flag = beltType == HomeShortcutBarType.HsbtBuild;
		bool flag2 = systemIsOpen && !flag;
		bool flag3 = systemIsOpen & flag;
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_pcCropBagBtn.transform.ActiveTrans(flag2);
			m_pcBuildBagBtn.transform.ActiveTrans(flag3);
			if (systemIsOpen && !m_isHasAddBagShortCut)
			{
				m_isHasAddBagShortCut = true;
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "9", 5, m_bagKeyNode, LuaCallMode.Self);
			}
			m_activeBagKeyNode.ActiveTrans(flag2 | flag3);
		}
		else
		{
			m_mobileCropBagBtn.transform.ActiveTrans(flag2);
			m_mobileBuildBagBtn.transform.ActiveTrans(flag3);
		}
	}

	public void ActiveBelt()
	{
		if (m_displayState != DisplayState.SHOWING)
		{
			m_timer.RemoveTimer("hideBelt");
			gameObject.ActiveTrans(isActive: true);
			m_animation.Play("anim_home_maincity_belt_in");
			m_displayState = DisplayState.SHOWING;
		}
	}

	public void ShowForEmbeddedPage()
	{
		m_timer.RemoveTimer("hideBelt");
		gameObject.ActiveTrans(isActive: true);
		m_displayState = DisplayState.SHOWING;
	}

	public void HideBelt()
	{
		if (m_displayState != DisplayState.HIDING)
		{
			m_animation.Play("anim_home_maincity_belt_out");
			m_displayState = DisplayState.HIDING;
			float interval = 0.2f;
			m_timer.AddTimerOnce("hideBelt", (float deltaTime) =>
			{
				gameObject.ActiveTrans(isActive: false);
			}, interval);
		}
	}

	public void TryRegisterShortCut(ECtrlShortCutSource eCtrlShortCutSource)
	{
		registerShortCutSourceSet.Add(eCtrlShortCutSource);
		if (!isHasRegisterShortCut)
		{
			RegisterShortCut();
		}
	}

	public void TryUnRegisterShortCut(ECtrlShortCutSource eCtrlShortCutSource)
	{
		registerShortCutSourceSet.TryRemove(eCtrlShortCutSource);
		if (registerShortCutSourceSet.Count == 0 && isHasRegisterShortCut)
		{
			UnregisterShortCut();
		}
	}

	private void RegisterShortCut()
	{
		if (AppConfigManager.IsPcPlatformForUI || AppConfigManager.IsMobilePlatformForGamepad)
		{
			InputManager.AddKeyListener(EInputKeyType.EMainNumber1, _OnBeltClick1);
			InputManager.AddKeyListener(EInputKeyType.EMainNumber2, _OnBeltClick2);
			InputManager.AddKeyListener(EInputKeyType.EMainNumber3, _OnBeltClick3);
			InputManager.AddKeyListener(EInputKeyType.EMainNumber4, _OnBeltClick4);
			InputManager.AddKeyListener(EInputKeyType.EMainNumber5, _OnBeltClick5);
			InputManager.AddKeyListener(EInputKeyType.EMainNumber6, _OnBeltClick6);
			InputManager.AddKeyListener(EInputKeyType.EMainNumber7, _OnBeltClick7);
			InputManager.AddKeyListener(EInputKeyType.EMainNumber8, _OnBeltClick8);
			InputManager.AddKeyListener(EInputKeyType.EMainNumber9, _OnBeltClick9);
			InputManager.AddKeyListener(EInputKeyType.EMainTilde, _OnShortCutNextPage);
			InputManager.AddKeyListener(EInputKeyType.EPageHomeBagTilde, _OnShortCutNextPage);
			if (!registerShortCutSourceSet.Contains(ECtrlShortCutSource.PageHomeBag))
			{
				InputManager.AddKeyListener(EInputKeyType.EItemBarPrevPage, _OnShortCutLastPage);
				InputManager.AddKeyListener(EInputKeyType.EItemBarNextPage, _OnShortCutNextPage);
				InputManager.AddKeyListener(EInputKeyType.EItemBarPrevItem, _OnShortCutPrevItem);
				InputManager.AddKeyListener(EInputKeyType.EItemBarNextItem, _OnShortCutNextItem);
			}
			if (AppConfigManager.IsPcPlatformForUI)
			{
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "~", 5, m_tip_pc, LuaCallMode.Self);
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "D-Pad", 5, m_tip_pc, LuaCallMode.Self);
			}
			else if (AppConfigManager.IsMobilePlatformForGamepad)
			{
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "D-Pad", 5, m_tip_mobile, LuaCallMode.Self);
			}
			isHasRegisterShortCut = true;
		}
	}

	private void UnregisterShortCut()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EMainNumber1, _OnBeltClick1);
		InputManager.RemoveKeyListener(EInputKeyType.EMainNumber2, _OnBeltClick2);
		InputManager.RemoveKeyListener(EInputKeyType.EMainNumber3, _OnBeltClick3);
		InputManager.RemoveKeyListener(EInputKeyType.EMainNumber4, _OnBeltClick4);
		InputManager.RemoveKeyListener(EInputKeyType.EMainNumber5, _OnBeltClick5);
		InputManager.RemoveKeyListener(EInputKeyType.EMainNumber6, _OnBeltClick6);
		InputManager.RemoveKeyListener(EInputKeyType.EMainNumber7, _OnBeltClick7);
		InputManager.RemoveKeyListener(EInputKeyType.EMainNumber8, _OnBeltClick8);
		InputManager.RemoveKeyListener(EInputKeyType.EMainNumber9, _OnBeltClick9);
		InputManager.RemoveKeyListener(EInputKeyType.EMainTilde, _OnShortCutNextPage);
		InputManager.RemoveKeyListener(EInputKeyType.EPageHomeBagTilde, _OnShortCutNextPage);
		InputManager.RemoveKeyListener(EInputKeyType.EItemBarPrevPage, _OnShortCutLastPage);
		InputManager.RemoveKeyListener(EInputKeyType.EItemBarNextPage, _OnShortCutNextPage);
		InputManager.RemoveKeyListener(EInputKeyType.EItemBarPrevItem, _OnShortCutPrevItem);
		InputManager.RemoveKeyListener(EInputKeyType.EItemBarNextItem, _OnShortCutNextItem);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		m_isHasAddBagShortCut = false;
		isHasRegisterShortCut = false;
	}

	private void OnInputMapChange(EWorldEvent eWorldEvent, VarList varList)
	{
		if (InputManager.GetCurrentInputMapName() == "MainInput")
		{
			TryRegisterShortCut(ECtrlShortCutSource.InputMap);
		}
		else
		{
			TryUnRegisterShortCut(ECtrlShortCutSource.InputMap);
		}
	}

	private void _OnShortCutNextPage(bool isPress)
	{
		if (isPress && IsUIPageOnTop() && AzurWorld.InteractMgr.GetShownInteractiveCount() <= 1)
		{
			ChangeNextPage();
		}
	}

	private void _OnShortCutLastPage(bool isPress)
	{
		if (isPress && IsUIPageOnTop() && AzurWorld.InteractMgr.GetShownInteractiveCount() <= 1)
		{
			ChangeLastPage();
		}
	}

	private void _OnShortCutPrevItem(bool isPress)
	{
		if (IsUIPageOnTop())
		{
			OnBeltPrevItem();
		}
	}

	private void _OnShortCutNextItem(bool isPress)
	{
		if (IsUIPageOnTop())
		{
			OnBeltNextItem();
		}
	}

	public void ChangeNextPage()
	{
		OnBeltClick(0);
		if (OnChangeEmpty != null)
		{
			OnChangeEmpty();
		}
		int pageNum = m_homeStore.GetBeltPage(m_beltType) + 1;
		m_homeStore.SetBeltPage(m_beltType, pageNum);
		m_selectedViewIndex = ComputeCurIndex();
		if (m_selectedViewIndex >= 0)
		{
			RefreshSelect();
		}
	}

	public void ChangeLastPage()
	{
		OnBeltClick(0);
		if (OnChangeEmpty != null)
		{
			OnChangeEmpty();
		}
		int beltPage = m_homeStore.GetBeltPage(m_beltType);
		int pageNum = ((beltPage > 1) ? (beltPage - 1) : m_homeStore.GetBeltMaxPage());
		m_homeStore.SetBeltPage(m_beltType, pageNum);
		m_selectedViewIndex = ComputeCurIndex();
		if (m_selectedViewIndex >= 0)
		{
			RefreshSelect();
		}
	}

	public void SetBelt(HomeShortcutBarType homeShortcutBarType, bool isCanSelect, bool isGamepadCanSelect, ModuleHomeBeltPlatformSetBeltParams moduleHomeBeltPlatformSetBeltParams)
	{
		m_isHasSetBelt = true;
		m_beltType = homeShortcutBarType;
		m_isCanSelect = isCanSelect;
		m_isGamepadCanSelect = isGamepadCanSelect;
		m_selectedViewIndex = moduleHomeBeltPlatformSetBeltParams.SelectedIndex;
		OnClickCell = moduleHomeBeltPlatformSetBeltParams.OnClickCell;
		OnEnterCell = moduleHomeBeltPlatformSetBeltParams.OnEnterCell;
		OnExitCell = moduleHomeBeltPlatformSetBeltParams.OnExitCell;
		OnPressCell = moduleHomeBeltPlatformSetBeltParams.OnPressCell;
		OnChangeEmpty = moduleHomeBeltPlatformSetBeltParams.OnChangeEmpty;
		OnTouchCell = moduleHomeBeltPlatformSetBeltParams.OnTouchCell;
		OnDragCell = moduleHomeBeltPlatformSetBeltParams.OnDragCell;
		OnDragEndCell = moduleHomeBeltPlatformSetBeltParams.OnDragEndCell;
		int buildingId = moduleHomeBeltPlatformSetBeltParams.BuildingId;
		RefreshView(isCheckContentAni: false, m_beltType != HomeShortcutBarType.HsbtBuild);
		if (buildingId > 0)
		{
			int num = ComputeCurIndex(buildingId);
			if (num >= 0)
			{
				m_selectedViewIndex = num;
				RefreshSelect();
			}
		}
	}

	public int GetBeltPage()
	{
		if (m_homeStore == null)
		{
			return 1;
		}
		return m_homeStore.GetBeltPage(m_beltType);
	}

	public void RefreshView(bool isCheckContentAni = false, bool allowSelect = true)
	{
		if (!m_isHasSetBelt)
		{
			return;
		}
		if (GetDataId(m_selectedViewIndex) == 0)
		{
			m_selectedViewIndex = -1;
			AzurWorld.HomeMgr.InteractModule.selectSeedItemId = 0u;
		}
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_pcBeltPageTabGroup.SelectItemById(GetBeltPage());
		}
		else
		{
			m_mobileBeltPageTabGroup.SelectItemById(GetBeltPage());
		}
		GameUtil.ForceRebuildLayout(m_tab_list);
		int[] beltItems = m_homeStore.GetBeltItems(m_beltType);
		List<CellIconHomeBelt.ItemData> list = new List<CellIconHomeBelt.ItemData>();
		int lineGridNum = m_homeStore.GetLineGridNum();
		for (int i = 1; i <= lineGridNum; i++)
		{
			int realDataId = GetRealDataId(i);
			int num = ((realDataId > 0 && realDataId < beltItems.Length) ? beltItems[realDataId] : 0);
			if (num == 0)
			{
				list.Add(new CellIconHomeBelt.ItemData());
			}
			else if (m_beltType == HomeShortcutBarType.HsbtBuild)
			{
				HomeBagBuildData homeBagBuildData = m_homeStore.GetHomeBagBuildData(num);
				int num2 = homeBagBuildData.TotalNum - homeBagBuildData.UsedNum;
				list.Add(new CellIconHomeBelt.ItemData
				{
					BuildId = num,
					Num = num2
				});
			}
			else if (m_beltType == HomeShortcutBarType.HsbtCrop)
			{
				list.Add(new CellIconHomeBelt.ItemData
				{
					ItemId = num,
					Num = AzurWorld.BagMgr.getItemNumByItemId(num)
				});
			}
		}
		for (int j = 1; j <= m_beltList.totalCount; j++)
		{
			int num3 = j - 1;
			CellIconHomeBelt cellByIndex = m_beltListTableComponent.GetCellByIndex(num3);
			if (isCheckContentAni && cellByIndex.Item == null && list.get_Item(num3) != null)
			{
				InvokeContentAni(j);
			}
			cellByIndex.RefreshByItem((num3 < list.Count) ? list.get_Item(num3) : null);
		}
		if (m_curPage != GetBeltPage())
		{
			m_curPage = GetBeltPage();
			if (m_selectedViewIndex < 1 || m_selectedViewIndex > list.Count)
			{
				m_selectedViewIndex = -1;
			}
		}
		bool flag = IsCanSelect() & allowSelect;
		if (flag && InputManager.IsEnableGamePad)
		{
			RefreshGamepadSelection();
		}
		else if (flag && (m_selectedViewIndex <= 0 || m_beltListTableComponent.GetCellByIndex(m_selectedViewIndex - 1) == null || !m_beltListTableComponent.GetCellByIndex(m_selectedViewIndex - 1).IsSelectActive))
		{
			for (int k = 0; k < m_beltList.totalCount; k++)
			{
				if (m_beltListTableComponent.GetCellByIndex(k).Item != null)
				{
					int viewIndex = k + 1;
					OnBeltClick(viewIndex);
					return;
				}
			}
			OnBeltClick(0);
			if (OnChangeEmpty != null)
			{
				OnChangeEmpty();
			}
		}
		else if (!flag)
		{
			m_selectedViewIndex = -1;
			for (int l = 0; l < m_beltList.totalCount; l++)
			{
				m_beltListTableComponent.GetCellByIndex(l).SetSelect(isSelected: false);
			}
		}
		if (flag)
		{
			RefreshSelect();
		}
	}

	private void RefreshGamepadSelection()
	{
		if (m_beltList.totalCount <= 0)
		{
			return;
		}
		int num = Mathf.Clamp(m_selectedViewIndex, 1, m_beltList.totalCount);
		int num2 = -1;
		int num3 = int.MaxValue;
		for (int i = 0; i < m_beltList.totalCount; i++)
		{
			CellIconHomeBelt cellByIndex = m_beltListTableComponent.GetCellByIndex(i);
			if (cellByIndex != null && !cellByIndex.IsEmpty() && cellByIndex.Item != null && cellByIndex.Item.Num > 0)
			{
				int num4 = Mathf.Abs(i + 1 - num);
				if (num4 < num3)
				{
					num2 = i + 1;
					num3 = num4;
				}
			}
		}
		if (num2 > 0)
		{
			if (num2 != m_selectedViewIndex || !m_beltListTableComponent.GetCellByIndex(num2 - 1).IsSelectActive)
			{
				OnBeltClick(num2);
			}
		}
		else
		{
			OnChangeEmpty?.Invoke();
			OnBeltClick(num);
		}
	}

	private void _OnBeltClick1(bool isPress)
	{
		OnBeltClick(1);
	}

	private void _OnBeltClick2(bool isPress)
	{
		OnBeltClick(2);
	}

	private void _OnBeltClick3(bool isPress)
	{
		OnBeltClick(3);
	}

	private void _OnBeltClick4(bool isPress)
	{
		OnBeltClick(4);
	}

	private void _OnBeltClick5(bool isPress)
	{
		OnBeltClick(5);
	}

	private void _OnBeltClick6(bool isPress)
	{
		OnBeltClick(6);
	}

	private void _OnBeltClick7(bool isPress)
	{
		OnBeltClick(7);
	}

	private void _OnBeltClick8(bool isPress)
	{
		OnBeltClick(8);
	}

	private void _OnBeltClick9(bool isPress)
	{
		if (isPress)
		{
			OnClickHomeBagBtn();
		}
	}

	public void OnBeltClick(int viewIndex)
	{
		InvokeResetAni(viewIndex);
		EndDrag();
		if (m_beltList.totalCount < viewIndex || viewIndex <= 0)
		{
			return;
		}
		bool flag = InputManager.IsEnableGamePad && IsCanSelect();
		int num = GetDataId(viewIndex);
		if (num == 0)
		{
			return;
		}
		if (flag)
		{
			CellIconHomeBelt cellByIndex = m_beltListTableComponent.GetCellByIndex(viewIndex - 1);
			if (cellByIndex == null || cellByIndex.IsEmpty() || cellByIndex.Item == null || cellByIndex.Item.Num <= 0)
			{
				num = 0;
			}
		}
		if (OnClickCell != null)
		{
			OnClickCell(num, viewIndex);
		}
		if ((IsCanSelect() || IsGamepadCanSelect()) && ((GetDataId(viewIndex) != 0) | flag))
		{
			m_selectedViewIndex = viewIndex;
			RefreshSelect();
		}
	}

	private bool IsUIPageOnTop()
	{
		IUIEntity iUIEntity = parent;
		while (iUIEntity != null && !(iUIEntity is Page))
		{
			iUIEntity = iUIEntity.parent;
		}
		if (iUIEntity != null)
		{
			Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
			return iUIEntity as Page == topPage;
		}
		return false;
	}

	private void OnBeltPrevItem()
	{
		int num = 0;
		if (IsCanSelect() && 0 < m_selectedViewIndex && m_selectedViewIndex <= m_beltList.totalCount)
		{
			num = m_selectedViewIndex - 1;
		}
		int num2 = num;
		do
		{
			num2--;
			if (num2 < 0)
			{
				num2 = ((m_beltList.totalCount > 0) ? (m_beltList.totalCount - 1) : 0);
			}
		}
		while ((m_beltListTableComponent.GetCellByIndex(num2).Item == null || GetDataId(num2 + 1) == 0) && num2 != num);
		if (num2 != num || (num2 + 1 != m_selectedViewIndex && GetDataId(num2 + 1) != 0))
		{
			OnBeltClick(num2 + 1);
		}
	}

	private void OnBeltNextItem()
	{
		int num = ((m_beltList.totalCount > 0) ? (m_beltList.totalCount - 1) : 0);
		if (IsCanSelect() && 0 < m_selectedViewIndex && m_selectedViewIndex <= m_beltList.totalCount)
		{
			num = m_selectedViewIndex - 1;
		}
		int num2 = num;
		do
		{
			num2++;
			if (num2 >= m_beltList.totalCount)
			{
				num2 = 0;
			}
		}
		while ((m_beltListTableComponent.GetCellByIndex(num2).Item == null || GetDataId(num2 + 1) == 0) && num2 != num);
		if (num2 != num || (num2 + 1 != m_selectedViewIndex && GetDataId(num2 + 1) != 0))
		{
			OnBeltClick(num2 + 1);
		}
	}

	public void RefreshSelect()
	{
		bool flag = IsCanSelect();
		for (int i = 0; i < m_beltList.totalCount; i++)
		{
			CellIconHomeBelt cellByIndex = m_beltListTableComponent.GetCellByIndex(i);
			cellByIndex.SetSelect(flag && cellByIndex.ViewIndex == m_selectedViewIndex);
		}
	}

	public int GetRealDataId(int viewIndex)
	{
		if (viewIndex <= 0)
		{
			return -1;
		}
		int lineGridNum = m_homeStore.GetLineGridNum();
		return GetBeltPage() * lineGridNum - lineGridNum + viewIndex;
	}

	public int GetViewId(int realId)
	{
		int lineGridNum = m_homeStore.GetLineGridNum();
		return (realId - 1) % lineGridNum + 1;
	}

	public int GetDataId(int viewIndex)
	{
		int[] beltItems = m_homeStore.GetBeltItems(m_beltType);
		int realDataId = GetRealDataId(viewIndex);
		if (realDataId <= 0 || realDataId >= beltItems.Length)
		{
			return 0;
		}
		return beltItems[realDataId];
	}

	public int CheckRaycastGo(GameObject go)
	{
		for (int i = 1; i <= m_beltList.totalCount; i++)
		{
			if (m_beltListTableComponent.GetCellByIndex(i - 1).GetRaycastGo() == go)
			{
				return GetRealDataId(i);
			}
		}
		return -1;
	}

	public GameObject GetRaycastGo(int viewIndex)
	{
		return m_beltListTableComponent.GetCellByIndex(viewIndex - 1).GetRaycastGo();
	}

	public void InvokeDragAni(int viewIndex)
	{
		m_beltListTableComponent.GetCellByIndex(viewIndex - 1).InvokeDragAni();
	}

	public void InvokeContentAni(int viewIndex)
	{
		m_beltListTableComponent.GetCellByIndex(viewIndex - 1).InvokeContentAni();
	}

	public void InvokeResetAni(int viewIndex)
	{
		if (viewIndex != 0)
		{
			m_beltListTableComponent.GetCellByIndex(viewIndex - 1).InvokeResetAni();
		}
	}

	public void OnUIDragStart(Gesture gesture)
	{
		m_isDragging = true;
		m_dragStartPos = -1f * Vector2.one;
		GameObject currentFirstPickedUIElement = gesture.GetCurrentFirstPickedUIElement();
		if (GetHoldInfo(currentFirstPickedUIElement) > 0)
		{
			m_dragStartPos = gesture.position;
		}
	}

	public void OnUIDrag(Gesture gesture)
	{
		if (m_isLongDrag && m_holdItemViewIndex > 0)
		{
			m_rect_drag.ActiveTrans(isActive: true);
			CameraManager.uiCamera.ScreenPointToLocalPointInRectangle(m_platformTrans, gesture.position.x, gesture.position.y, out var x, out var y);
			m_rect_drag.SetAnchoredPosition(x, y);
		}
	}

	public void OnUIDragEnd(Gesture gesture)
	{
		m_isDragging = false;
		if (!m_isLongDrag)
		{
			if (m_dragStartPos != -1f * Vector2.one)
			{
				float num = gesture.position.x - m_dragStartPos.x;
				if (num > 150f)
				{
					ChangeLastPage();
				}
				else if (num < -150f)
				{
					ChangeNextPage();
				}
			}
			m_dragStartPos = -1f * Vector2.one;
			return;
		}
		m_dragStartPos = -1f * Vector2.one;
		m_isLongDrag = false;
		if (m_holdItemViewIndex > 0)
		{
			GameObject currentFirstPickedUIElement = gesture.GetCurrentFirstPickedUIElement();
			m_endItemViewIndex = GetHoldInfo(currentFirstPickedUIElement);
			int realDataId = GetRealDataId(m_holdItemViewIndex);
			int realDataId2 = GetRealDataId(m_endItemViewIndex);
			HandleDragEffect(realDataId, realDataId2);
			HandleDragAnim();
			EndDrag();
		}
	}

	public void OnUILongTapStart(Gesture gesture)
	{
		if (m_isLongDrag)
		{
			return;
		}
		GameObject currentFirstPickedUIElement = gesture.GetCurrentFirstPickedUIElement();
		m_holdItemViewIndex = GetHoldInfo(currentFirstPickedUIElement);
		if (m_holdItemViewIndex <= 0)
		{
			return;
		}
		int[] beltItems = m_homeStore.GetBeltItems(m_beltType);
		int realDataId = GetRealDataId(m_holdItemViewIndex);
		int num = ((realDataId > 0 && realDataId < beltItems.Length) ? beltItems[realDataId] : 0);
		if (num == 0)
		{
			EndDrag();
			return;
		}
		m_isLongDrag = true;
		CameraManager.uiCamera.ScreenPointToLocalPointInRectangle(m_rect_content, gesture.position.x, gesture.position.y, out var x, out var y);
		if (bind == null)
		{
			return;
		}
		if (m_beltType == HomeShortcutBarType.HsbtBuild)
		{
			TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(num);
			if (AppConfigManager.IsPcPlatformForUI)
			{
				m_pcDragImg.LoadSprite(data.GetBuildIcon());
			}
			else
			{
				m_mobileDragImg.LoadSprite(data.GetBuildIcon());
			}
		}
		else if (m_beltType == HomeShortcutBarType.HsbtCrop)
		{
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(num);
			if (AppConfigManager.IsPcPlatformForUI)
			{
				m_pcDragImg.LoadSprite(data2.icon[0]);
			}
			else
			{
				m_mobileDragImg.LoadSprite(data2.icon[0]);
			}
		}
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_pcScrollView.enabled = false;
		}
		else
		{
			m_mobileScrollView.enabled = false;
		}
		m_rect_drag.SetAnchoredPosition(x, y);
		InvokeDragAni(realDataId);
	}

	public void OnUILongTapEnd(Gesture gesture)
	{
		m_isLongDrag = false;
	}

	public int GetHoldInfo(GameObject go)
	{
		for (int i = 1; i <= m_beltList.totalCount; i++)
		{
			if (m_beltListTableComponent.GetCellByIndex(i - 1).GetRaycastGo() == go)
			{
				return i;
			}
		}
		return -1;
	}

	public void HandleDragEffect(int holdItemViewRealDataId, int endItemViewRealDataId, Action callback = null)
	{
		int[] array = m_homeStore.CloneBeltItems(m_beltType);
		if (endItemViewRealDataId != -1)
		{
			int beltSlotValue = GetBeltSlotValue(array, holdItemViewRealDataId);
			int beltSlotValue2 = GetBeltSlotValue(array, endItemViewRealDataId);
			SetBeltSlotValue(array, holdItemViewRealDataId, beltSlotValue2);
			SetBeltSlotValue(array, endItemViewRealDataId, beltSlotValue);
		}
		else
		{
			SetBeltSlotValue(array, holdItemViewRealDataId, 0);
		}
		m_homeStore.ReqChangeBelt(m_beltType, array, callback);
	}

	private static int GetBeltSlotValue(int[] beltIds, int slotIndex)
	{
		if (slotIndex <= 0 || slotIndex >= beltIds.Length)
		{
			return 0;
		}
		return beltIds[slotIndex];
	}

	private static void SetBeltSlotValue(int[] beltIds, int slotIndex, int value)
	{
		if (slotIndex > 0 && slotIndex < beltIds.Length)
		{
			beltIds[slotIndex] = value;
		}
	}

	public void HandleDragAnim()
	{
		if (m_holdItemViewIndex != -1)
		{
			InvokeContentAni(m_holdItemViewIndex);
		}
		if (m_endItemViewIndex != -1)
		{
			InvokeContentAni(m_endItemViewIndex);
		}
	}

	public void EndDrag()
	{
		m_holdItemViewIndex = -1;
		m_endItemViewIndex = -1;
		m_rect_drag.ActiveTrans(isActive: false);
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_pcScrollView.enabled = true;
		}
		else
		{
			m_mobileScrollView.enabled = true;
		}
	}

	private void OnBeltListAddCell(GameObject go, int index, bool isAnim)
	{
		int viewIndex = index + 1;
		CellIconHomeBeltReloadData cellIconHomeBeltReloadData = new CellIconHomeBeltReloadData
		{
			ViewIndex = viewIndex,
			OnClickCell = () =>
			{
				OnBeltClick(viewIndex);
			},
			OnEnterCell = () =>
			{
				if (OnEnterCell != null)
				{
					OnEnterCell(GetDataId(viewIndex), viewIndex);
				}
			},
			OnExitCell = () =>
			{
				if (OnExitCell != null)
				{
					OnExitCell(GetDataId(viewIndex), viewIndex);
				}
			},
			OnPressCell = () =>
			{
				if (OnPressCell != null)
				{
					OnPressCell(GetDataId(viewIndex), viewIndex);
				}
			}
		};
		m_beltListTableComponent.Spawn(go, index).OnAdded(cellIconHomeBeltReloadData);
	}

	private void OnBeltPageListAddCell(GameObject go, int index, bool isAnim)
	{
		int tabId = index + 1;
		CellHomeBeltNumReloadData cellHomeBeltNumReloadData = new CellHomeBeltNumReloadData
		{
			Text = tabId.ToString(),
			TabId = tabId
		};
		m_beltPageListTableComponent.Spawn(go, index).OnAdded(cellHomeBeltNumReloadData);
	}

	public (int index, CellIconHomeBelt cell) GetEmptySlotIndex()
	{
		int num = ((m_homeStore != null) ? m_homeStore.GetLineGridNum() : m_beltList.totalCount);
		for (int i = 1; i <= num; i++)
		{
			CellIconHomeBelt cellByIndex = m_beltListTableComponent.GetCellByIndex(i - 1);
			if (cellByIndex != null && cellByIndex.IsEmpty())
			{
				return (index: (GetBeltPage() - 1) * num + i, cell: cellByIndex);
			}
		}
		return (index: 0, cell: null);
	}

	public (int index, CellIconHomeBelt cell) GetSelectedSlotIndex()
	{
		GameObject currentSelectedGameObject = GamepadUtility.GetCurrentSelectedGameObject();
		if (currentSelectedGameObject == null)
		{
			return (index: 0, cell: null);
		}
		int num = ((m_homeStore != null) ? m_homeStore.GetLineGridNum() : m_beltList.totalCount);
		for (int i = 1; i <= num; i++)
		{
			CellIconHomeBelt cellByIndex = m_beltListTableComponent.GetCellByIndex(i - 1);
			if (cellByIndex != null && cellByIndex.GetRaycastGo() == currentSelectedGameObject)
			{
				return (index: (GetBeltPage() - 1) * num + i, cell: cellByIndex);
			}
		}
		return (index: 0, cell: null);
	}

	public (bool isInBelt, int slotIndex) CheckAlreadyInBelt(int id)
	{
		if (id <= 0)
		{
			return (isInBelt: false, slotIndex: 0);
		}
		int num = ((m_homeStore != null) ? m_homeStore.GetLineGridNum() : m_beltList.totalCount);
		for (int i = 1; i <= num; i++)
		{
			CellIconHomeBelt cellByIndex = m_beltListTableComponent.GetCellByIndex(i - 1);
			if (cellByIndex != null && !cellByIndex.IsEmpty() && cellByIndex.GetId() == id)
			{
				int item = (GetBeltPage() - 1) * num + i;
				return (isInBelt: true, slotIndex: item);
			}
		}
		return (isInBelt: false, slotIndex: 0);
	}

	private bool IsCanSelect()
	{
		if (!m_isCanSelect)
		{
			if (m_isGamepadCanSelect)
			{
				return InputManager.IsEnableGamePad;
			}
			return false;
		}
		return true;
	}

	private bool IsGamepadCanSelect()
	{
		return m_isGamepadCanSelect;
	}

	private int ComputeCurIndex(int itemId = 0)
	{
		if (itemId <= 0 && m_beltType == HomeShortcutBarType.HsbtBuild)
		{
			itemId = (int)AzurWorld.HomeMgr.BlockModule.DefaultEditBuild.buildId;
		}
		for (int i = 0; i < m_beltList.totalCount; i++)
		{
			CellIconHomeBelt cellByIndex = m_beltListTableComponent.GetCellByIndex(i);
			if (cellByIndex.Item != null && itemId == cellByIndex.GetId())
			{
				return cellByIndex.ViewIndex;
			}
		}
		return -1;
	}

	public void OnControlSchemeChange()
	{
		RefreshSelect();
	}

	private void InitBindComponents()
	{
		m_pcTrans = bind.GetComponent<RectTransform>("pcTrans");
		m_pcBeltList = bind.GetComponent<LList>("pcBeltList");
		m_pcBeltPageList = bind.GetComponent<LList>("pcBeltPageList");
		m_pcBeltPageTabGroup = m_pcBeltPageList.GetComponent<LTabGroup>();
		m_pcScrollView = bind.GetComponent<LScrollView>("pcScrollView");
		m_pcDragImg = bind.GetComponent<LImage>("pcDragImg");
		m_pcCropBagBtn = bind.GetComponent<LButton>("pcCropBagBtn");
		m_pcBuildBagBtn = bind.GetComponent<LButton>("pcBuildBagBtn");
		m_mobileTrans = bind.GetComponent<RectTransform>("mobileTrans");
		m_mobileBeltList = bind.GetComponent<LList>("mobileBeltList");
		m_mobileBeltPageList = bind.GetComponent<LList>("mobileBeltPageList");
		m_mobileBeltPageTabGroup = m_mobileBeltPageList.GetComponent<LTabGroup>();
		m_mobileScrollView = bind.GetComponent<LScrollView>("mobileScrollView");
		m_mobileDragImg = bind.GetComponent<LImage>("mobileDragImg");
		m_mobileCropBagBtn = bind.GetComponent<LButton>("mobileCropBagBtn");
		m_mobileBuildBagBtn = bind.GetComponent<LButton>("mobileBuildBagBtn");
		m_nextTabBtn = bind.GetComponent<LButton>("nextTabBtn");
		m_lastPageBtn = bind.GetComponent<LButton>("lastPageBtn");
		m_nextPageBtn = bind.GetComponent<LButton>("nextPageBtn");
		m_rect_content = bind.GetComponent<RectTransform>("rect_content");
		m_rect_drag_pc = bind.GetComponent<RectTransform>("rect_drag_pc");
		m_rect_drag_mobile = bind.GetComponent<RectTransform>("rect_drag_mobile");
		m_tip_pc = bind.GetComponent<RectTransform>("tip_pc");
		m_tip_mobile = bind.GetComponent<RectTransform>("tip_mobile");
		m_tab_list_pc = bind.GetComponent<RectTransform>("tab_list_pc");
		m_tab_list_mobile = bind.GetComponent<RectTransform>("tab_list_mobile");
		m_bagKeyNode = bind.GetComponent<RectTransform>("bagKeyNode");
		m_animation = gameObject.GetComponent<Animation>();
		m_activeBagKeyNode = bind.GetComponent<RectTransform>("bagKeyNode");
		m_activeGamepadTipsPC = bind.GetComponent<RectTransform>("activeGamepadTipsPC");
		m_rect_gamepadTipsReturn = bind.GetComponent<RectTransform>("rect_gamepadTipsReturn");
		m_txtGamepadTipsReturnPC = m_rect_gamepadTipsReturn.GetComponent<LTextMeshProUGUI>();
		m_pcTrans.ActiveTrans(isActive: false);
		m_pcBeltPageTabGroup.SelectItemById(-1);
		m_pcScrollView.enabled = true;
		m_pcCropBagBtn.transform.ActiveTrans(isActive: false);
		m_pcBuildBagBtn.transform.ActiveTrans(isActive: false);
		m_mobileTrans.ActiveTrans(isActive: false);
		m_mobileBeltPageTabGroup.SelectItemById(-1);
		m_mobileScrollView.enabled = true;
		m_mobileCropBagBtn.transform.ActiveTrans(isActive: false);
		m_mobileBuildBagBtn.transform.ActiveTrans(isActive: false);
		m_nextTabBtn.onClick.AddListener(ChangeNextPage);
		m_lastPageBtn.onClick.AddListener(ChangeLastPage);
		m_nextPageBtn.onClick.AddListener(ChangeNextPage);
		m_pcCropBagBtn.onClick.AddListener(OnClickHomeBagBtn);
		m_pcBuildBagBtn.onClick.AddListener(OnClickHomeBagBtn);
		m_mobileCropBagBtn.onClick.AddListener(OnClickHomeBagBtn);
		m_mobileBuildBagBtn.onClick.AddListener(OnClickHomeBagBtn);
	}

	private void OnClickHomeBagBtn()
	{
		LuaTable luaTable = LuaShitManager.SystemConst.Get<LuaTable>("enum");
		LuaShitManager.SystemBreakManager.DoAction("jumpTo", luaTable.Get<int>("homeBag"));
	}
}
