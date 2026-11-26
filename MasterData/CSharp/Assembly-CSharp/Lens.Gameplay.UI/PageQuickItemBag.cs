using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageQuickItemBag")]
public class PageQuickItemBag : Page
{
	private enum GamepadOperationType
	{
		Normal,
		BagReplace,
		BeltReplace
	}

	private RectTransform m_boardRectTrans;

	private ModuleQuickItemBagTip m_moduleQuickItemBagTip;

	private LGridView m_cellQuickItemBagGridView;

	private TableComponent<CellQuickItemBag> m_cellQuickItemBagTableComponent;

	private LTableView m_cellQuickItemBarTableView;

	private TableComponent<CellQuickItemBar> m_cellQuickItemBarTableComponent;

	private CellQuickItemBagDrag m_cellQuickItemBagDrag;

	private RectTransform m_cellQuickItemBagDragRectTrans;

	private PageMainCity m_pageMainCity;

	private int m_selectedCellIndex = -1;

	private int m_selectedItemId = -1;

	private bool m_isRealDragging;

	private DragCellType m_startDragCellType;

	private int m_startDragCellIndex = -1;

	private int m_startDragCellItemId = -1;

	private List<int> m_quickItemBagItemIdList;

	private bool m_isFocusBelt;

	private GamepadOperationType m_gamepadOperationType;

	private string m_grpName;

	private bool m_gamepadBound;

	private CellQuickItemBar m_curSelBeltCell;

	private CellQuickItemBag m_curSelBagCell;

	private bool m_curSelBeltCellAnimStarted;

	private bool m_curSelBagCellAnimStarted;

	private int m_beltReplaceSourceIdx;

	private int m_beltReplaceSourceId;

	private const string AREA_DEFAULT = "Default";

	private const string AREA_BAG_SWITCH = "BagSwitch";

	private const string AREA_BAR = "Bar";

	private const string AREA_BAR_SWITCH = "BarSwitch";

	private const string GRP_BAG_NORMAL = "BagNormal";

	private const string GRP_ALREADY_IN_BELT = "BagAlreadyInBelt";

	private const string START_DRAG = "anim_cellicon_startDrag";

	private const string STOP_DRAG = "anim_cellicon_stopDrag";

	private void InitBindComponents()
	{
		m_boardRectTrans = bind.GetComponent<RectTransform>("boardRectTrans");
		m_moduleQuickItemBagTip = AddModule<ModuleQuickItemBagTip, GameObject>(this, bind.GetComponent<RectTransform>("moduleQuickItemBagTip").gameObject);
		m_cellQuickItemBagGridView = bind.GetComponent<LGridView>("cellQuickItemBagGridView");
		LGridView cellQuickItemBagGridView = m_cellQuickItemBagGridView;
		cellQuickItemBagGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(cellQuickItemBagGridView.cellOnUseDelegate, new CellOnUseDelegate(OnAddCellQuickItemBag));
		m_cellQuickItemBagTableComponent = AddComponent<TableComponent<CellQuickItemBag>>();
		m_cellQuickItemBarTableView = bind.GetComponent<LTableView>("cellQuickItemBarTableView");
		LTableView cellQuickItemBarTableView = m_cellQuickItemBarTableView;
		cellQuickItemBarTableView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(cellQuickItemBarTableView.cellOnUseDelegate, new CellOnUseDelegate(OnAddCellQuickItemBar));
		m_cellQuickItemBarTableComponent = AddComponent<TableComponent<CellQuickItemBar>>();
		m_cellQuickItemBagDrag = AddModule<CellQuickItemBagDrag, GameObject>(this, bind.GetComponent<RectTransform>("cellQuickItemBagDrag").gameObject);
		m_cellQuickItemBagDragRectTrans = m_cellQuickItemBagDrag.gameObject.transform as RectTransform;
		m_cellQuickItemBagDragRectTrans.ActiveTrans(isActive: false);
	}

