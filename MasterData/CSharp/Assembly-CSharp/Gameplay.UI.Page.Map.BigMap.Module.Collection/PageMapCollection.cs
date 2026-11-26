using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Gameplay.UI.Page.Map.BigMap.Module.Collection;

[CSPage("pageMapCollection")]
public class PageMapCollection : Azur.Gameplay.UI.Page
{
	private const string SCROLL_LIST_MAP_COLLECTION = "scrollList_mapCollection";

	private const string TAB_LIST = "tabList";

	private const string ON_SELECT_TAB = "onSelectTab";

	private const string ON_CLICK_TRACE = "onClick_trace";

	private const string MODULE_BAG_TIP = "module_bagTip";

	private const string GO_BAG_TIP = "go_bagTip";

	private const string SHOW_MAP_COLLECTION_TRACE_TIP = "show_mapCollectionTraceTip";

	private const string TRACE_TXT = "trace_txt";

	private const string ON_CLICK_CANCEL_MAP_COLLECTION_TRACE = "onClick_cancelMapCollectionTrace";

	private const string TRACE_BTN_TXT = "traceBtn_txt";

	private const string ON_CLICK_BACK = "onClick_back";

	private const string ON_CLICK_CLOSE = "onClick_close";

	private const string CURRENT_TAB_ID = "currentTabId";

	private LGridViewBinderModuleWrap<CellMapCollectionItem> m_scrollListMapCollection;

	private LListBinderModuleWrap<CellTutorialTab> m_tabList;

	private LTabGroupBinderWrap<UnityAction<int>> m_onSelectTab;

	private LButtonBinderWrap<UnityAction> m_onClickTrace;

	private UIBindingBinderWrap<Lens.Gameplay.UI.ModuleBagTip> m_moduleBagTip;

	private GameObjectBinderWrapBool m_goBagTip;

	private GameObjectBinderWrapBool m_showMapCollectionTraceTip;

	private LTextMeshProUGUIBinderWrap<string> m_traceTxt;

	private LButtonBinderWrap<UnityAction> m_onClickCancelMapCollectionTrace;

	private LTextMeshProUGUIBinderWrap<string> m_traceBtnTxt;

	private LButtonBinderWrap<UnityAction> m_onClickBack;

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private LTabGroupBinderWrapInt m_currentTabId;

	private const string LIST_MAP_COLLECTION = "list_mapCollection";

	private LGridView m_listMapCollection;

	private const string TabNameEn = "WORLDCOLLECTTYPE";

	private static readonly Dictionary<int, string> s_tabIconPathList = new Dictionary<int, string>
	{
		[1] = "UI/Atlas/MapCollection/tex_worldcollecting_icon_jg.png",
		[2] = "UI/Atlas/MapCollection/tex_worldcollecting_icon_yc.png",
		[3] = "UI/Atlas/MapCollection/tex_worldcollecting_icon_hh.png",
		[4] = "UI/Atlas/MapCollection/tex_worldcollecting_icon_sc.png",
		[5] = "UI/Atlas/MapCollection/tex_worldcollecting_icon_jc.png"
	};

	private readonly List<PageMapCollectionTabData> m_tabItems = new List<PageMapCollectionTabData>();

	private readonly List<MapCollectionItemCellData> m_collectionItems = new List<MapCollectionItemCellData>();

	private MapStore m_mapStore;

	private PageBigMap m_parentCs;

	private int m_sceneId;

	private int m_currentTabIdValue;

	private int m_collectionId;

	private int m_jumpTabId;

	private int m_jumpTarget;

	private bool m_hasJumpParams;

	private bool m_isInitialized;

	private bool m_optionsNeedApply;

	private bool m_isTracing;

	private bool m_suppressTabSelection;

	private int m_lastInfoItemType;

	private int m_lastInfoItemId;

	private int m_lastSelectedIndex = -1;

	private const string GAMEPAD_NAV_AREA_LIST = "Default";

	private const int GAMEPAD_FOCUS_MAX_RETRY = 100;

	private int m_pendingFocusCellIndex = -1;

