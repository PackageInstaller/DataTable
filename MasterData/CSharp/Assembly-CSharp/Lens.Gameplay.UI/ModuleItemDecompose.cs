using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleItemDecompose : UIModule
{
	public class SelectItem : ModuleAccessorySmeltingSortFilter.IItemInputData
	{
		public int guid;

		public int itemType;

		public int itemId;

		public int itemShowType;

		public int level;

		public int quality;

		public bool bLock;

		public int star;

		public bool hasEnhance;

		public bool waitDecompose;

		public bool bSelected;

		public int subType;

		public int wearHero;

		public List<(int itemType, int itemId, int itemNum)> decomposes;

		public Action<CellAccessorySmeltingItem> OnCellSelectCallback;

		public Action<CellAccessorySmeltingItem> OnCellDeselectCallback;

		public int GetItemId()
		{
			return itemId;
		}

		public int GetItemType()
		{
			return itemType;
		}

		public long GetGuid()
		{
			return guid;
		}
	}

	private struct RewardEntry
	{
		public int itemType;

		public int itemId;

		public int itemNum;
	}

	private class TabData
	{
		public int index;

		public int tabId;

		public int subTypeValue;
	}

	protected const string ACTIVE_BAG_TIP = "active_bagTip";

	protected const string LIST_REWARD = "list_Reward";

	protected const string SCROLL_LIST_ACCESSORY = "scrollList_accessory";

	protected const string ACTIVE_BTN_CONFIRM = "active_btn_confirm";

	protected const string ACTIVE_BTN_PROHIBITED = "active_btn_Prohibited";

	protected const string ACTIVE_GRID_VIEW = "active_gridView";

	protected const string ON_CLICK_SMELT = "onClick_smelt";

	protected const string ON_CLICK_PROHIBITED = "onClick_prohibited";

	protected const string LIST_TAB = "list_Tab";

	protected const string SEL_TAB_ID = "sel_Tab_id";

	protected const string SEL_TAB_CALLBACK = "sel_Tab_callback";

	protected const string TOGGLE_STAR_UP = "toggle_starUp";

	protected const string COLOR_TXT_STAR_UP = "color_txt_starUp";

	protected const string TOGGLE_ENHANCE = "toggle_enhance";

	protected const string COLOR_TXT_ENHANCE = "color_txt_enhance";

	protected const string TXT_ITEM_NUM_MAX = "txt_itemNumMax";

	protected const string GO_EMPTY_TIP = "go_emptyTip";

	protected const string TXT_QUICK_SELECT_DESC = "txt_quickSelectDesc";

	protected const string TOGGLE_STAR_FILTER_IS_ON = "toggle_StarFilterIsOn";

	protected const string TOGGLE_ENHANCE_FILTER_IS_ON = "toggle_EnhanceFilterIsOn";

	protected const string BTN_QUICK_FILTER = "btn_quickFilter";

	protected const string MODULE_FILTER = "module_filter";

	protected const string TXT_ITEM_NUM_CUR = "txt_itemNumCur";

	protected const string GO_DECOMPOSE_TEXT = "go_decomposeText";

	protected const string GO_QUICK_SELECT_ACTIVE = "go_quickSelectActive";

	protected const string GO_QUICK_SELECT_DISABLE = "go_quickSelectDisable";

	protected const string TXT_QUICK_SELECT_ACTIVE = "txt_quickSelectActive";

	protected const string GRID_VIEW_ON_CELL_USE = "gridView_onCellUse";

	protected GameObjectBinderWrapBool m_activeBagTip;

	protected LListBinderModuleWrap<CellBasicItem> m_listReward;

	protected LGridViewBinderModuleWrap<CellAccessorySmeltingItem> m_scrollListAccessory;

	protected GameObjectBinderWrapBool m_activeBtnConfirm;

	protected GameObjectBinderWrapBool m_activeBtnProhibited;

	protected GameObjectBinderWrapBool m_activeGridView;

	protected LButtonBinderWrap<UnityAction> m_onClickSmelt;

	protected LButtonBinderWrap<UnityAction> m_onClickProhibited;

	protected LListBinderModuleWrap<CellAccessoryTabItem> m_listTab;

	protected LTabGroupBinderWrapInt m_selTabId;

	protected LTabGroupBinderWrap<UnityAction<int>> m_selTabCallback;

	protected LToggleBinderWrap<UnityAction<bool>> m_toggleStarUp;

	protected LTextMeshProUGUIBinderWrapColor m_color_txt_starUp;

	protected LToggleBinderWrap<UnityAction<bool>> m_toggleEnhance;

	protected LTextMeshProUGUIBinderWrapColor m_color_txt_enhance;

	protected LTextMeshProUGUIBinderWrap<string> m_txtItemNumMax;

	protected GameObjectBinderWrapBool m_goEmptyTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtQuickSelectDesc;

	protected LToggleBinderWrapBool m_toggleStarFilterIsOn;

	protected LToggleBinderWrapBool m_toggleEnhanceFilterIsOn;

	protected LButtonBinderWrap<UnityAction> m_btnQuickFilter;

	protected UIBindingBinderWrap<ModuleAccessorySmeltingSortFilter> m_moduleFilter;

	protected LTextMeshProUGUIBinderWrap<string> m_txtItemNumCur;

	protected GameObjectBinderWrapBool m_goDecomposeText;

	protected GameObjectBinderWrapBool m_goQuickSelectActive;

	protected GameObjectBinderWrapBool m_goQuickSelectDisable;

	protected LTextMeshProUGUIBinderWrap<string> m_txtQuickSelectActive;

	protected LGridViewBinderWrap<UnityAction<int>> m_gridViewOnCellUse;

	protected const string GRID_VIEW_ITEM = "gridView_item";

	protected const string MODULE_BAG_TIP_TRANS = "moduleBagTipTrans";

	protected const string ANIM_SMELTING = "anim_Smelting";

	protected LGridView m_gridViewItem;

	protected RectTransform m_moduleBagTipTrans;

	protected Animation m_animSmelting;

	private const int ALL_TAB = 99999999;

	private const int MAX_SMELTING_COUNT = 500;

	private TableComponent<CellAccessorySmeltingItem> m_itemTable;

	private ModuleItemTip m_moduleItemTip;

	private static readonly List<SelectItem> EmptySelectItemList = new List<SelectItem>();

	private static readonly List<ModuleAccessorySmeltingSortFilter.IItemInputData> EmptyInputDataList = new List<ModuleAccessorySmeltingSortFilter.IItemInputData>();

	private List<SelectItem> m_sourceItems = EmptySelectItemList;

	private readonly List<SelectItem> m_displayFilteredItems = new List<SelectItem>();

	private readonly int m_cellCount = (AppConfigManager.IsPcPlatformForUI ? 45 : 32);

	private List<ModuleAccessorySmeltingSortFilter.IItemInputData> m_sortedDisplayItems = EmptyInputDataList;

	private List<ModuleAccessorySmeltingSortFilter.IItemInputData> m_gridCellDataList = EmptyInputDataList;

	private readonly Dictionary<int, SelectItem> m_sourceItemDict = new Dictionary<int, SelectItem>();

	private readonly List<ModuleAccessorySmeltingSortFilter.IItemInputData> m_filterPinnedDisplayItems = new List<ModuleAccessorySmeltingSortFilter.IItemInputData>();

	private readonly HashSet<long> m_lastFilterResultGuidSet = new HashSet<long>();

	private readonly List<SelectItem> m_selectedItems = new List<SelectItem>();

	private readonly Dictionary<int, SelectItem> m_selectedItemMap = new Dictionary<int, SelectItem>();

	private readonly List<TabData> m_tabDataList = new List<TabData>();

	private readonly List<CellBasicItemParams> m_rewardDisplayList = new List<CellBasicItemParams>();

	private readonly Dictionary<(int itemType, int itemId), CellBasicItemParams> m_rewardItemMap = new Dictionary<(int, int), CellBasicItemParams>();

	private readonly List<RewardData> m_rewardSortDataList = new List<RewardData>();

	private PageAccessorySmeltingQuickSelect.QuickSelectFilterResult m_quickSelectData;

	private int m_currentPreviewGuid;

	private bool m_isPassEnhance;

	private bool m_isPassStar;

	private int m_currentFocusGuid;

	private CellAccessorySmeltingItem m_currentSelectCell;

	private ModuleItemDecomposeOptions m_options;

	private bool m_hasRegisteredInnerBagEvents;

	private bool m_isBagDataDirty;

	public override void BindComponent()
	{
		base.BindComponent();
		m_gridViewItem = bind.GetComponent<LGridView>("gridView_item");
		m_moduleBagTipTrans = bind.GetComponent<RectTransform>("moduleBagTipTrans");
		m_animSmelting = bind.GetComponent<Animation>("anim_Smelting");
		m_activeBagTip = new GameObjectBinderWrapBool("active_bagTip", bind);
		m_listReward = new LListBinderModuleWrap<CellBasicItem>("list_Reward", bind, this);
		m_scrollListAccessory = new LGridViewBinderModuleWrap<CellAccessorySmeltingItem>("scrollList_accessory", bind, this);
		m_activeBtnConfirm = new GameObjectBinderWrapBool("active_btn_confirm", bind);
		m_activeBtnProhibited = new GameObjectBinderWrapBool("active_btn_Prohibited", bind);
		m_activeGridView = new GameObjectBinderWrapBool("active_gridView", bind);
		m_onClickSmelt = new LButtonBinderWrap<UnityAction>("onClick_smelt", bind);
		m_onClickProhibited = new LButtonBinderWrap<UnityAction>("onClick_prohibited", bind);
		m_listTab = new LListBinderModuleWrap<CellAccessoryTabItem>("list_Tab", bind, this);
		m_selTabId = new LTabGroupBinderWrapInt("sel_Tab_id", bind);
		m_selTabCallback = new LTabGroupBinderWrap<UnityAction<int>>("sel_Tab_callback", bind);
		m_toggleStarUp = new LToggleBinderWrap<UnityAction<bool>>("toggle_starUp", bind);
		m_color_txt_starUp = new LTextMeshProUGUIBinderWrapColor("color_txt_starUp", bind);
		m_toggleEnhance = new LToggleBinderWrap<UnityAction<bool>>("toggle_enhance", bind);
		m_color_txt_enhance = new LTextMeshProUGUIBinderWrapColor("color_txt_enhance", bind);
		m_txtItemNumMax = new LTextMeshProUGUIBinderWrap<string>("txt_itemNumMax", bind);
		m_goEmptyTip = new GameObjectBinderWrapBool("go_emptyTip", bind);
		m_txtQuickSelectDesc = new LTextMeshProUGUIBinderWrap<string>("txt_quickSelectDesc", bind);
		m_toggleStarFilterIsOn = new LToggleBinderWrapBool("toggle_StarFilterIsOn", bind);
		m_toggleEnhanceFilterIsOn = new LToggleBinderWrapBool("toggle_EnhanceFilterIsOn", bind);
		m_btnQuickFilter = new LButtonBinderWrap<UnityAction>("btn_quickFilter", bind);
		m_moduleFilter = new UIBindingBinderWrap<ModuleAccessorySmeltingSortFilter>("module_filter", bind, this);
		m_txtItemNumCur = new LTextMeshProUGUIBinderWrap<string>("txt_itemNumCur", bind);
		m_goDecomposeText = new GameObjectBinderWrapBool("go_decomposeText", bind);
		m_goQuickSelectActive = new GameObjectBinderWrapBool("go_quickSelectActive", bind);
		m_goQuickSelectDisable = new GameObjectBinderWrapBool("go_quickSelectDisable", bind);
		m_txtQuickSelectActive = new LTextMeshProUGUIBinderWrap<string>("txt_quickSelectActive", bind);
		m_gridViewOnCellUse = new LGridViewBinderWrap<UnityAction<int>>("gridView_onCellUse", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listReward.Dispose();
		m_scrollListAccessory.Dispose();
		m_listTab.Dispose();
		m_moduleFilter.Dispose();
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (options is ModuleItemDecomposeOptions moduleItemDecomposeOptions)
		{
			UnregisterEvents();
			m_options = moduleItemDecomposeOptions;
			InitModules();
			ApplyOptions();
			InitSubMenuTabs();
			RefreshData();
			ApplyDefaultSelectedItems();
			RegisterEvents();
		}
	}

	public override void Created()
	{
		m_moduleItemTip = AddModule<ModuleItemTip, GameObject>(this, m_moduleBagTipTrans.gameObject);
		m_itemTable = AddComponent<TableComponent<CellAccessorySmeltingItem>>();
		m_selTabCallback.Add = OnSelectTab;
		m_toggleStarUp.Add = OnToggleStarChanged;
		m_toggleEnhance.Add = OnToggleEnhanceChanged;
		LGridView gridViewItem = m_gridViewItem;
		gridViewItem.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridViewItem.cellOnUseDelegate, new CellOnUseDelegate(_OnGridViewAddCell));
		LGridView gridViewItem2 = m_gridViewItem;
		gridViewItem2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(gridViewItem2.cellOnUnuseDelegate, new CellOnUnUseDelegate(_OnGridViewRemoveCell));
		m_listTab.SetOnAddAction(OnTabCellRefresh);
		m_listReward.SetOnAddAction(OnRewardCellRefresh);
		m_onClickSmelt.Add = OnClickSmelt;
		m_onClickProhibited.Add = OnClickProhibited;
		m_btnQuickFilter.Add = OnClickQuickSelect;
		m_gridViewOnCellUse.Add = OnGridCellUse;
		SetBigTip(active: false);
	}

	public override void OnClose()
	{
		base.OnClose();
		UnregisterEvents();
		LGridView gridViewItem = m_gridViewItem;
		gridViewItem.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(gridViewItem.cellOnUseDelegate, new CellOnUseDelegate(_OnGridViewAddCell));
		LGridView gridViewItem2 = m_gridViewItem;
		gridViewItem2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Remove(gridViewItem2.cellOnUnuseDelegate, new CellOnUnUseDelegate(_OnGridViewRemoveCell));
	}

	private void ApplyOptions()
	{
		m_quickSelectData = m_options?.DefaultQuickFilterData;
		m_isPassStar = !(m_options?.IncludeStarUpItems ?? true);
		m_isPassEnhance = !(m_options?.IncludeEnhancedItems ?? true);
		m_toggleStarFilterIsOn.Value = !m_isPassStar;
		m_toggleEnhanceFilterIsOn.Value = !m_isPassEnhance;
		ClearQuickFilter();
	}

	private void ApplyDefaultSelectedItems()
	{
		if (m_options?.DefaultSelectedGuids == null || m_options.DefaultSelectedGuids.Count == 0)
		{
			return;
		}
		foreach (int defaultSelectedGuid in m_options.DefaultSelectedGuids)
		{
			AddSelectedItemByGuid(defaultSelectedGuid);
		}
		if (m_selectedItems.Count > 0)
		{
			UpdatePreview(m_selectedItems.get_Item(0).guid);
		}
	}

	private void RegisterEvents()
	{
		ModuleItemDecomposeOptions moduleItemDecomposeOptions = m_options;
		if (moduleItemDecomposeOptions == null || moduleItemDecomposeOptions.AutoRegisterBagEvents)
		{
			EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.SmeltAccessoryChange, OnSmeltAccessoryChanged);
			EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessoryHaveAdd, OnAccessoryHaveAdd);
			EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessoryLockChange, OnAccessoryLockChanged);
			m_hasRegisteredInnerBagEvents = true;
		}
		m_options?.RegisterEvents?.Invoke();
	}

	private void UnregisterEvents()
	{
		if (m_hasRegisteredInnerBagEvents)
		{
			EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.SmeltAccessoryChange, OnSmeltAccessoryChanged);
			EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.AccessoryHaveAdd, OnAccessoryHaveAdd);
			EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.AccessoryLockChange, OnAccessoryLockChanged);
			m_hasRegisteredInnerBagEvents = false;
		}
		m_options?.UnregisterEvents?.Invoke();
	}

	private void InitModules()
	{
		m_moduleFilter.Value.SetOptions(new ModuleAccessorySmeltingSortFilterOption
		{
			OnFilterSortResultChanged = OnSortFilterResultChanged
		});
	}

	private void InitSubMenuTabs()
	{
		if (m_options?.TabIdList != null && m_options.TabIdList.Count > 0)
		{
			List<int> tabIdList = m_options.TabIdList;
			m_tabDataList.Clear();
			for (int i = 0; i < tabIdList.Count; i++)
			{
				int tabId = tabIdList.get_Item(i);
				int tabSubTypeValue = GetTabSubTypeValue(tabId);
				m_tabDataList.Add(new TabData
				{
					index = i,
					tabId = tabId,
					subTypeValue = tabSubTypeValue
				});
			}
			m_listTab.Count = m_tabDataList.Count;
			int value = m_options?.DefaultTabIndex ?? 0;
			value = Mathf.Clamp(value, 0, Mathf.Max(0, m_tabDataList.Count - 1));
			m_selTabId.Value = value;
		}
		else
		{
			MJLog.LogError("tab未传入");
		}
	}

	private int GetTabSubTypeValue(int tabId)
	{
		if (tabId == 99999999)
		{
			return 99999999;
		}
		TDCommonTab data = TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetData(tabId);
		if (data != null)
		{
			return data.value;
		}
		return 99999999;
	}

	public void RefreshBagData()
	{
		RefreshData(clearSelection: true, clearFocus: true);
	}

	public bool RefreshBagDataIfDirty(bool clearSelection = false, bool clearFocus = false)
	{
		if (!m_isBagDataDirty)
		{
			return false;
		}
		RefreshData(clearSelection, clearFocus);
		return true;
	}

	public void RefreshData(bool clearSelection = true, bool clearFocus = false)
	{
		List<int> list = null;
		if (!clearSelection && m_selectedItems.Count > 0)
		{
			list = new List<int>(m_selectedItems.Count);
			foreach (SelectItem selectedItem in m_selectedItems)
			{
				if (selectedItem != null)
				{
					list.Add(selectedItem.guid);
				}
			}
		}
		LoadSourceItems();
		m_isBagDataDirty = false;
		if (clearSelection)
		{
			ClearAllSelected(clearFocus);
			if (!clearFocus)
			{
				RestoreFocusAfterReload();
			}
		}
		else
		{
			RestoreSelectedItemsAfterReload(list);
		}
		RefreshDisplayFilter();
	}

	private void LoadSourceItems()
	{
		m_sourceItemDict.Clear();
		List<SelectItem> list = null;
		if (m_options?.OnRequestSourceItems != null)
		{
			list = m_options.OnRequestSourceItems();
			if (list == null || list.Count == 0)
			{
				m_sourceItems = EmptySelectItemList;
				return;
			}
			m_sourceItems = list;
			for (int i = 0; i < m_sourceItems.Count; i++)
			{
				SelectItem selectItem = m_sourceItems.get_Item(i);
				if (selectItem != null)
				{
					selectItem.bSelected = false;
					selectItem.waitDecompose = false;
					m_sourceItemDict.set_Item(selectItem.guid, selectItem);
				}
			}
		}
		else
		{
			MJLog.LogError("数据源获取方法未传入");
			m_sourceItems = EmptySelectItemList;
		}
	}

	private void NotifySelectionChanged()
	{
		m_options?.OnSelectionChanged?.Invoke(m_selectedItems);
	}

	private void NotifyRewardChanged()
	{
		m_options?.OnRewardChanged?.Invoke(m_rewardDisplayList);
	}

	private void NotifyPreviewChanged()
	{
		SelectItem item = null;
		if (m_currentPreviewGuid > 0)
		{
			TryGetSourceItem(m_currentPreviewGuid, out item);
		}
		m_options?.OnPreviewChanged?.Invoke(item);
	}

	private void RefreshDisplayFilter()
	{
		m_displayFilteredItems.Clear();
		int currentTabSubTypeValue = GetCurrentTabSubTypeValue();
		for (int i = 0; i < m_sourceItems.Count; i++)
		{
			SelectItem selectItem = m_sourceItems.get_Item(i);
			if (selectItem != null)
			{
				if (selectItem.waitDecompose)
				{
					m_displayFilteredItems.Add(selectItem);
				}
				else if (PassDisplayFilter(selectItem, currentTabSubTypeValue))
				{
					m_displayFilteredItems.Add(selectItem);
				}
			}
		}
		SubmitItemsToSortFilter();
	}

	private bool PassDisplayFilter(SelectItem item, int subTypeValue)
	{
		if (item == null)
		{
			return false;
		}
		if (subTypeValue != 99999999 && item.subType != subTypeValue)
		{
			return false;
		}
		if (m_isPassStar && item.star > 0)
		{
			return false;
		}
		if (m_isPassEnhance && item.hasEnhance)
		{
			return false;
		}
		return true;
	}

	private void SubmitItemsToSortFilter()
	{
		m_moduleFilter.Value.SetItemList(m_displayFilteredItems);
	}

	private void OnSortFilterResultChanged(List<ModuleAccessorySmeltingSortFilter.IItemInputData> sortData)
	{
		if (!RefreshBagDataIfDirty())
		{
			List<ModuleAccessorySmeltingSortFilter.IItemInputData> list = sortData;
			if (list == null)
			{
				list = EmptyInputDataList;
			}
			CacheLastFilterResultGuids(list);
			if (!HasSortFilterCondition())
			{
				m_sortedDisplayItems = ((list.Count > 0) ? list : EmptyInputDataList);
				RefreshDisplayGrid();
			}
			else
			{
				MoveSortedSelectedToFrontWhenFiltered(list);
				m_sortedDisplayItems = ((list.Count > 0) ? list : EmptyInputDataList);
				RefreshDisplayGrid();
			}
		}
	}

	private void RefreshDisplayIfAccessoryFilterActive()
	{
		if (HasSortFilterCondition())
		{
			RefreshDisplayFilter();
		}
	}

	private void CacheLastFilterResultGuids(List<ModuleAccessorySmeltingSortFilter.IItemInputData> resultList)
	{
		m_lastFilterResultGuidSet.Clear();
		int currentTabSubTypeValue = GetCurrentTabSubTypeValue();
		for (int i = 0; i < resultList.Count; i++)
		{
			if (resultList.get_Item(i) is SelectItem selectItem && PassDisplayFilter(selectItem, currentTabSubTypeValue))
			{
				m_lastFilterResultGuidSet.Add(selectItem.guid);
			}
		}
	}

	private void RefreshDisplayGrid()
	{
		BuildGridData(m_sortedDisplayItems);
	}

	private int GetCurrentTabSubTypeValue()
	{
		if (m_tabDataList == null || m_tabDataList.Count == 0)
		{
			return 99999999;
		}
		int value = m_selTabId.Value;
		if (value < 0 || value >= m_tabDataList.Count)
		{
			return 99999999;
		}
		return m_tabDataList.get_Item(value).subTypeValue;
	}

	private void BuildGridData(List<ModuleAccessorySmeltingSortFilter.IItemInputData> dataList)
	{
		m_gridCellDataList = dataList ?? EmptyInputDataList;
		int num = Mathf.Max(1, m_gridViewItem.contentConstraintCount);
		int totalCount = Mathf.Max(Mathf.CeilToInt((float)m_cellCount / (float)num), Mathf.CeilToInt((float)m_gridCellDataList.Count / (float)num)) * num;
		m_itemTable.Clear();
		m_gridViewItem.totalCount = totalCount;
		m_gridViewItem.ReloadData(0, fillViewRect: true, refreshImmediately: true);
	}

	private void _OnGridViewAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (id >= 0)
		{
			SelectItem selectItem = ((id < m_gridCellDataList.Count) ? (m_gridCellDataList.get_Item(id) as SelectItem) : null);
			if (selectItem != null)
			{
				selectItem.OnCellSelectCallback = OnCellSelect;
				selectItem.OnCellDeselectCallback = OnCellDeselect;
				m_itemTable.Spawn(cell.gameObject, id)?.SetData(selectItem, id, OnClickItemCell);
			}
			else
			{
				m_itemTable.Spawn(cell.gameObject, id)?.SetEmpty(id, OnClickItemCell);
			}
		}
	}

	private void _OnGridViewRemoveCell(LTableViewCell cell)
	{
		if (!(cell == null) && cell.id >= 0)
		{
			m_itemTable.Despawn(cell.id);
		}
	}

	private void OnTabCellRefresh(GameObject go, int index, bool isAnim, CellAccessoryTabItem cell)
	{
		if (cell != null && index >= 0 && index < m_tabDataList.Count)
		{
			LTabItem component = go.GetComponent<LTabItem>();
			if (component != null)
			{
				component.id = index;
			}
			TabData tabData = m_tabDataList.get_Item(index);
			cell.Refresh(tabData.tabId, tabData.index, index == m_tabDataList.Count - 1);
		}
	}

	private void OnSelectTab(int index)
	{
		if (index >= 0 && index < m_tabDataList.Count)
		{
			m_selTabId.Value = index;
			if (!RefreshBagDataIfDirty(clearSelection: true, clearFocus: true))
			{
				ClearAllSelected(clearFocus: true);
				RefreshDisplayFilter();
			}
			PlayProductChangeAnimation();
			if (parent is Page page && (bool)page.navigationBinding)
			{
				page.navigationBinding.SetSelectedIndex(0);
			}
		}
	}

	private void OnToggleStarChanged(bool isOn)
	{
		m_isPassStar = !isOn;
		ColorUtility.TryParseHtmlString("#D98D2B", out var color);
		ColorUtility.TryParseHtmlString("#565756", out var color2);
		m_color_txt_starUp.Value = (m_isPassStar ? color2 : color);
		if (!RefreshBagDataIfDirty(clearSelection: true))
		{
			ClearAllSelected();
			RefreshDisplayFilter();
		}
	}

	private void OnToggleEnhanceChanged(bool isOn)
	{
		m_isPassEnhance = !isOn;
		ColorUtility.TryParseHtmlString("#D98D2B", out var color);
		ColorUtility.TryParseHtmlString("#565756", out var color2);
		m_color_txt_enhance.Value = (m_isPassEnhance ? color2 : color);
		if (!RefreshBagDataIfDirty(clearSelection: true))
		{
			ClearAllSelected();
			RefreshDisplayFilter();
		}
	}

	private void OnRewardCellRefresh(GameObject go, int index, bool isAnim, CellBasicItem cell)
	{
		if (cell != null && index >= 0 && index < m_rewardDisplayList.Count)
		{
			cell.SetDataContent(m_rewardDisplayList.get_Item(index), index);
		}
	}

	private void ClearQuickFilter()
	{
		m_quickSelectData?.Selected?.Clear();
		RefreshQuickFilterStateUI();
	}

	private void RefreshQuickFilterStateUI()
	{
		HasQuickSelectCondition();
		UpdateQuickSelectDesc();
	}

	private void OnGridCellUse(int index)
	{
		if (m_itemTable.TryGetCell(index, out var cell))
		{
			cell.PlayShowAnim();
		}
	}

	private bool TryGetSourceItem(int guid, out SelectItem item)
	{
		return m_sourceItemDict.TryGetValue(guid, out item);
	}

	private CellAccessorySmeltingItem GetVisibleCellByGuid(int guid)
	{
		Dictionary<GameObject, CellAccessorySmeltingItem> cells = m_itemTable.GetCells();
		if (cells == null)
		{
			return null;
		}
		foreach (CellAccessorySmeltingItem value in cells.Values)
		{
			if (value?.Data != null && value.Data.guid == guid)
			{
				return value;
			}
		}
		return null;
	}

	private void RefreshVisibleCellSelectionState(int guid)
	{
		GetVisibleCellByGuid(guid)?.RefreshSelectStatus();
	}

	private void UpdateVisibleCellLockState(int guid, bool isLock)
	{
		CellAccessorySmeltingItem visibleCellByGuid = GetVisibleCellByGuid(guid);
		if (visibleCellByGuid?.Data != null)
		{
			visibleCellByGuid.Data.bLock = isLock;
			visibleCellByGuid.RefreshSelectStatus();
		}
	}

	private void OnClickItemCell(CellAccessorySmeltingItem cell)
	{
		if (cell?.Data == null || cell.Data.guid <= 0)
		{
			return;
		}
		int guid = cell.Data.guid;
		if (!TryGetSourceItem(guid, out var item) || item == null)
		{
			return;
		}
		SetCurrentFocus(guid);
		if (item.wearHero != 0)
		{
			ShowFlyMsg(TDWordsTable.GetValue("notice_accessory_smelt_equiped_forbid"));
			return;
		}
		if (item.bLock)
		{
			ShowFlyMsg(TDWordsTable.GetValue("notice_accessory_smelt_locked_cannot_be_chose"));
			return;
		}
		bool waitDecompose = item.waitDecompose;
		bool flag = ((!waitDecompose) ? AddSelectedItemByGuid(guid) : RemoveSelectedItemByGuid(guid));
		if (flag & waitDecompose)
		{
			RefreshBottomCutsGroupByCell(m_currentSelectCell);
			RemoveDeselectedItemIfFilteredOut(item);
		}
	}

	private void RemoveDeselectedItemIfFilteredOut(SelectItem item)
	{
		if (item != null && HasSortFilterCondition() && !m_lastFilterResultGuidSet.Contains(item.guid))
		{
			bool flag = m_sortedDisplayItems.Remove(item);
			if (!PassDisplayFilter(item, GetCurrentTabSubTypeValue()))
			{
				m_displayFilteredItems.Remove(item);
			}
			if (flag)
			{
				RefreshDisplayGrid();
			}
		}
	}

	private void SetCurrentFocus(int guid)
	{
		if (m_currentFocusGuid == guid)
		{
			UpdatePreview(guid);
			return;
		}
		if (m_currentFocusGuid > 0 && TryGetSourceItem(m_currentFocusGuid, out var item) && item != null)
		{
			item.bSelected = false;
			RefreshVisibleCellSelectionState(m_currentFocusGuid);
		}
		m_currentFocusGuid = guid;
		if (m_currentFocusGuid > 0 && TryGetSourceItem(m_currentFocusGuid, out var item2) && item2 != null)
		{
			item2.bSelected = true;
			RefreshVisibleCellSelectionState(m_currentFocusGuid);
		}
		UpdatePreview(guid);
	}

	private bool IsSelected(int guid)
	{
		return m_selectedItemMap.ContainsKey(guid);
	}

	private void RestoreSelectedItemsAfterReload(List<int> selectedGuids)
	{
		m_selectedItems.Clear();
		m_selectedItemMap.Clear();
		if (selectedGuids != null)
		{
			foreach (int selectedGuid in selectedGuids)
			{
				if (TryGetSourceItem(selectedGuid, out var item) && item != null)
				{
					item.waitDecompose = true;
					m_selectedItems.Add(item);
					m_selectedItemMap.set_Item(selectedGuid, item);
				}
			}
		}
		RestoreFocusAfterReload();
		RefreshSelectionUiState();
		NotifySelectionChanged();
	}

	private void RestoreFocusAfterReload()
	{
		if (m_currentFocusGuid > 0)
		{
			if (TryGetSourceItem(m_currentFocusGuid, out var item) && item != null)
			{
				item.bSelected = true;
				return;
			}
			m_currentFocusGuid = 0;
			m_currentPreviewGuid = 0;
			SetBigTip(active: false);
			NotifyPreviewChanged();
		}
	}

	private bool AddSelectedItemByGuid(int guid, bool refreshCell = true, bool clearQuickSelect = true)
	{
		if (!TryGetSourceItem(guid, out var item) || item == null)
		{
			return false;
		}
		if (m_selectedItemMap.ContainsKey(guid))
		{
			return false;
		}
		if (m_selectedItems.Count >= 500)
		{
			ShowFlyMsg(TDWordsTable.GetValue("notice_accessory_smelt_full"));
			return false;
		}
		if (item.bLock)
		{
			ShowFlyMsg(TDWordsTable.GetValue("notice_accessory_smelt_locked_cannot_be_chose"));
			return false;
		}
		if (item.wearHero != 0)
		{
			ShowFlyMsg(TDWordsTable.GetValue("notice_accessory_smelt_equiped_forbid"));
			return false;
		}
		item.waitDecompose = true;
		m_selectedItems.Add(item);
		m_selectedItemMap.set_Item(guid, item);
		AddRewardSummary(BuildRewardEntries(item));
		if (refreshCell)
		{
			RefreshVisibleCellSelectionState(guid);
		}
		RefreshSelectionUiState();
		if (clearQuickSelect)
		{
			ClearQuickFilter();
		}
		NotifySelectionChanged();
		NotifyRewardChanged();
		return true;
	}

	private bool RemoveSelectedItemByGuid(int guid, bool refreshCell = true)
	{
		if (!m_selectedItemMap.TryGetValue(guid, out var value) || value == null)
		{
			return false;
		}
		m_selectedItemMap.Remove(guid);
		m_selectedItems.Remove(value);
		value.waitDecompose = false;
		RemoveRewardSummary(BuildRewardEntries(value));
		if (refreshCell)
		{
			RefreshVisibleCellSelectionState(guid);
		}
		RefreshSelectionUiState();
		ClearQuickFilter();
		NotifySelectionChanged();
		NotifyRewardChanged();
		return true;
	}

	private void ClearAllSelected(bool clearFocus = false, bool clearQuickSelect = true)
	{
		if (m_selectedItems.Count > 0)
		{
			foreach (SelectItem selectedItem in m_selectedItems)
			{
				if (selectedItem != null)
				{
					selectedItem.waitDecompose = false;
				}
			}
		}
		m_selectedItems.Clear();
		m_selectedItemMap.Clear();
		ClearRewardSummary();
		RefreshRewardList();
		Dictionary<GameObject, CellAccessorySmeltingItem> cells = m_itemTable.GetCells();
		if (cells != null)
		{
			foreach (CellAccessorySmeltingItem value in cells.Values)
			{
				if (value?.Data != null)
				{
					value.RefreshSelectStatus();
				}
			}
		}
		if (clearFocus)
		{
			if (m_currentFocusGuid > 0 && TryGetSourceItem(m_currentFocusGuid, out var item) && item != null)
			{
				item.bSelected = false;
			}
			m_currentFocusGuid = 0;
			m_currentPreviewGuid = 0;
			SetBigTip(active: false);
			NotifyPreviewChanged();
		}
		RefreshSelectionUiState();
		if (clearQuickSelect)
		{
			ClearQuickFilter();
		}
		NotifySelectionChanged();
		NotifyRewardChanged();
	}

	private void RefreshSelectionUiState()
	{
		bool flag = m_selectedItems.Count > 0;
		m_activeBtnConfirm.Value = flag;
		m_activeBtnProhibited.Value = !flag;
		m_goDecomposeText.Value = flag;
		UpdateItemNumText();
	}

	private void UpdateItemNumText()
	{
		int count = m_selectedItems.Count;
		int intVal = TDGameTable.GetData("BAG_LIMIT_ACCESSORY").intVal;
		m_txtItemNumMax.Value = intVal.ToString();
		m_txtItemNumCur.Value = count.ToString();
	}

	private void OnClickQuickSelect()
	{
		RefreshBagDataIfDirty();
		PageAccessorySmeltingQuickSelectOption pageAccessorySmeltingQuickSelectOption = ClassManager.Get<PageAccessorySmeltingQuickSelectOption>();
		pageAccessorySmeltingQuickSelectOption.OnConfirm = OnQuickSelectConfirmed;
		pageAccessorySmeltingQuickSelectOption.EnterData = m_quickSelectData;
		UIManager.Open("PageAccessorySmeltingQuickSelect", pageAccessorySmeltingQuickSelectOption);
	}

	private void OnQuickSelectConfirmed(PageAccessorySmeltingQuickSelect.QuickSelectFilterResult filterData)
	{
		m_quickSelectData = filterData;
		ClearAllSelected(clearFocus: false, clearQuickSelect: false);
		if (!HasQuickSelectCondition())
		{
			RefreshDisplayIfAccessoryFilterActive();
			RefreshQuickFilterStateUI();
			SetBigTip(active: false);
		}
		else
		{
			ApplyQuickSelect();
			RefreshQuickFilterStateUI();
		}
	}

	private void ApplyQuickSelect()
	{
		if (!HasQuickSelectCondition())
		{
			return;
		}
		int num = 0;
		bool flag = false;
		for (int i = 0; i < m_sortedDisplayItems.Count; i++)
		{
			if (!(m_sortedDisplayItems.get_Item(i) is SelectItem selectItem) || !MatchQuickSelectRule(selectItem))
			{
				continue;
			}
			if (m_selectedItems.Count >= 500)
			{
				if (!flag)
				{
					ShowFlyMsg(TDWordsTable.GetValue("notice_accessory_smelt_full"));
					flag = true;
				}
				break;
			}
			if (AddSelectedItemByGuid(selectItem.guid, refreshCell: true, clearQuickSelect: false) && num == 0)
			{
				num = selectItem.guid;
			}
		}
		RefreshDisplayIfAccessoryFilterActive();
		PlayProductChangeAnimation();
		if (num > 0)
		{
			UpdatePreview(num);
			return;
		}
		SetBigTip(active: false);
		ClearQuickFilter();
		ShowFlyMsg(TDWordsTable.GetValue("ui_accessory_filter_target_accessory_not_exist"));
	}

	private bool HasQuickSelectCondition()
	{
		if (m_quickSelectData?.Selected == null || m_quickSelectData.Selected.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<PageAccessorySmeltingQuickSelect.EFilterType, List<int>> item in m_quickSelectData.Selected)
		{
			if (item.Value != null && item.Value.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	private bool MatchQuickSelectRule(SelectItem item)
	{
		if (item == null || !HasQuickSelectCondition())
		{
			return false;
		}
		foreach (KeyValuePair<PageAccessorySmeltingQuickSelect.EFilterType, List<int>> item2 in m_quickSelectData.Selected)
		{
			PageAccessorySmeltingQuickSelect.EFilterType key = item2.Key;
			List<int> value = item2.Value;
			if (key == PageAccessorySmeltingQuickSelect.EFilterType.Rarity && !MatchRarityQuickRule(item, value))
			{
				return false;
			}
		}
		return true;
	}

	private bool MatchRarityQuickRule(SelectItem item, List<int> selectedValues)
	{
		if (item == null || selectedValues == null || selectedValues.Count == 0)
		{
			return false;
		}
		return item.quality <= selectedValues.get_Item(0);
	}

	private void UpdateQuickSelectDesc()
	{
		if (m_quickSelectData != null && m_quickSelectData.Selected != null && m_quickSelectData.Selected.TryGetValue(PageAccessorySmeltingQuickSelect.EFilterType.Rarity, out var value) && value != null && value.Count > 0)
		{
			string quickFilterKey = GetQuickFilterKey(value.get_Item(0));
			m_txtQuickSelectActive.Value = string.Format(TDWordsTable.GetValue("accessory_quick_choose_rarity_text"), quickFilterKey);
			m_goQuickSelectActive.Value = true;
			m_goQuickSelectDisable.Value = false;
		}
		else
		{
			m_txtQuickSelectDesc.Value = TDWordsTable.GetValue("ui_accessory_filter_accessory_quick_select");
			m_goQuickSelectActive.Value = false;
			m_goQuickSelectDisable.Value = true;
		}
	}

	private string GetQuickFilterKey(int filterId)
	{
		return filterId switch
		{
			0 => TDWordsTable.GetValue("accessory_quick_choose_rarity_0"), 
			1 => TDWordsTable.GetValue("accessory_quick_choose_rarity_1"), 
			2 => TDWordsTable.GetValue("accessory_quick_choose_rarity_2"), 
			3 => TDWordsTable.GetValue("accessory_quick_choose_rarity_3"), 
			4 => TDWordsTable.GetValue("accessory_quick_choose_rarity_4"), 
			_ => "", 
		};
	}

	private List<RewardEntry> BuildRewardEntries(SelectItem item)
	{
		List<RewardEntry> list = new List<RewardEntry>();
		if (item == null)
		{
			return list;
		}
		_ = item.decomposes;
		List<List<int>> accessoryReturnReward = TDAccessoryLevelTable.GetAccessoryReturnReward(item.itemId, item.level);
		if (accessoryReturnReward != null)
		{
			foreach (List<int> item2 in accessoryReturnReward)
			{
				if (item2 != null && item2.Count >= 3)
				{
					list.Add(new RewardEntry
					{
						itemType = item2.get_Item(0),
						itemId = item2.get_Item(1),
						itemNum = item2.get_Item(2)
					});
				}
			}
		}
		int num = 1;
		if (item.star > 0)
		{
			for (int i = 1; i <= item.star; i++)
			{
				TDAccessoryUpgrade config = AzurWorld.AccessoryMgr.getAccessoryUpgradeConfig(item.quality, i).config;
				if (config.rarity == item.quality && config.grade == i)
				{
					num += config.count;
				}
			}
		}
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(item.itemId);
		if (data != null)
		{
			List<RewardData> list2 = DataUtil.ParseRewardConfig(data.smeltReturn);
			if (list2 != null)
			{
				foreach (RewardData item3 in list2)
				{
					list.Add(new RewardEntry
					{
						itemType = item3.itemType,
						itemId = item3.itemId,
						itemNum = item3.itemNum * num
					});
				}
			}
		}
		return list;
	}

	private void AddRewardSummary(List<RewardEntry> rewards)
	{
		if (rewards == null || rewards.Count == 0)
		{
			return;
		}
		foreach (RewardEntry reward in rewards)
		{
			(int, int) key = (reward.itemType, reward.itemId);
			if (m_rewardItemMap.TryGetValue(key, out var value))
			{
				value.itemNum += reward.itemNum;
				continue;
			}
			m_rewardItemMap.set_Item(key, new CellBasicItemParams
			{
				itemType = reward.itemType,
				itemId = reward.itemId,
				itemNum = reward.itemNum
			});
		}
		RefreshRewardList();
	}

	private void RemoveRewardSummary(List<RewardEntry> rewards)
	{
		if (rewards == null || rewards.Count == 0)
		{
			return;
		}
		bool flag = false;
		foreach (RewardEntry reward in rewards)
		{
			(int, int) key = (reward.itemType, reward.itemId);
			if (m_rewardItemMap.TryGetValue(key, out var value))
			{
				value.itemNum -= reward.itemNum;
				if (value.itemNum <= 0)
				{
					m_rewardItemMap.Remove(key);
				}
				flag = true;
			}
		}
		if (flag)
		{
			RefreshRewardList();
		}
	}

	private void ClearRewardSummary()
	{
		m_rewardItemMap.Clear();
		m_rewardDisplayList.Clear();
		m_rewardSortDataList.Clear();
	}

	private void RefreshRewardList()
	{
		m_rewardDisplayList.Clear();
		m_rewardSortDataList.Clear();
		foreach (CellBasicItemParams value in m_rewardItemMap.Values)
		{
			m_rewardSortDataList.Add(new RewardData
			{
				itemType = value.itemType,
				itemId = value.itemId,
				itemNum = value.itemNum
			});
		}
		List<CommonItem> list = DataUtil.ParseAndSortClientRewardConfig(m_rewardSortDataList);
		for (int i = 0; i < list.Count; i++)
		{
			CommonItem commonItem = list.get_Item(i);
			m_rewardDisplayList.Add(new CellBasicItemParams
			{
				itemType = (int)commonItem.itemType,
				itemId = (int)commonItem.itemId,
				itemNum = (int)commonItem.itemNum
			});
		}
		m_listReward.Count = m_rewardDisplayList.Count;
		NotifyRewardChanged();
	}

	private void UpdatePreview(int guid)
	{
		m_currentPreviewGuid = guid;
		UpdateBagTip();
		NotifyPreviewChanged();
	}

	private void UpdateBagTip()
	{
		if (m_currentPreviewGuid <= 0)
		{
			SetBigTip(active: false);
			return;
		}
		AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(m_currentPreviewGuid);
		if (accessory == null)
		{
			SetBigTip(active: false);
			return;
		}
		ModuleItemTipParams moduleItemTipParams = ClassManager.Get<ModuleItemTipParams>();
		moduleItemTipParams.OnReset();
		moduleItemTipParams.itemId = accessory.accessoryId;
		moduleItemTipParams.guid = (ulong)m_currentFocusGuid;
		moduleItemTipParams.itemType = 15;
		moduleItemTipParams.bHideFuncBtn = true;
		m_moduleItemTip.InitModule(moduleItemTipParams);
		SetBigTip(active: true);
	}

	private void SetBigTip(bool active)
	{
		m_activeBagTip.Value = active;
		m_goEmptyTip.Value = !active;
	}

	private void PlayProductChangeAnimation()
	{
		m_animSmelting.Stop();
		m_animSmelting.Play("anim_product_change");
	}

	private void OnClickSmelt()
	{
		if (m_selectedItems.Count <= 0)
		{
			ShowFlyMsg(TDWordsTable.GetValue("notice_accessory_smelt_chose"));
		}
		else if (m_options?.OnConfirm != null)
		{
			m_options.OnConfirm(m_selectedItems, m_rewardDisplayList);
		}
		else
		{
			MJLog.LogError("分解按钮处理没有传入！");
		}
	}

	private void OnClickProhibited()
	{
		AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_accessory_smelt_chose"));
	}

	private void OnSmeltAccessoryChanged(EBagEvent events, VarList varList)
	{
		RefreshBagData();
	}

	private void OnAccessoryHaveAdd(EBagEvent events, VarList varList)
	{
		m_isBagDataDirty = true;
	}

	private void OnAccessoryLockChanged(EBagEvent events, VarList varList)
	{
		int guid = varList.GetInt(0);
		bool flag = varList.GetBool(1);
		if (!TryGetSourceItem(guid, out var item) || item == null)
		{
			RefreshBagData();
			return;
		}
		item.bLock = flag;
		UpdateVisibleCellLockState(guid, flag);
		if (flag && RemoveSelectedItemByGuid(guid))
		{
			ShowFlyMsg(TDWordsTable.GetValue("notice_accessory_smelt_lock_cancel_chose"));
		}
		RefreshDisplayFilter();
	}

	private void ShowFlyMsg(string msg)
	{
		AzurWorld.FlymsgManager.ShowNormalMsg(msg);
	}

	private bool HasSortFilterCondition()
	{
		if (m_moduleFilter.Value != null)
		{
			return m_moduleFilter.Value.HasAnySelected();
		}
		return false;
	}

	private void MoveSortedSelectedToFrontWhenFiltered(List<ModuleAccessorySmeltingSortFilter.IItemInputData> resultList)
	{
		m_filterPinnedDisplayItems.Clear();
		if (resultList == null || m_displayFilteredItems == null || m_displayFilteredItems.Count == 0)
		{
			return;
		}
		for (int i = 0; i < m_displayFilteredItems.Count; i++)
		{
			SelectItem selectItem = m_displayFilteredItems.get_Item(i);
			if (selectItem != null && selectItem.waitDecompose)
			{
				m_filterPinnedDisplayItems.Add(selectItem);
			}
		}
		if (m_filterPinnedDisplayItems.Count == 0)
		{
			return;
		}
		m_moduleFilter.Value.SortItemList(m_filterPinnedDisplayItems);
		for (int num = resultList.Count - 1; num >= 0; num--)
		{
			if (resultList.get_Item(num) is SelectItem { waitDecompose: not false })
			{
				resultList.RemoveAt(num);
			}
		}
		resultList.InsertRange(0, m_filterPinnedDisplayItems);
	}

	private void OnCellSelect(CellAccessorySmeltingItem cell)
	{
		m_currentSelectCell = cell;
		RefreshBottomCutsGroupByCell(m_currentSelectCell);
		RefreshCellTip(cell);
		if (cell?.Data != null && cell.Data.guid > 0)
		{
			SetCurrentFocus(cell.Data.guid);
		}
	}

	private void OnCellDeselect(CellAccessorySmeltingItem cell)
	{
		if (m_currentSelectCell == cell)
		{
			m_currentSelectCell = null;
			RefreshBottomCutsGroupByCell(m_currentSelectCell);
		}
	}

	private void RefreshCellTip(CellAccessorySmeltingItem cell)
	{
		SelectItem selectItem = cell?.Data;
		if (selectItem != null && selectItem.guid > 0)
		{
			ModuleItemTipParams moduleItemTipParams = ClassManager.Get<ModuleItemTipParams>();
			moduleItemTipParams.OnReset();
			moduleItemTipParams.itemId = selectItem.itemId;
			moduleItemTipParams.guid = (ulong)selectItem.guid;
			moduleItemTipParams.itemType = selectItem.itemType;
			moduleItemTipParams.bHideFuncBtn = true;
			m_moduleItemTip.InitModule(moduleItemTipParams);
			m_activeBagTip.Value = true;
		}
	}

	private void RefreshBottomCutsGroupByCell(CellAccessorySmeltingItem cell)
	{
		if (parent is Page page && (bool)page.inputActionBinding)
		{
			SelectItem selectItem = cell?.Data;
			string groupName = ((selectItem != null && selectItem.waitDecompose) ? "SelectedGroup" : "UnselectedGroup");
			page.inputActionBinding.SetBottomCutsGroupInitName(groupName, "Default", bDispatchEvent: true);
		}
	}
}