	private void DisposeBindComponents()
	{
		m_boardRectTrans = null;
		m_moduleQuickItemBagTip = null;
		m_cellQuickItemBagGridView = null;
		m_cellQuickItemBagTableComponent?.Clear();
		m_cellQuickItemBagTableComponent = null;
		m_cellQuickItemBarTableView = null;
		m_cellQuickItemBarTableComponent?.Clear();
		m_cellQuickItemBarTableComponent = null;
		m_cellQuickItemBagDrag = null;
		m_cellQuickItemBagDragRectTrans = null;
	}

	private void InitFields()
	{
		m_pageMainCity = UIManager.GetPage("pageMainCity") as PageMainCity;
		m_selectedCellIndex = -1;
		m_selectedItemId = -1;
		ResetDragFields();
		m_quickItemBagItemIdList = new List<int>();
	}

	private void ResetFields()
	{
		m_pageMainCity = null;
		m_selectedCellIndex = -1;
		m_selectedItemId = -1;
		ResetDragFields();
		m_quickItemBagItemIdList?.Clear();
		m_quickItemBagItemIdList = null;
	}

	private void ResetDragFields()
	{
		m_isRealDragging = false;
		m_startDragCellType = DragCellType.None;
		m_startDragCellIndex = -1;
		m_startDragCellItemId = -1;
	}

	public override void Created()
	{
		InitBindComponents();
		InitDragEvents();
		InitFields();
		RegisterEvents();
	}

	public override void OnClose()
	{
		DisposeBindComponents();
		DisposeDragEvents();
		ResetFields();
		UnRegisterEvents();
	}

	public override void OnPreOpen()
	{
		InitQuickItemBagItemIdList();
		RefreshPage();
	}

	public override void OnShow()
	{
		AzurWorld.QuickItemMgr.AddPageMainCityModuleHideReason(QuickItemManager.EPageMainCityModuleHideReason.ShowPageQuickItemBag);
		RegisterGamepadShortcuts();
	}

	public override void OnHide()
	{
		AzurWorld.QuickItemMgr.RemovePageMainCityModuleHideReason(QuickItemManager.EPageMainCityModuleHideReason.ShowPageQuickItemBag);
		UnregisterGamepadShortcuts();
	}