	private int m_gamepadFocusRetryCount;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listMapCollection = bind.GetComponent<LGridView>("list_mapCollection");
		m_scrollListMapCollection = new LGridViewBinderModuleWrap<CellMapCollectionItem>("scrollList_mapCollection", bind, this);
		m_tabList = new LListBinderModuleWrap<CellTutorialTab>("tabList", bind, this);
		m_onSelectTab = new LTabGroupBinderWrap<UnityAction<int>>("onSelectTab", bind);
		m_onClickTrace = new LButtonBinderWrap<UnityAction>("onClick_trace", bind);
		m_moduleBagTip = new UIBindingBinderWrap<Lens.Gameplay.UI.ModuleBagTip>("module_bagTip", bind, this);
		m_goBagTip = new GameObjectBinderWrapBool("go_bagTip", bind);
		m_showMapCollectionTraceTip = new GameObjectBinderWrapBool("show_mapCollectionTraceTip", bind);
		m_traceTxt = new LTextMeshProUGUIBinderWrap<string>("trace_txt", bind);
		m_onClickCancelMapCollectionTrace = new LButtonBinderWrap<UnityAction>("onClick_cancelMapCollectionTrace", bind);
		m_traceBtnTxt = new LTextMeshProUGUIBinderWrap<string>("traceBtn_txt", bind);
		m_onClickBack = new LButtonBinderWrap<UnityAction>("onClick_back", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_currentTabId = new LTabGroupBinderWrapInt("currentTabId", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_scrollListMapCollection.Dispose();
		m_tabList.Dispose();
		m_moduleBagTip.Dispose();
	}

	public override void Created()
	{
		m_mapStore = StoreManager.GetStore<MapStore>();
		m_scrollListMapCollection.SetOnAddAction(OnAddCollectionItem);
		m_tabList.SetOnAddAction(OnAddTabItem);
		m_onSelectTab.Add = OnSelectTab;
		m_onClickTrace.Add = OnClickTrace;
		m_onClickCancelMapCollectionTrace.Add = OnClickCancelMapCollectionTrace;
		m_onClickBack.Add = OnClickClosePage;
		m_onClickClose.Add = OnClickClosePage;
		ResetPageState();
	}

	public override void SetOptions(UIOptions openOptions)
	{
		base.SetOptions(openOptions);
		m_optionsNeedApply = true;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		ResetPageState();
		InitializePage();
	}

	public override void RefreshPagePanel()
	{
		if (m_optionsNeedApply && m_isInitialized)
		{
			ResetPageState();
			InitializePage();
		}
	}

	private void InitializePage()
	{
		ApplyOptions(options);
		InitMenu();
		int num = m_mapStore?.GetCurTraceCollectionId() ?? 0;
		m_currentTabIdValue = ResolveInitialTabId(num);
		m_suppressTabSelection = true;
		m_currentTabId.Value = m_currentTabIdValue;
		m_suppressTabSelection = false;
		m_tabList.Count = m_tabItems.Count;
		RefreshVisibleTabCells();
		InitListDataByType(m_currentTabIdValue, num);
		m_hasJumpParams = false;
		if (num > 0)
		{
			SetMapCollectionTraceTip(isShowTip: true);
		}
		m_parentCs.SetIsCollectionShown(isShown: true);
		m_isInitialized = true;
		m_optionsNeedApply = false;
	}

	public override void OnClose()
	{
		MapCollectionTraceFlow.CancelSourceQuery(name);
		m_parentCs.SetIsCollectionShown(isShown: false);
		ResetPageState();
		base.OnClose();
	}

	private void ApplyOptions(UIOptions openOptions)
	{
		m_sceneId = AzurWorld.Instance.CurWorldId;
		m_parentCs = UIManager.GetPage<PageBigMap>("pageBigMap");
		m_jumpTabId = 0;
		m_jumpTarget = 0;
		m_hasJumpParams = false;
		if (openOptions is PageMapCollectionOptions pageMapCollectionOptions)
		{
			if (pageMapCollectionOptions.sceneId > 0)
			{
				m_sceneId = pageMapCollectionOptions.sceneId;
			}
			m_parentCs = pageMapCollectionOptions.parentCs ?? m_parentCs;
			m_jumpTabId = pageMapCollectionOptions.jumpTabId;
			m_jumpTarget = pageMapCollectionOptions.jumpTarget;
			m_hasJumpParams = m_jumpTabId > 0 || m_jumpTarget > 0;
		}
		else
		{
			if (!(openOptions is LuaUIOptions { table: not null } luaUIOptions))
			{
				return;
			}
			if (luaUIOptions.table.ContainsKey("sceneId"))
			{
				m_sceneId = luaUIOptions.Get<int>("sceneId");
			}
			if (luaUIOptions.table.ContainsKey("parentCs"))
			{
				m_parentCs = luaUIOptions.Get<PageBigMap>("parentCs") ?? m_parentCs;
			}
			if (!luaUIOptions.table.ContainsKey("jumpParams"))
			{
				return;
			}
			using LuaTable luaTable = luaUIOptions.Get<LuaTable>("jumpParams");
			if (luaTable != null)
			{
				m_hasJumpParams = luaTable.Length > 0 || luaTable.ContainsKey(1) || luaTable.ContainsKey(2);
				if (luaTable.ContainsKey(1))
				{
					m_jumpTabId = Convert.ToInt32(luaTable.Get<object>(1));
				}
				if (luaTable.ContainsKey(2))
				{
					m_jumpTarget = Convert.ToInt32(luaTable.Get<object>(2));
				}
			}
		}
	}

	private void ResetPageState()
	{
		m_tabItems.Clear();
		m_collectionItems.Clear();
		m_parentCs = null;
		m_sceneId = 0;
		m_currentTabIdValue = 0;
		m_collectionId = 0;
		m_jumpTabId = 0;
		m_jumpTarget = 0;
		m_hasJumpParams = false;
		m_isInitialized = false;
		m_optionsNeedApply = false;
		m_isTracing = false;
		m_pendingFocusCellIndex = -1;
		m_gamepadFocusRetryCount = 0;
		m_suppressTabSelection = false;
		m_lastInfoItemType = 0;
		m_lastInfoItemId = 0;
		m_lastSelectedIndex = -1;
		m_goBagTip.Value = false;
		m_showMapCollectionTraceTip.Value = false;
		m_traceTxt.Value = string.Empty;
		m_traceBtnTxt.Value = TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04");
		m_currentTabId.Value = 0;
		m_scrollListMapCollection.Count = 0;
		m_tabList.Count = 0;
	}

	private void InitMenu()
	{
		m_tabItems.Clear();
		foreach (KeyValuePair<int, TDWorldCollectingType> item in TDBaseTable<TDWorldCollectingTypeTable, TDWorldCollectingType, int>.GetInstance())
		{
			TDWorldCollectingType value = item.Value;
			if (value.show == 1)
			{
				m_tabItems.Add(new PageMapCollectionTabData
				{
					id = value.id,
					order = value.id,
					tabId = value.id,
					txtName = value.name.value,
					txtNameEn = "WORLDCOLLECTTYPE",
					imgIcon = GetTabIcon(value),
					activeLine = true
				});
			}
		}
		m_tabItems.Sort((PageMapCollectionTabData a, PageMapCollectionTabData b) => a.order.CompareTo(b.order));
		if (m_tabItems.Count > 0)
		{
			m_tabItems.get_Item(m_tabItems.Count - 1).activeLine = false;
		}
	}

	private int ResolveInitialTabId(int tracedCollectionId)
	{
		if (TryGetValidJumpTarget(out var targetTpl))
		{
			return targetTpl.type;
		}
		if (tracedCollectionId > 0)
		{
			TDWorldCollecting data = TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetData(tracedCollectionId);
			if (data.rowOffset != 0 && ContainsTabId(data.type))
			{
				return data.type;
			}
		}
		if (m_jumpTabId > 0 && ContainsTabId(m_jumpTabId))
		{
			return m_jumpTabId;
		}
		if (m_tabItems.Count <= 0)
		{
			return 1;
		}
		return m_tabItems.get_Item(0).tabId;
	}

	private bool ContainsTabId(int tabId)
	{
		for (int i = 0; i < m_tabItems.Count; i++)
		{
			if (m_tabItems.get_Item(i).tabId == tabId)
			{
				return true;
			}
		}
		return false;
	}

	private string GetTabIcon(TDWorldCollectingType tpl)
	{
		if (!s_tabIconPathList.TryGetValue(tpl.id, out var value))
		{
			return tpl.icon;
		}
		return value;
	}

	private void InitListDataByType(int tabId, int presetSelectCollectionId = 0)
	{
		m_collectionItems.Clear();
		foreach (KeyValuePair<int, TDWorldCollecting> item in TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetInstance())
		{
			TDWorldCollecting value = item.Value;
			if (value.type == tabId)
			{
				ItemManager.ItemConfigData itemConfigData = AzurWorld.ItemMgr?.getItemConfig(value.itemType, value.itemId);
				m_collectionItems.Add(new MapCollectionItemCellData
				{
					itemId = value.itemId,
					itemType = value.itemType,
					quality = (itemConfigData?.quality ?? 0),
					collectionId = value.id,
					toggleUnlock = true
				});
			}
		}
		m_collectionItems.Sort((MapCollectionItemCellData a, MapCollectionItemCellData b) =>
		{
			if (a.toggleUnlock == b.toggleUnlock)
			{
				if (a.quality == b.quality)
				{
					return a.itemId.CompareTo(b.itemId);
				}
				return b.quality.CompareTo(a.quality);
			}
			return (!a.toggleUnlock) ? 1 : (-1);
		});
		MapCollectionItemCellData mapCollectionItemCellData = ResolveSelectData(presetSelectCollectionId);
		ApplyCollectionItemStates(mapCollectionItemCellData);
		m_lastSelectedIndex = ((mapCollectionItemCellData != null) ? FindCollectionIndex(mapCollectionItemCellData.collectionId) : (-1));
		ReloadCollectionListFromTop();
		if (m_collectionItems.Count <= 0)
		{
			m_pendingFocusCellIndex = -1;
			RefreshCollectionInfoFor(null);
			return;
		}
		if (m_hasJumpParams && m_jumpTarget > 0)
		{
			int num = FindCollectionIndex(m_jumpTarget);
			if (num >= 0)
			{
				m_listMapCollection?.FocusItemIndex(num);
				TryGamepadFocusJumpTarget(num);
			}
		}
		else if (m_hasJumpParams)
		{
			m_pendingFocusCellIndex = -1;
		}
		else if (presetSelectCollectionId <= 0)
		{
			m_listMapCollection?.FocusItemIndex();
			TryGamepadFocusJumpTarget(0);
		}
		RefreshCollectionInfoFor(mapCollectionItemCellData);
	}

	private MapCollectionItemCellData ResolveSelectData(int presetSelectCollectionId)
	{
		if (TryGetValidJumpTarget(out var _))
		{
			int num = FindCollectionIndex(m_jumpTarget);
			if (num >= 0)
			{
				return m_collectionItems.get_Item(num);
			}
		}
		if (presetSelectCollectionId > 0)
		{
			int num2 = FindCollectionIndex(presetSelectCollectionId);
			if (num2 >= 0)
			{
				return m_collectionItems.get_Item(num2);
			}
		}
		if (m_hasJumpParams)
		{
			if (m_jumpTarget > 0)
			{
				int num3 = FindCollectionIndex(m_jumpTarget);
				if (num3 < 0)
				{
					return null;
				}
				return m_collectionItems.get_Item(num3);
			}
			return null;
		}
		if (m_collectionItems.Count <= 0)
		{
			return null;
		}
		return m_collectionItems.get_Item(0);
	}

	private bool TryGetValidJumpTarget(out TDWorldCollecting targetTpl)
	{
		targetTpl = default;
		if (!m_hasJumpParams || m_jumpTarget <= 0)
		{
			return false;
		}
		targetTpl = TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetData(m_jumpTarget);
		if (targetTpl.rowOffset != 0)
		{
			return ContainsTabId(targetTpl.type);
		}
		return false;
	}

	private void TryGamepadFocusJumpTarget(int targetIndex)
	{
		if (InputManager.IsEnableGamePad && targetIndex >= 0)
		{
			m_pendingFocusCellIndex = targetIndex;
			m_gamepadFocusRetryCount = 0;
			GamepadFocusJumpTargetInternal();
		}
	}

	private void GamepadFocusJumpTargetInternal()
	{
		if (m_pendingFocusCellIndex < 0)
		{
			return;
		}
		EUIStatus pageStatus = UIManager.GetPageStatus(name);
		if (pageStatus == EUIStatus.None || pageStatus == EUIStatus.Closed || pageStatus == EUIStatus.Hide || pageStatus == EUIStatus.ReqClose)
		{
			m_pendingFocusCellIndex = -1;
			return;
		}
		if (TrySelectCellInNavArea(m_pendingFocusCellIndex))
		{
			m_pendingFocusCellIndex = -1;
			return;
		}
		if (++m_gamepadFocusRetryCount > 100)
		{
			m_pendingFocusCellIndex = -1;
			return;
		}
		TimerMgr.instance.Once((float _) =>
		{
			GamepadFocusJumpTargetInternal();
		}, 0.1f);
	}

	private bool TrySelectCellInNavArea(int targetIndex)
	{
		if (navigationBinding == null || m_listMapCollection == null)
		{
			return false;
		}
		if (navigationBinding.currentAreaName != "Default")
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "Default", isReplace: true);
			if (navigationBinding.currentAreaName != "Default")
			{
				return false;
			}
		}
		UINavigationBinding.NavigationArea navigationArea = navigationBinding.FindAreaByName("Default");
		if (navigationArea?.bindingConfigs == null)
		{
			return false;
		}
		GameObject gameObject = null;
		foreach (LTableViewCell usingCell in m_listMapCollection.usingCells)
		{
			if (usingCell != null && usingCell.id == targetIndex)
			{
				gameObject = usingCell.gameObject;
				break;
			}
		}
		if (gameObject == null)
		{
			return false;
		}
		for (int i = 0; i < navigationArea.bindingConfigs.Length; i++)
		{
			List<Selectable> cachedSelectables = navigationArea.bindingConfigs[i].cachedSelectables;
			if (cachedSelectables == null)
			{
				continue;
			}
			for (int j = 0; j < cachedSelectables.Count; j++)
			{
				Selectable selectable = cachedSelectables.get_Item(j);
				if (!(selectable == null) && selectable.transform.IsChildOf(gameObject.transform) && selectable.isActiveAndEnabled && selectable.interactable && selectable.navigation.mode != Navigation.Mode.None)
				{
					navigationBinding.SetSelectedIndex(i, j);
					GameObject gameObject2 = EventSystem.current?.currentSelectedGameObject;
					if (gameObject2 != null)
					{
						return gameObject2.transform.IsChildOf(gameObject.transform);
					}
					return false;
				}
			}
		}
		return false;
	}

	private void ApplyCollectionItemStates(MapCollectionItemCellData selectData)
	{
		m_goBagTip.Value = false;
		int num = m_mapStore?.GetCurTraceCollectionId() ?? 0;
		int num2 = selectData?.collectionId ?? 0;
		if (m_collectionId != num2)
		{
			MapCollectionTraceFlow.CancelSourceQuery(name);
		}
		m_collectionId = num2;
		for (int i = 0; i < m_collectionItems.Count; i++)
		{
			MapCollectionItemCellData mapCollectionItemCellData = m_collectionItems.get_Item(i);
			bool flag = (mapCollectionItemCellData.select = num2 > 0 && mapCollectionItemCellData.collectionId == num2);
			mapCollectionItemCellData.goSelectUnlock = flag && mapCollectionItemCellData.toggleUnlock;
			mapCollectionItemCellData.activeIconHasTrack = num > 0 && mapCollectionItemCellData.collectionId == num;
			mapCollectionItemCellData.activeIconJourneyTarget = m_jumpTarget > 0 && mapCollectionItemCellData.collectionId == m_jumpTarget;
			if (flag && mapCollectionItemCellData.toggleUnlock)
			{
				m_goBagTip.Value = true;
			}
		}
	}

	private void ReloadCollectionListFromTop()
	{
		m_listMapCollection.totalCount = m_collectionItems.Count;
		m_listMapCollection.ReloadData(0, fillViewRect: true, refreshImmediately: true);
	}

	private int FindCollectionIndex(int collectionId)
	{
		for (int i = 0; i < m_collectionItems.Count; i++)
		{
			if (m_collectionItems.get_Item(i).collectionId == collectionId)
			{
				return i;
			}
		}
		return -1;
	}

	private void RefreshMapCollection(MapCollectionItemCellData selectData)
	{
		int lastSelectedIndex = m_lastSelectedIndex;
		ApplyCollectionItemStates(selectData);
		int num = ((selectData != null) ? FindCollectionIndex(selectData.collectionId) : (-1));
		RefreshCollectionCellAt(lastSelectedIndex);
		if (num != lastSelectedIndex)
		{
			RefreshCollectionCellAt(num);
		}
		m_lastSelectedIndex = num;
		RefreshCollectionInfoFor(selectData);
	}

	private void RefreshCollectionInfoFor(MapCollectionItemCellData selectData)
	{
		RefreshCollectionInfo(selectData);
		RefreshTraceButtonState(selectData?.collectionId ?? 0);
	}

	private void RefreshCollectionInfo(MapCollectionItemCellData data)
	{
		if (data != null && (m_lastInfoItemType != data.itemType || m_lastInfoItemId != data.itemId))
		{
			LuaTable luaTable = m_moduleBagTip.Value?.scriptObject;
			if (luaTable != null)
			{
				m_lastInfoItemType = data.itemType;
				m_lastInfoItemId = data.itemId;
				luaTable.DoAction("reset");
				luaTable.DoAction("setData", data.itemType, data.itemId);
				luaTable.DoAction("setMapCollectionShow", t1: false);
			}
		}
	}

	private void RefreshTraceButtonState(int collectionId)
	{
		int num = m_mapStore?.GetCurTraceCollectionId() ?? 0;
		m_isTracing = collectionId > 0 && collectionId == num;
		m_traceBtnTxt.Value = TDWordsTable.GetValue(m_isTracing ? "ui_moduleMapCollectionInfo_05" : "ui_moduleMapCollectionInfo_04");
	}

	private void SetMapCollectionTraceTip(bool isShowTip)
	{
		if (TryGetTraceDisplayName(out var traceName))
		{
			if (isShowTip)
			{
				m_showMapCollectionTraceTip.Value = true;
				m_traceTxt.Value = TDWordsTable.Get("ui_world_collecting", traceName) + "..";
				return;
			}
			m_showMapCollectionTraceTip.Value = false;
			MapCollectionTraceFlow.CancelSourceQuery(name);
			ShowFlyMsg(string.Format(TDWordsTable.GetValue("ui_world_collect_cance_track_tips"), traceName));
			m_mapStore?.SetMapCollectionTrace();
			InitListDataByType(m_currentTabIdValue);
			m_mapStore?.DisposeCollectionTrace();
		}
	}

	private bool TryGetTraceDisplayName(out string traceName)
	{
		traceName = string.Empty;
		int num = m_mapStore?.GetCurTraceCollectionId() ?? 0;
		if (num <= 0)
		{
			return false;
		}
		TDWorldCollecting data = TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>.GetData(num);
		if (data.rowOffset == 0)
		{
			return false;
		}
		traceName = (AzurWorld.ItemMgr?.getItemConfig(data.itemType, data.itemId))?.name ?? data.name.value ?? string.Empty;
		return !string.IsNullOrEmpty(traceName);
	}

	private void OnSelectTab(int tabId)
	{
		if (tabId > 0)
		{
			m_currentTabIdValue = tabId;
			if (!m_suppressTabSelection)
			{
				RefreshVisibleTabCells();
				InitListDataByType(tabId);
			}
		}
	}

	private void OnClickTrace()
	{
		if (m_collectionId > 0)
		{
			if (m_isTracing)
			{
				SetMapCollectionTraceTip(isShowTip: false);
			}
			else
			{
				MapCollectionTraceFlow.Request(m_collectionId, m_sceneId, m_parentCs, name);
			}
		}
	}

	private void OnClickCancelMapCollectionTrace()
	{
		if (TryGetTraceDisplayName(out var traceName))
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtTitle = TDWordsTable.GetValue("residual_code_pagemapcollection_01");
			pageCommonTipParams.txtContent = TDWordsTable.Get("ui_world_collect_cance_track", traceName);
			pageCommonTipParams.confirmCallback = () =>
			{
				SetMapCollectionTraceTip(isShowTip: false);
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
	}

	private void OnClickClosePage()
	{
		UIManager.Close(name);
	}

	private void OnAddCollectionItem(GameObject go, int index, bool isAnim, CellMapCollectionItem cell)
	{
		if (cell != null && index >= 0 && index < m_collectionItems.Count)
		{
			cell.SetDataContent(m_collectionItems.get_Item(index), OnClickCollectionUnlock, index);
		}
	}

	private void OnClickCollectionUnlock(MapCollectionItemCellData data)
	{
		RefreshMapCollection(data);
	}

	private void OnAddTabItem(GameObject go, int index, bool isAnim, CellTutorialTab cell)
	{
		if (cell != null && index >= 0 && index < m_tabItems.Count)
		{
			RefreshLuaTabCell(cell, m_tabItems.get_Item(index));
		}
	}

	private void RefreshCollectionCellAt(int index)
	{
		if (index < 0 || index >= m_collectionItems.Count || m_listMapCollection == null)
		{
			return;
		}
		Dictionary<GameObject, CellMapCollectionItem> cells = m_scrollListMapCollection.GetCells();
		if (cells == null)
		{
			return;
		}
		IReadOnlyList<LTableViewCell> usingCells = m_listMapCollection.usingCells;
		for (int i = 0; i < usingCells.Count; i++)
		{
			LTableViewCell lTableViewCell = usingCells.get_Item(i);
			if (!(lTableViewCell == null) && lTableViewCell.id == index)
			{
				if (cells.TryGetValue(lTableViewCell.gameObject, out var value))
				{
					value.SetDynamicState(m_collectionItems.get_Item(index), OnClickCollectionUnlock);
				}
				break;
			}
		}
	}

	private void RefreshVisibleTabCells()
	{
		if (m_tabList.ModuleTable == null)
		{
			return;
		}
		for (int i = 0; i < m_tabItems.Count; i++)
		{
			if (m_tabList.ModuleTable.TryGetCell(i, out var cell))
			{
				RefreshLuaTabCell(cell, m_tabItems.get_Item(i));
			}
		}
	}

	private void RefreshLuaTabCell(CellTutorialTab cell, PageMapCollectionTabData data)
	{
		LuaTable scriptObject = cell.scriptObject;
		if (scriptObject != null)
		{
			LuaTable luaTable = scriptObject.Get<LuaTable>("bind");
			if (luaTable != null)
			{
				luaTable.Set("id", data.id);
				luaTable.Set("txt_name", data.txtName ?? string.Empty);
				luaTable.Set("txt_nameEn", data.txtNameEn ?? string.Empty);
				luaTable.Set("img_icon", data.imgIcon ?? string.Empty);
				luaTable.Set("active_line", data.activeLine);
				scriptObject.DoAction("refresh");
				scriptObject.DoAction("refreshSelect", data.tabId == m_currentTabIdValue, LuaCallMode.Self);
			}
		}
	}

	private static void ShowFlyMsg(string msg)
	{
		if (!string.IsNullOrEmpty(msg))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(msg);
		}
	}
}