	private void RegisterEvents()
	{
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, OnBagChange);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.ShortcutDataSync, OnShortcutDataSync);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, OnBagChange);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.ShortcutDataSync, OnShortcutDataSync);
	}

	private void OnBagChange(EBagEvent eBagEvent, VarList varList)
	{
		if (!(varList.GetObject(0) is List<Protocal.Cs.CommonItem> commonItemList))
		{
			MJLog.LogError("[快捷道具背包] OnBagChange 事件参数处理异常", ELogModule.World);
			return;
		}
		SyncQuickItemBagItemIdOnBagChange(commonItemList);
		SortQuickItemBagItemIdList();
		RefreshSelectedCellIndexOnBagChange();
		RefreshPage();
	}

	private void SyncQuickItemBagItemIdOnBagChange(List<Protocal.Cs.CommonItem> commonItemList)
	{
		for (int i = 0; i < commonItemList.Count; i++)
		{
			Protocal.Cs.CommonItem commonItem = commonItemList.get_Item(i);
			int itemnum = (int)commonItem.itemnum;
			int itemid = (int)commonItem.itemid;
			if (m_quickItemBagItemIdList.Contains(itemid) && itemnum == 0)
			{
				m_quickItemBagItemIdList.Remove(itemid);
			}
			if (!m_quickItemBagItemIdList.Contains(itemid) && TDBaseTable<TDQuickbarItemTable, TDQuickbarItem, int>.GetData(itemid) != null)
			{
				m_quickItemBagItemIdList.Add(itemid);
			}
		}
	}

	private void RefreshSelectedCellIndexOnBagChange()
	{
		m_selectedCellIndex = m_quickItemBagItemIdList.FindIndex((int itemId) => itemId == m_selectedItemId);
		if (m_selectedCellIndex == -1)
		{
			m_selectedItemId = -1;
		}
	}

	private void OnShortcutDataSync(EBagEvent eBagEvent, VarList varList)
	{
		foreach (CellQuickItemBag item in m_cellQuickItemBagTableComponent)
		{
			int itemId = item.GetItemId();
			if (itemId > 0)
			{
				bool isInQuickItemBar = AzurWorld.BagMgr.IsItemInQuickItemBar(itemId);
				item.RefreshIsInQuickItemBar(isInQuickItemBar);
			}
		}
		RefreshShortcutBar();
	}

	private void InitQuickItemBagItemIdList()
	{
		GetQuickItemBagItemIdList();
		SortQuickItemBagItemIdList();
		InitSelectQuickItemBagItem();
	}

	private void GetQuickItemBagItemIdList()
	{
		List<CellBasicItemParams> commonItemDataList = AzurWorld.BagMgr.GetCommonItemDataList();
		m_quickItemBagItemIdList.Clear();
		for (int i = 0; i < commonItemDataList.Count; i++)
		{
			int itemId = commonItemDataList.get_Item(i).itemId;
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
			TDQuickbarItem data2 = TDBaseTable<TDQuickbarItemTable, TDQuickbarItem, int>.GetData(itemId);
			if (data != null && data2 != null)
			{
				m_quickItemBagItemIdList.Add(itemId);
			}
		}
	}

	private void SortQuickItemBagItemIdList()
	{
		m_quickItemBagItemIdList.Sort((int left, int right) =>
		{
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(left);
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(right);
			bool flag = AzurWorld.BagMgr.IsItemInQuickItemBar(left);
			bool flag2 = AzurWorld.BagMgr.IsItemInQuickItemBar(right);
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			if (flag)
			{
				int quickItemBarShortcutByItemId = AzurWorld.BagMgr.GetQuickItemBarShortcutByItemId(left);
				int quickItemBarShortcutByItemId2 = AzurWorld.BagMgr.GetQuickItemBarShortcutByItemId(right);
				if (quickItemBarShortcutByItemId != quickItemBarShortcutByItemId2)
				{
					if (quickItemBarShortcutByItemId >= quickItemBarShortcutByItemId2)
					{
						return 1;
					}
					return -1;
				}
			}
			if (data.rarity != data2.rarity)
			{
				return -(data.rarity - data2.rarity);
			}
			int itemNum = AzurWorld.BagMgr.getItemNum(left);
			int itemNum2 = AzurWorld.BagMgr.getItemNum(right);
			if (itemNum != itemNum2)
			{
				if (itemNum <= itemNum2)
				{
					return 1;
				}
				return -1;
			}
			return (data.id != data2.id) ? (data.id - data2.id) : (-1);
		});
	}

	private void InitSelectQuickItemBagItem()
	{
		if (m_quickItemBagItemIdList.Count == 0)
		{
			m_selectedCellIndex = -1;
			m_selectedItemId = -1;
			RefreshQuickItemTip();
		}
		else
		{
			m_selectedCellIndex = 0;
			m_selectedItemId = m_quickItemBagItemIdList.get_Item(m_selectedCellIndex);
		}
	}

	private void RefreshPage()
	{
		RefreshQuickItemBag();
		RefreshQuickItemTip();
		RefreshShortcutBar();
	}

	private void RefreshQuickItemBag()
	{
		int num = (AppConfigManager.IsPcPlatformForUI ? 9 : 9);
		int totalCount = math.max((int)math.ceil((float)m_quickItemBagItemIdList.Count / (float)num) * num, num * 6);
		if (m_cellQuickItemBagGridView.totalCount == 0)
		{
			m_cellQuickItemBagGridView.totalCount = totalCount;
			m_cellQuickItemBagGridView.ReloadData(0, fillViewRect: false, refreshImmediately: true);
		}
		else
		{
			m_cellQuickItemBagGridView.ReloadDataAndKeepView(totalCount);
		}
	}

	private void RefreshQuickItemTip()
	{
		m_moduleQuickItemBagTip.SetItemId(m_selectedItemId);
	}

	private void RefreshShortcutBar()
	{
		if (m_cellQuickItemBarTableComponent.Count() != 6)
		{
			m_cellQuickItemBarTableView.totalCount = 6;
			m_cellQuickItemBarTableView.ReloadData();
			return;
		}
		foreach (CellQuickItemBar item in m_cellQuickItemBarTableComponent)
		{
			int cellIndex = item.GetCellIndex();
			int quickItemBarShortcut = cellIndex + 1;
			int itemIdOfQuickItemBarByShortcut = AzurWorld.BagMgr.GetItemIdOfQuickItemBarByShortcut(quickItemBarShortcut);
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(itemIdOfQuickItemBarByShortcut);
			item.RefreshCell(cellIndex, itemIdOfQuickItemBarByShortcut, itemNumByItemId, OnClickCellQuickItemBarCallback);
		}
	}

	private void OnAddCellQuickItemBag(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		CellQuickItemBag cellQuickItemBag = m_cellQuickItemBagTableComponent.Spawn(go, id);
		if (m_quickItemBagItemIdList.Count > id)
		{
			int itemId = m_quickItemBagItemIdList.get_Item(id);
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(itemId);
			cellQuickItemBag.RefreshCell(id, itemId, itemNumByItemId, OnClickCellQuickItemBagCallback);
			bool isInQuickItemBar = AzurWorld.BagMgr.IsItemInQuickItemBar(itemId);
			cellQuickItemBag.RefreshIsInQuickItemBar(isInQuickItemBar);
			bool flag = cellQuickItemBag.GetItemId() == m_selectedItemId;
			cellQuickItemBag.SetSelect(flag);
		}
		else
		{
			cellQuickItemBag.RefreshCell(id, -1, -1);
			cellQuickItemBag.RefreshIsInQuickItemBar(isInQuickItemBar: false);
		}
	}

	private void OnAddCellQuickItemBar(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		CellQuickItemBar cellQuickItemBar = m_cellQuickItemBarTableComponent.Spawn(go, id);
		int quickItemBarShortcut = id + 1;
		int itemIdOfQuickItemBarByShortcut = AzurWorld.BagMgr.GetItemIdOfQuickItemBarByShortcut(quickItemBarShortcut);
		int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(itemIdOfQuickItemBarByShortcut);
		cellQuickItemBar.RefreshCell(id, itemIdOfQuickItemBarByShortcut, itemNumByItemId, OnClickCellQuickItemBarCallback);
	}

	private void ShowOrHideShortcut(bool isShow)
	{
		ModuleShortcutGuidePcUiPanelEventArgs e = new ModuleShortcutGuidePcUiPanelEventArgs();
		e.m_shortcutGuidePcUiPanel = ShortcutGuidePcUIPanel.PageQuickItemBar;
		if (isShow)
		{
			ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcShowUiPanel, e);
		}
		else
		{
			ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcHideUiPanel, e);
		}
	}

	private void InitDragEvents()
	{
		ScreenTouch.OnUI_LongTapStart += OnUIDragStart;
		ScreenTouch.OnUI_LongTap += OnUIDrag;
		ScreenTouch.OnUI_LongTapEnd += OnUIDragEnd;
		ScreenTouch.On_DragStart += OnUIDragStart;
		ScreenTouch.OnUI_Drag += OnUIDrag;
		ScreenTouch.OnUI_DragEnd += OnUIDragEnd;
	}

	private void DisposeDragEvents()
	{
		ScreenTouch.OnUI_LongTapStart -= OnUIDragStart;
		ScreenTouch.OnUI_LongTap -= OnUIDrag;
		ScreenTouch.OnUI_LongTapEnd -= OnUIDragEnd;
		ScreenTouch.On_DragStart -= OnUIDragStart;
		ScreenTouch.OnUI_Drag -= OnUIDrag;
		ScreenTouch.OnUI_DragEnd -= OnUIDragEnd;
	}

	private void OnUIDragStart(Gesture gesture)
	{
		m_cellQuickItemBagGridView.disableScroll = true;
		m_cellQuickItemBarTableView.disableScroll = true;
		if (m_isRealDragging)
		{
			return;
		}
		for (int i = 0; i < m_cellQuickItemBarTableComponent.Count(); i++)
		{
			CellQuickItemBar cellByIndex = m_cellQuickItemBarTableComponent.GetCellByIndex(i);
			if (gesture.IsOverRectTransform(cellByIndex.gameObject.transform as RectTransform, CameraManager.uiCamera))
			{
				m_startDragCellType = DragCellType.Bar;
				m_startDragCellIndex = cellByIndex.GetCellIndex();
				break;
			}
		}
		if (m_startDragCellType == DragCellType.None)
		{
			for (int j = 0; j < m_cellQuickItemBagTableComponent.Count(); j++)
			{
				CellQuickItemBag cellByIndex2 = m_cellQuickItemBagTableComponent.GetCellByIndex(j);
				if (gesture.IsOverRectTransform(cellByIndex2.gameObject.transform as RectTransform, CameraManager.uiCamera))
				{
					m_startDragCellType = DragCellType.Bag;
					m_startDragCellIndex = cellByIndex2.GetCellIndex();
					break;
				}
			}
		}
		if (m_startDragCellType == DragCellType.Bag)
		{
			m_startDragCellItemId = m_quickItemBagItemIdList.get_Item(m_startDragCellIndex);
		}
		else
		{
			int quickItemBarShortcut = m_startDragCellIndex + 1;
			m_startDragCellItemId = AzurWorld.BagMgr.GetItemIdOfQuickItemBarByShortcut(quickItemBarShortcut);
		}
		bool flag = true;
		if (m_startDragCellItemId == -1)
		{
			flag = false;
		}
		if (m_startDragCellType == DragCellType.Bag && AzurWorld.BagMgr.IsItemInQuickItemBar(m_startDragCellItemId))
		{
			flag = false;
		}
		if (!flag)
		{
			ResetDragFields();
			return;
		}
		if (m_startDragCellType == DragCellType.Bag)
		{
			m_selectedCellIndex = m_startDragCellIndex;
			m_selectedItemId = m_quickItemBagItemIdList.get_Item(m_selectedCellIndex);
			RefreshQuickItemTip();
			foreach (CellQuickItemBag item in m_cellQuickItemBagTableComponent)
			{
				item.SetSelect(item.GetItemId() == m_selectedItemId);
			}
		}
		AzurWorld.FlymsgManager.StartLongPress(gesture, 0.5f, () =>
		{
			m_isRealDragging = true;
			m_cellQuickItemBagDrag.SetCellIconBagContent(3, m_startDragCellItemId, AzurWorld.BagMgr.getItemNumByItemId(m_startDragCellItemId));
			CameraManager.uiCamera.ScreenPointToLocalPointInRectangle(m_boardRectTrans, gesture.position.x, gesture.position.y, out var x, out var y);
			m_cellQuickItemBagDragRectTrans.anchoredPosition = new Vector2(x, y);
			m_cellQuickItemBagDragRectTrans.ActiveTrans(isActive: true);
			m_cellQuickItemBagDrag.PlayFx("anim_cellicon_startDrag");
			if (m_startDragCellType == DragCellType.Bag)
			{
				m_cellQuickItemBagTableComponent.GetCellByIndex(m_startDragCellIndex)?.PlayFx("anim_cellicon_startDrag");
			}
			else if (m_startDragCellType == DragCellType.Bar)
			{
				m_cellQuickItemBarTableComponent.GetCellByIndex(m_startDragCellIndex)?.PlayFx("anim_cellicon_startDrag");
			}
		});
	}

	private void OnUIDrag(Gesture gesture)
	{
		if (m_isRealDragging)
		{
			CameraManager.uiCamera.ScreenPointToLocalPointInRectangle(m_boardRectTrans, gesture.position.x, gesture.position.y, out var x, out var y);
			m_cellQuickItemBagDragRectTrans.anchoredPosition = new Vector2(x, y);
		}
	}

	private void OnUIDragEnd(Gesture gesture)
	{
		m_cellQuickItemBagGridView.disableScroll = false;
		m_cellQuickItemBarTableView.disableScroll = false;
		if (!m_isRealDragging)
		{
			ResetDragFields();
			return;
		}
		DragCellType dragCellType = DragCellType.None;
		int num = -1;
		for (int i = 0; i < m_cellQuickItemBarTableComponent.Count(); i++)
		{
			CellQuickItemBar cellByIndex = m_cellQuickItemBarTableComponent.GetCellByIndex(i);
			if (gesture.IsOverRectTransform(cellByIndex.gameObject.transform as RectTransform, CameraManager.uiCamera))
			{
				dragCellType = DragCellType.Bar;
				num = cellByIndex.GetCellIndex();
				break;
			}
		}
		if (dragCellType == DragCellType.None)
		{
			for (int j = 0; j < m_cellQuickItemBagTableComponent.Count(); j++)
			{
				CellQuickItemBag cellByIndex2 = m_cellQuickItemBagTableComponent.GetCellByIndex(j);
				if (gesture.IsOverRectTransform(cellByIndex2.gameObject.transform as RectTransform, CameraManager.uiCamera))
				{
					dragCellType = DragCellType.Bag;
					num = cellByIndex2.GetCellIndex();
					break;
				}
			}
		}
		int num2 = -1;
		if (dragCellType == DragCellType.Bag)
		{
			if (m_quickItemBagItemIdList.TryGet(num, out var result))
			{
				num2 = result;
			}
		}
		else
		{
			int quickItemBarShortcut = num + 1;
			num2 = AzurWorld.BagMgr.GetItemIdOfQuickItemBarByShortcut(quickItemBarShortcut);
		}
		if (m_startDragCellType == DragCellType.Bag)
		{
			if (dragCellType == DragCellType.Bar && m_startDragCellItemId != num2)
			{
				AzurWorld.BagMgr.req_addShortcutItem(m_startDragCellItemId, num + 1);
				AzurWorld.QuickItemMgr.PlayAudio("Play_SFX_System_HotBar_Store");
			}
		}
		else if (m_startDragCellType == DragCellType.Bar)
		{
			if (dragCellType == DragCellType.Bag || dragCellType == DragCellType.None)
			{
				AzurWorld.BagMgr.req_removeShortcutItem(m_startDragCellIndex + 1, m_startDragCellItemId);
				AzurWorld.QuickItemMgr.PlayAudio("Play_SFX_System_HotBar_Withdraw");
			}
			else if (m_startDragCellIndex != num)
			{
				AzurWorld.BagMgr.req_exchangeShortcutItem(m_startDragCellIndex + 1, m_startDragCellItemId, num + 1, num2);
			}
		}
		if (m_startDragCellType == DragCellType.Bag)
		{
			m_cellQuickItemBagTableComponent.GetCellByIndex(m_startDragCellIndex)?.PlayFx("anim_cellicon_stopDrag");
		}
		else if (m_startDragCellType == DragCellType.Bar)
		{
			m_cellQuickItemBarTableComponent.GetCellByIndex(m_startDragCellIndex)?.PlayFx("anim_cellicon_stopDrag");
		}
		ResetDragFields();
		m_cellQuickItemBagDragRectTrans.ActiveTrans(isActive: false);
	}

	private void OnClickCellQuickItemBagCallback(int cellIndex)
	{
		m_selectedCellIndex = cellIndex;
		foreach (CellQuickItemBag item in m_cellQuickItemBagTableComponent)
		{
			item.SetSelect(item.GetCellIndex() == m_selectedCellIndex);
		}
		m_selectedItemId = m_quickItemBagItemIdList.get_Item(m_selectedCellIndex);
		RefreshQuickItemTip();
	}

	private void OnClickCellQuickItemBarCallback(int cellIndex)
	{
	}

	private void RegisterGamepadShortcuts()
	{
		if (!m_gamepadBound)
		{
			m_gamepadBound = true;
			UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_Square, OnStartBagToBelt);
			UIPageAreaStateMachine.instance.AddKeyListener(name, "Bar", EInputKeyType.ESubmit, OnBeltSubmit);
			UIPageAreaStateMachine.instance.AddKeyListener(name, "BagSwitch", EInputKeyType.ESubmit, OnBagReplaceSubmit);
			InputManager.AddKeyListener(EInputKeyType.EBack, OnBack);
			UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_Triangle, OnBagSwitchToBelt);
			UIPageAreaStateMachine.instance.AddKeyListener(name, "Bar", EInputKeyType.EGamepadUI_Triangle, OnBeltSwitchToBag);
			UIPageAreaStateMachine.instance.AddKeyListener(name, "Bar", EInputKeyType.EGamepadUI_Square, OnBeltStartReplace);
			UIPageAreaStateMachine.instance.AddKeyListener(name, "BarSwitch", EInputKeyType.ESubmit, OnBeltReplaceSubmit);
		}
	}

	private void UnregisterGamepadShortcuts()
	{
		if (m_gamepadBound)
		{
			m_gamepadBound = false;
			UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_Square, OnStartBagToBelt);
			UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Bar", EInputKeyType.ESubmit, OnBeltSubmit);
			UIPageAreaStateMachine.instance.RemoveKeyListener(name, "BagSwitch", EInputKeyType.ESubmit, OnBagReplaceSubmit);
			InputManager.RemoveKeyListener(EInputKeyType.EBack, OnBack);
			UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_Triangle, OnBagSwitchToBelt);
			UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Bar", EInputKeyType.EGamepadUI_Triangle, OnBeltSwitchToBag);
			UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Bar", EInputKeyType.EGamepadUI_Square, OnBeltStartReplace);
			UIPageAreaStateMachine.instance.RemoveKeyListener(name, "BarSwitch", EInputKeyType.ESubmit, OnBeltReplaceSubmit);
			ResetGamepadParams();
		}
	}

	private void OnStartBagToBelt(bool isPressed)
	{
		if (InputManager.IsEnableGamePad && m_curSelBagCell != null && !AzurWorld.BagMgr.IsItemInQuickItemBar(m_curSelBagCell.GetItemId()))
		{
			int firstEmptyQuickItemBarShortcut = AzurWorld.BagMgr.GetFirstEmptyQuickItemBarShortcut();
			int targetSubIndex = ((firstEmptyQuickItemBarShortcut != -1) ? (firstEmptyQuickItemBarShortcut - 1) : 0);
			m_gamepadOperationType = GamepadOperationType.BagReplace;
			SetFloatIconEnabled(enabled: true, m_curSelBagCell.GetItemId());
			m_curSelBagCell.PlayFx("anim_cellicon_startDrag");
			m_curSelBagCellAnimStarted = true;
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "BagSwitch", isReplace: false, 0, targetSubIndex);
		}
	}

	private void OnBeltSubmit(bool isPressed)
	{
		if (InputManager.IsEnableGamePad && m_gamepadOperationType == GamepadOperationType.Normal && m_curSelBeltCell != null)
		{
			int quickItemBarShortcutByItemId = AzurWorld.BagMgr.GetQuickItemBarShortcutByItemId(m_curSelBeltCell.GetItemId());
			AzurWorld.QuickItemMgr.PlayAudio("Play_SFX_System_HotBar_Withdraw");
			if (quickItemBarShortcutByItemId >= 0)
			{
				AzurWorld.BagMgr.req_removeShortcutItem(quickItemBarShortcutByItemId, m_curSelBeltCell.GetItemId());
			}
		}
	}

	private void OnBagReplaceSubmit(bool isPressed)
	{
		if (InputManager.IsEnableGamePad && m_gamepadOperationType == GamepadOperationType.BagReplace && m_curSelBagCell != null && m_curSelBeltCell != null)
		{
			AzurWorld.BagMgr.req_addShortcutItem(m_curSelBagCell.GetItemId(), m_curSelBeltCell.GetCellIndex() + 1);
			AzurWorld.QuickItemMgr.PlayAudio("Play_SFX_System_HotBar_Store");
			SetFloatIconEnabled(enabled: false);
			m_curSelBagCell.PlayFx("anim_cellicon_stopDrag");
			m_curSelBagCellAnimStarted = false;
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "BagSwitch", isReplace: false, -1, -1, isPop: true);
			m_gamepadOperationType = GamepadOperationType.Normal;
			inputActionBinding.SetBottomCutsGroupInitName("BagAlreadyInBelt", "Default", bDispatchEvent: true);
		}
	}

	private void OnBack(bool isPressed)
	{
		if (InputManager.IsEnableGamePad && m_gamepadOperationType != GamepadOperationType.Normal)
		{
			ResetGamepadParams();
		}
	}

	private void ResetGamepadParams()
	{
		SetFloatIconEnabled(enabled: false);
		m_gamepadOperationType = GamepadOperationType.Normal;
		if (m_curSelBagCellAnimStarted)
		{
			m_curSelBagCell.PlayFx("anim_cellicon_stopDrag");
			m_curSelBagCellAnimStarted = false;
		}
		if (m_curSelBeltCellAnimStarted)
		{
			m_curSelBeltCell.PlayFx("anim_cellicon_stopDrag");
			m_curSelBeltCellAnimStarted = false;
		}
	}

	private void OnBagSwitchToBelt(bool isPressed)
	{
		if (InputManager.IsEnableGamePad && m_gamepadOperationType == GamepadOperationType.Normal)
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "Bar", isReplace: true);
		}
	}

	private void OnBeltSwitchToBag(bool isPressed)
	{
		if (InputManager.IsEnableGamePad && m_gamepadOperationType == GamepadOperationType.Normal)
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "Default", isReplace: true);
		}
	}

	private void OnBeltStartReplace(bool isPressed)
	{
		if (InputManager.IsEnableGamePad && m_gamepadOperationType == GamepadOperationType.Normal && m_curSelBeltCell != null && m_curSelBeltCell.GetItemId() > 0)
		{
			m_gamepadOperationType = GamepadOperationType.BeltReplace;
			m_beltReplaceSourceId = m_curSelBeltCell.GetItemId();
			m_beltReplaceSourceIdx = m_curSelBeltCell.GetCellIndex();
			SetFloatIconEnabled(enabled: true, m_beltReplaceSourceId);
			m_curSelBeltCell.PlayFx("anim_cellicon_startDrag");
			m_curSelBeltCellAnimStarted = true;
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "BarSwitch", isReplace: false, 0, m_curSelBeltCell.GetCellIndex());
		}
	}

	private void OnBeltReplaceSubmit(bool isPressed)
	{
		if (InputManager.IsEnableGamePad && m_gamepadOperationType == GamepadOperationType.BeltReplace && m_curSelBeltCell != null && m_curSelBeltCell.GetItemId() != m_beltReplaceSourceId)
		{
			AzurWorld.BagMgr.req_exchangeShortcutItem(m_beltReplaceSourceIdx + 1, m_beltReplaceSourceId, m_curSelBeltCell.GetCellIndex() + 1, m_curSelBeltCell.GetItemId());
			SetFloatIconEnabled(enabled: false);
			m_curSelBeltCell.PlayFx("anim_cellicon_stopDrag");
			m_curSelBeltCellAnimStarted = false;
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "BarSwitch", isReplace: false, -1, -1, isPop: true);
			m_gamepadOperationType = GamepadOperationType.Normal;
		}
	}

	public void OnSelectedBagCell(CellQuickItemBag cell)
	{
		m_curSelBagCell = cell;
		SyncFloatIconPos(m_curSelBagCell.gameObject);
		inputActionBinding.SetBottomCutsGroupInitName(cell.GetIsInQuickItemBar() ? "BagAlreadyInBelt" : "BagNormal", "Default", bDispatchEvent: true);
	}

	public void OnDeselectedBagCell(CellQuickItemBag cell)
	{
	}

	public void OnSelectedBeltCell(CellQuickItemBar cell)
	{
		m_curSelBeltCell = cell;
		SyncFloatIconPos(m_curSelBeltCell.gameObject);
	}

	public void OnDeselectedBeltCell(CellQuickItemBar cell)
	{
	}

	private void SetFloatIconEnabled(bool enabled, int itemId = -1)
	{
		if (itemId != -1)
		{
			m_cellQuickItemBagDrag.SetCellIconBagContent(3, itemId, AzurWorld.BagMgr.getItemNumByItemId(itemId));
		}
		m_cellQuickItemBagDragRectTrans.ActiveTrans(enabled);
		if (enabled)
		{
			m_cellQuickItemBagDrag.PlayFx("anim_cellicon_startDrag");
		}
	}

	private void SyncFloatIconPos(GameObject go)
	{
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(CameraManager.uiCamera, go.transform.position);
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_boardRectTrans, screenPoint, CameraManager.uiCamera, out var localPoint))
		{
			localPoint.y += 80f;
			m_cellQuickItemBagDragRectTrans.SetAnchoredPosition(localPoint.x, localPoint.y);
		}
	}
}
