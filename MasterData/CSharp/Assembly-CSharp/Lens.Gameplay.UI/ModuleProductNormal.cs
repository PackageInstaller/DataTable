using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Product;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleProductNormal : UIModule
{
	public enum ESourceOfPlayModuleProductAnimation
	{
		None,
		OnClickTab,
		OnClickItem
	}

	private class TraceTaskInfo
	{
		public readonly List<int> TraceTaskIds = new List<int>();

		public readonly Dictionary<int, List<int>> TraceFormulaIdList = new Dictionary<int, List<int>>();

		public void Clear()
		{
			TraceTaskIds.Clear();
			TraceFormulaIdList.Clear();
		}
	}

	protected const string ACTIVE_TAB = "active_tab";

	protected const string FORMULA_LIST_NORMAL = "formulaList_normal";

	protected const string ACTIVE_FORMULA_LIST_NORMAL = "active_formulaList_normal";

	protected const string FORMULA_LIST_EGG = "formulaList_egg";

	protected const string ACTIVE_FORMULA_LIST_EGG = "active_formulaList_egg";

	protected const string FORMULA_LIST_CARD = "formulaList_card";

	protected const string ACTIVE_FORMULA_LIST_CARD = "active_formulaList_card";

	protected const string ACTIVE_SMELTING = "active_smelting";

	protected const string ACTIVE_FOCUS_RECT = "active_focusRect";

	protected const string ON_CLICK_SMELTING = "onClick_smelting";

	protected GameObjectBinderWrapBool m_activeTab;

	protected LGridViewBinderModuleWrap<CellProduceTarget> m_formulaListNormal;

	protected GameObjectBinderWrapBool m_activeFormulaListNormal;

	protected LGridViewBinderModuleWrap<CellProductPetEggItem> m_formulaListEgg;

	protected GameObjectBinderWrapBool m_activeFormulaListEgg;

	protected LGridViewBinderModuleWrap<CellProduceTarget_Card> m_formulaListCard;

	protected GameObjectBinderWrapBool m_activeFormulaListCard;

	protected GameObjectBinderWrapBool m_activeSmelting;

	protected GameObjectBinderWrapBool m_activeFocusRect;

	protected LButtonBinderWrap<UnityAction> m_onClickSmelting;

	protected const string PRODUCE_TARGET_LIST_EGG = "produceTargetList_Egg";

	protected const string PRODUCE_TARGET_LIST_CARD = "produceTargetList_card";

	protected const string PRODUCE_TARGET_LIST_NORMAL = "produceTargetList_normal";

	protected const string MODULE_COMMON_TAB = "module_commonTab";

	protected LGridView m_produceTargetListEgg;

	protected LGridView m_produceTargetListCard;

	protected LGridView m_produceTargetListNormal;

	protected RectTransform m_moduleCommonTab;

	private const int COLUMN_NUM = 5;

	private const int COLUMN_NUM_CARD = 2;

	private const int MIN_LINE_NUM = 5;

	private const int TAB_LINGZI_ALL = 7001;

	private ModuleProductTabList m_tabList;

	private uint m_buildingGuid;

	private HomeBuildData m_buildData;

	private TDHomeBuildingProduction m_homeBuildingProduction;

	private int m_buildingType;

	private int m_objId;

	private int m_selectedId;

	private uint m_selectedEggGuid;

	private int m_lastSelectedId;

	private bool m_isJump;

	private bool m_isJourneyJump;

	private int m_currTabId;

	private List<int> m_tabs;

	private bool m_bOwnRecent;

	private int m_listType;

	private int m_targetFoodId;

	private bool m_playCellRefreshAnim;

	private List<ProductConfigData> m_normalDataList = new List<ProductConfigData>();

	private List<ProductConfigData> m_cardDataList = new List<ProductConfigData>();

	private List<PetEggData> m_petEggList = new List<PetEggData>();

	private List<ProductConfigData> m_focusList;

	private int m_bagOrAttrDebounceTimerId;

	private const float REFRESH_MIN_INTERVAL = 0.5f;

	private float m_lastRefreshTime;

	private int m_refreshThrottleTimerId;

	private bool m_refreshThrottlePending;

	private readonly ProductConfigData m_emptyPadding = new ProductConfigData();

	private TraceTaskInfo m_traceInfo = new TraceTaskInfo();

	public Action<int, bool, ESourceOfPlayModuleProductAnimation> OnSelectIdCallback;

	private bool m_needFocusTraceTaskOnRefresh;

	private int m_lastTraceSelectedIndex = -1;

	private LGridView m_pendingGamepadFocusGrid;

	private RefreshCellsFinish m_pendingGamepadFocusHandler;

	private int m_pendingGamepadFocusIndex = -1;

	private LGridView m_gamepadFocusRestoreGrid;

	private int m_gamepadFocusRestoreIndex = -1;

	private int m_gamepadFocusRestoreTimerId;

	private int m_gamepadFocusRestoreRetry;

	private const int GamepadFocusRestoreMaxRetries = 20;

	private UINavigationBinding.NavigationBindingConfig m_suppressedDefaultSelectionConfig;

	private bool m_suppressedDefaultSelectionValue;

	private HomeStoreModule_Product m_productModule => StoreManager.GetStore<HomeStore>().ProductModule;

	public int ListType => m_listType;

	public override void BindComponent()
	{
		base.BindComponent();
		m_produceTargetListEgg = bind.GetComponent<LGridView>("produceTargetList_Egg");
		m_produceTargetListCard = bind.GetComponent<LGridView>("produceTargetList_card");
		m_produceTargetListNormal = bind.GetComponent<LGridView>("produceTargetList_normal");
		m_moduleCommonTab = bind.GetComponent<RectTransform>("module_commonTab");
		m_activeTab = new GameObjectBinderWrapBool("active_tab", bind);
		m_formulaListNormal = new LGridViewBinderModuleWrap<CellProduceTarget>("formulaList_normal", bind, this);
		m_activeFormulaListNormal = new GameObjectBinderWrapBool("active_formulaList_normal", bind);
		m_formulaListEgg = new LGridViewBinderModuleWrap<CellProductPetEggItem>("formulaList_egg", bind, this);
		m_activeFormulaListEgg = new GameObjectBinderWrapBool("active_formulaList_egg", bind);
		m_formulaListCard = new LGridViewBinderModuleWrap<CellProduceTarget_Card>("formulaList_card", bind, this);
		m_activeFormulaListCard = new GameObjectBinderWrapBool("active_formulaList_card", bind);
		m_activeSmelting = new GameObjectBinderWrapBool("active_smelting", bind);
		m_activeFocusRect = new GameObjectBinderWrapBool("active_focusRect", bind);
		m_onClickSmelting = new LButtonBinderWrap<UnityAction>("onClick_smelting", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_formulaListNormal.Dispose();
		m_formulaListEgg.Dispose();
		m_formulaListCard.Dispose();
	}

	public override void Created()
	{
		m_tabList = AddModule<ModuleProductTabList, GameObject>(this, m_moduleCommonTab.gameObject);
		m_formulaListNormal.SetOnAddAction(OnNormalCellAdd);
		m_formulaListCard.SetOnAddAction(OnCardCellAdd);
		m_formulaListEgg.SetOnAddAction(OnEggCellAdd);
		m_produceTargetListNormal.cellOnRefreshDelegate = OnNormalCellRefresh;
		m_produceTargetListCard.cellOnRefreshDelegate = OnCardCellRefresh;
		m_onClickSmelting.Add = OnClickSmelting;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
	}

	public override void OnClose()
	{
		ClearPendingGamepadFocus();
		StopDebounceTimer();
		StopThrottleTimer();
		UnregisterEvents();
		m_onClickSmelting.Remove = OnClickSmelting;
		m_normalDataList.Clear();
		m_cardDataList.Clear();
		m_petEggList.Clear();
		base.OnClose();
	}

	private void OnClickSmelting()
	{
		UIManager.Open("pageAccessorySmelting");
	}

	private void OnTabCallback(int tabId)
	{
		m_selectedId = 0;
		SetTabId(tabId);
		LGridView currentProductList = GetCurrentProductList();
		currentProductList.StopMovement();
		currentProductList.contentAnchoredPosition = Vector2.zero;
		ESourceOfPlayModuleProductAnimation sourceAnimationType = ((!m_isJump) ? ESourceOfPlayModuleProductAnimation.OnClickTab : ESourceOfPlayModuleProductAnimation.None);
		RefreshList(sourceAnimationType, playCellRefreshAnim: true, selectFirstWhenEmpty: true);
	}

	private void OnNormalCellAdd(GameObject go, int index, bool isReload, CellProduceTarget cell)
	{
		if (m_normalDataList != null && index < m_normalDataList.Count)
		{
			cell.SetData(m_normalDataList.get_Item(index), m_playCellRefreshAnim);
			int num = FindTraceTaskIdByData(m_normalDataList.get_Item(index));
			if (num != 0)
			{
				cell.RefreshTraceTaskNode(num);
			}
			else
			{
				cell.HideTraceTaskNode();
			}
			cell.OnClickSelectId = (int id, bool isFood) =>
			{
				OnSelectTarget(id, ESourceOfPlayModuleProductAnimation.OnClickItem);
			};
			cell.OnChildDirtyCallback = OnChildDirty;
			cell.SetSelected(m_selectedId != 0 && cell.GetId() == m_selectedId);
			if (m_isJourneyJump && m_lastSelectedId != 0)
			{
				cell.RefreshJourneyTarget(m_lastSelectedId);
			}
		}
	}

	private void OnCardCellAdd(GameObject go, int index, bool isReload, CellProduceTarget_Card cell)
	{
		if (m_cardDataList != null && index < m_cardDataList.Count)
		{
			cell.SetData(m_cardDataList.get_Item(index), m_playCellRefreshAnim);
			int num = FindTraceTaskIdByData(m_cardDataList.get_Item(index));
			if (num != 0)
			{
				cell.RefreshTraceTaskNode(num);
			}
			else
			{
				cell.HideTraceTaskNode();
			}
			cell.OnClickSelectId = (int id, bool isFood) =>
			{
				OnSelectTarget(id, ESourceOfPlayModuleProductAnimation.OnClickItem);
			};
			cell.OnChildDirtyCallback = OnChildDirty;
			cell.SetSelected(m_selectedId != 0 && cell.GetId() == m_selectedId);
			if (m_isJourneyJump && m_lastSelectedId != 0)
			{
				cell.RefreshJourneyTarget(m_lastSelectedId);
			}
		}
	}

	private void OnEggCellAdd(GameObject go, int index, bool isReload, CellProductPetEggItem cell)
	{
		cell.OnClickSelectId = (uint guid) =>
		{
			OnSelectEgg(guid, ESourceOfPlayModuleProductAnimation.OnClickItem);
		};
		if (m_petEggList != null && index < m_petEggList.Count)
		{
			cell.RefreshView(m_petEggList.get_Item(index).guid, m_buildingGuid);
		}
		else
		{
			cell.RefreshView(0u, m_buildingGuid);
		}
		cell.SetSelect(m_selectedEggGuid != 0 && cell.GetGuid() == m_selectedEggGuid);
	}

	private void OnNormalCellRefresh(LTableViewCell obj)
	{
		int id = obj.id;
		if (m_normalDataList != null && id < m_normalDataList.Count && m_formulaListNormal.ModuleTable.TryGetCell(id, out var cell))
		{
			OnNormalCellAdd(obj.gameObject, id, isReload: false, cell);
		}
	}

	private void OnCardCellRefresh(LTableViewCell obj)
	{
		int id = obj.id;
		if (m_cardDataList != null && id < m_cardDataList.Count && m_formulaListCard.ModuleTable.TryGetCell(id, out var cell))
		{
			OnCardCellAdd(obj.gameObject, id, isReload: false, cell);
		}
	}

	private void RegisterEvents()
	{
		LuaShitManager.L_HomeStore.DoStoreListenCallFunc("syncRefreshWishLists", OnSyncRefreshWishLists);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeProductStartCb, OnProductStartCb);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeProductMaxLimitFormulaRefresh, OnRefreshMaxLimitProductFormulaInfo);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.RefreshUITask, OnRefreshUITask);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeProductSync, OnHomeProductSyncEvent);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, OnBagOrAttrChangeEvent);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
	}

	private void UnregisterEvents()
	{
		LuaShitManager.L_HomeStore.DoStoreUnListenCallFunc("syncRefreshWishLists", OnSyncRefreshWishLists);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeProductStartCb, OnProductStartCb);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeProductMaxLimitFormulaRefresh, OnRefreshMaxLimitProductFormulaInfo);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.RefreshUITask, OnRefreshUITask);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeProductSync, OnHomeProductSyncEvent);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, OnBagOrAttrChangeEvent);
	}

	private void OnRefreshUITask(ETaskEvent eventType, VarList varList)
	{
		RefreshTraceTaskNode();
	}

	private void OnHomeProductSyncEvent(EHomeStoreEvent eventType, VarList varList)
	{
		if (m_tabs != null && m_tabs.Contains(207))
		{
			RequestRefreshList();
		}
	}

	private void OnBagOrAttrChangeEvent(EBagEvent eventType, VarList varList)
	{
		HandleBagOrAttrChange();
	}

	private void OnPlayerAttributesChanged(EPlayerEvent id, VarList args)
	{
		HandleBagOrAttrChange();
	}

	private void HandleBagOrAttrChange()
	{
		if (m_buildingGuid != 0)
		{
			StopDebounceTimer();
			m_bagOrAttrDebounceTimerId = TimerMgr.instance.Once(CheckGrayStateDirty, 0.5f);
		}
	}

	private void StopDebounceTimer()
	{
		if (m_bagOrAttrDebounceTimerId != 0)
		{
			TimerMgr.instance.Stop(m_bagOrAttrDebounceTimerId);
			m_bagOrAttrDebounceTimerId = 0;
		}
	}

	private void OnSyncRefreshWishLists()
	{
		RequestRefreshList();
	}

	private void OnHomeBuildSync(EHomeStoreEvent eventType, VarList varList)
	{
		List<uint> list = varList.GetObject(0) as List<uint>;
		if (m_buildingGuid != 0 && list != null && list.IndexOf(m_buildingGuid) != -1)
		{
			RequestRefreshList();
		}
	}

	private void OnProductStartCb(EHomeStoreEvent eventType, VarList varList)
	{
		RequestRefreshList();
	}

	private void OnRefreshMaxLimitProductFormulaInfo(EHomeStoreEvent eventType, VarList varList)
	{
		RequestRefreshList();
	}

	public void RefreshSmeltingActive(uint guid)
	{
		m_buildData = StoreManager.GetStore<HomeStore>().GetBuildData(guid);
		if (m_buildData != null)
		{
			int buildId = (int)m_buildData.buildId;
			m_homeBuildingProduction = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData(buildId);
			int groupId = m_homeBuildingProduction.groupId;
			m_activeSmelting.Value = groupId == 4 || groupId == 17 || groupId == 25;
		}
	}

	public void InitModule(uint guid, int selectId = 0, bool isJump = false, bool isJourneyJump = false, bool preserveSelection = false)
	{
		if (guid == 0)
		{
			return;
		}
		preserveSelection = preserveSelection && m_buildingGuid == guid && m_buildData != null;
		m_buildingGuid = guid;
		m_buildData = StoreManager.GetStore<HomeStore>().GetBuildData(guid);
		if (m_buildData == null)
		{
			return;
		}
		int buildId = (int)m_buildData.buildId;
		m_homeBuildingProduction = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData(buildId);
		m_buildingType = HomeUtil.GetBuildingType(guid);
		m_lastSelectedId = selectId;
		m_isJump = !preserveSelection & isJump;
		m_isJourneyJump = isJourneyJump;
		if (m_isJump && InputManager.IsEnableGamePad && navigationBinding != null)
		{
			navigationBinding.SetSkipAutoSubmitOnRestoreSelected(skip: true);
		}
		m_objId = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(buildId).objId;
		m_needFocusTraceTaskOnRefresh = !preserveSelection && !m_isJump;
		if (!preserveSelection)
		{
			m_lastTraceSelectedIndex = -1;
		}
		RefreshTraceTaskIdData();
		m_tabs = GetTabs();
		m_activeTab.Value = m_tabs.Count > 0;
		if (m_tabs.Count > 0)
		{
			int num = ((m_bOwnRecent && m_isJump) ? 1 : 0);
			int num2 = ((num < m_tabs.Count) ? m_tabs.get_Item(num) : 0);
			if (preserveSelection && m_tabs.Contains(m_currTabId))
			{
				num2 = m_currTabId;
			}
			if (m_isJump && TryResolveJumpTargetTab(m_lastSelectedId, out var tabId))
			{
				num2 = tabId;
				SetTabId(num2);
			}
			bool flag = preserveSelection || m_isJump;
			m_tabList.SetSelectTabCallBack(flag ? null : new Action<int>(OnTabCallback));
			m_tabList.SetData(m_tabs, "product", num2);
			m_tabList.SetSelectTabCallBack(OnTabCallback);
			RefreshTabListTaskTraceNode();
			if (preserveSelection || m_isJump)
			{
				SetTabId(num2);
				RefreshList(ESourceOfPlayModuleProductAnimation.None, playCellRefreshAnim: false, selectFirstWhenEmpty: true);
			}
		}
		else
		{
			RefreshList(ESourceOfPlayModuleProductAnimation.None, !preserveSelection, !preserveSelection);
		}
		RefreshSmeltingActive(guid);
		m_isJump = false;
	}

	public void SelectTarget(int id)
	{
		OnSelectTarget(id, ESourceOfPlayModuleProductAnimation.None);
	}

	public int GetSelectedIndex()
	{
		if (m_focusList == null)
		{
			return -1;
		}
		for (int i = 0; i < m_focusList.Count; i++)
		{
			if (m_focusList.get_Item(i).Id == m_selectedId)
			{
				return i;
			}
		}
		return -1;
	}

	public int GetSelectedGamepadSubIndex()
	{
		int selectedIndex = GetSelectedIndex();
		if (selectedIndex < 0)
		{
			return -1;
		}
		LGridView lGridView = ((ListType == 2) ? m_produceTargetListCard : m_produceTargetListNormal);
		int num = ((lGridView != null) ? lGridView.contentConstraintCount : 0);
		if (num <= 0)
		{
			return 0;
		}
		return selectedIndex % num;
	}

	public Transform FindTargetCellItem(int guideSerializeId, int guideParam)
	{
		if (guideSerializeId != 9)
		{
			return null;
		}
		if (m_currTabId != 201)
		{
			SetTabId(201);
			RefreshListView();
			m_tabList.SetSelect(m_currTabId);
		}
		if (m_focusList == null)
		{
			return null;
		}
		int num = -1;
		for (int i = 0; i < m_focusList.Count; i++)
		{
			if (m_focusList.get_Item(i).ProductIdList == null)
			{
				continue;
			}
			for (int j = 0; j < m_focusList.get_Item(i).ProductIdList.Count; j++)
			{
				if (m_focusList.get_Item(i).ProductIdList.get_Item(j) == guideParam)
				{
					num = i;
					break;
				}
			}
			if (num >= 0)
			{
				break;
			}
		}
		if (num < 0)
		{
			return null;
		}
		if (m_formulaListNormal.ModuleTable.TryGetCell(num, out var cell))
		{
			return cell.gameObject.transform.Find("AnimRoot/content");
		}
		return null;
	}

	public void OnChildDirty()
	{
		RequestRefreshList();
	}

	private void RequestRefreshList()
	{
		if (!m_refreshThrottlePending)
		{
			float num = Time.realtimeSinceStartup - m_lastRefreshTime;
			if (num >= 0.5f)
			{
				DoRefresh();
				return;
			}
			m_refreshThrottlePending = true;
			m_refreshThrottleTimerId = TimerMgr.instance.Once(OnThrottleTimerCallback, 0.5f - num);
		}
	}

	private void OnThrottleTimerCallback(float deltaTime)
	{
		m_refreshThrottlePending = false;
		m_refreshThrottleTimerId = 0;
		DoRefresh();
	}

	private void DoRefresh()
	{
		if (bind != null)
		{
			RefreshListView();
		}
	}

	private void StopThrottleTimer()
	{
		if (m_refreshThrottleTimerId != 0)
		{
			TimerMgr.instance.Stop(m_refreshThrottleTimerId);
			m_refreshThrottleTimerId = 0;
			m_refreshThrottlePending = false;
		}
	}

	private List<int> GetTabs()
	{
		List<int> tab = m_homeBuildingProduction.tab;
		List<int> list = new List<int>();
		if (m_objId == 2119 || m_objId == 2039)
		{
			List<uint> recentProductData = StoreManager.GetStore<HomeStore>().GetRecentProductData(m_buildingGuid);
			if (recentProductData != null && recentProductData.Count >= 0)
			{
				m_bOwnRecent = true;
				list.AddRange(tab);
			}
			else
			{
				m_bOwnRecent = false;
				for (int i = 0; i < tab.Count; i++)
				{
					if (tab.get_Item(i) != 207)
					{
						list.Add(tab.get_Item(i));
					}
				}
			}
		}
		else
		{
			list.AddRange(tab);
			m_bOwnRecent = false;
		}
		if (m_isJump && list.Contains(201))
		{
			SetTabId(201);
		}
		return list;
	}

	public void RefreshListView()
	{
		RefreshList(ESourceOfPlayModuleProductAnimation.None, playCellRefreshAnim: false, selectFirstWhenEmpty: false);
	}

	private void RefreshList(ESourceOfPlayModuleProductAnimation sourceAnimationType, bool playCellRefreshAnim, bool selectFirstWhenEmpty)
	{
		if (m_buildingGuid == 0)
		{
			return;
		}
		HideAllTaskNodes();
		if (m_buildingType == 12)
		{
			ShowEggList();
			SortPetEggList();
			SetEggProductList(sourceAnimationType);
		}
		else
		{
			m_listType = m_homeBuildingProduction.productListype;
			if (ListType == 2)
			{
				ShowCardList();
			}
			else
			{
				ShowNormalList();
			}
			int buildId = (int)m_buildData.buildId;
			int tabId = ((m_currTabId == 7001) ? (-1) : m_currTabId);
			List<ProductConfigData> productDataListForPageProduct = m_productModule.GetProductDataListForPageProduct(buildId, tabId);
			SetProductList(productDataListForPageProduct, sourceAnimationType, playCellRefreshAnim, selectFirstWhenEmpty);
		}
		RefreshProductTaskTraceNode(m_needFocusTraceTaskOnRefresh);
		m_needFocusTraceTaskOnRefresh = false;
		m_lastRefreshTime = Time.realtimeSinceStartup;
	}

	private void ShowNormalList()
	{
		m_activeFormulaListEgg.Value = false;
		m_activeFormulaListCard.Value = false;
		m_activeFormulaListNormal.Value = true;
	}

	private void ShowEggList()
	{
		m_activeFormulaListEgg.Value = true;
		m_activeFormulaListCard.Value = false;
		m_activeFormulaListNormal.Value = false;
	}

	private void ShowCardList()
	{
		m_activeFormulaListEgg.Value = false;
		m_activeFormulaListCard.Value = true;
		m_activeFormulaListNormal.Value = false;
	}

	private void SetProductList(List<ProductConfigData> dataList, ESourceOfPlayModuleProductAnimation sourceAnimationType, bool playCellRefreshAnim, bool selectFirstWhenEmpty)
	{
		if (dataList == null || dataList.Count == 0)
		{
			ClearCurrentList();
			OnSelectTarget(0, sourceAnimationType);
			return;
		}
		if (m_isJump)
		{
			m_selectedId = ((m_lastSelectedId > 0) ? m_lastSelectedId : m_selectedId);
			int productIdByGroupAndReward = TDProductsTable.GetProductIdByGroupAndReward(m_homeBuildingProduction.groupId, m_selectedId);
			for (int i = 0; i < dataList.Count; i++)
			{
				if (dataList.get_Item(i).ItemData.itemId == m_lastSelectedId)
				{
					m_selectedId = dataList.get_Item(i).ProductId;
					break;
				}
				if (dataList.get_Item(i).ProductIdList != null && dataList.get_Item(i).ProductIdList.Contains(productIdByGroupAndReward))
				{
					m_selectedId = dataList.get_Item(i).Id;
					break;
				}
			}
		}
		int num = ((ListType == 2) ? 2 : 5);
		int num2 = Mathf.Max(Mathf.CeilToInt((float)dataList.Count / (float)num), 5) * num;
		int traceFocusOffset = GetTraceFocusOffset(dataList, num);
		for (int j = dataList.Count; j < num2; j++)
		{
			dataList.Add(m_emptyPadding);
		}
		m_playCellRefreshAnim = playCellRefreshAnim;
		if (ListType == 2)
		{
			bool num3 = (m_isJump | playCellRefreshAnim) || m_produceTargetListCard.totalCount != num2;
			m_cardDataList = dataList;
			if (num3)
			{
				m_produceTargetListCard.totalCount = num2;
				m_produceTargetListCard.NavigationNum = GetNavNumForProductConfigData(dataList);
				m_produceTargetListCard.ReloadData(traceFocusOffset);
			}
			else
			{
				for (int k = 0; k < num2; k++)
				{
					m_produceTargetListCard.RefreshItemByIndex(k);
				}
			}
		}
		else
		{
			bool num4 = (m_isJump | playCellRefreshAnim) || m_produceTargetListNormal.totalCount != num2;
			m_normalDataList = dataList;
			if (num4)
			{
				m_produceTargetListNormal.IsRefreshType = !m_isJump;
				m_produceTargetListNormal.totalCount = num2;
				m_produceTargetListNormal.NavigationNum = GetNavNumForProductConfigData(dataList);
				m_produceTargetListNormal.ReloadData(traceFocusOffset);
			}
			else
			{
				for (int l = 0; l < num2; l++)
				{
					m_produceTargetListNormal.RefreshItemByIndex(l);
				}
			}
		}
		m_focusList = dataList;
		if (m_selectedId == 0)
		{
			int id = (selectFirstWhenEmpty ? dataList.get_Item(0).Id : 0);
			OnSelectTarget(id, sourceAnimationType);
			return;
		}
		bool flag = false;
		int selectedId = ((dataList.Count > 0) ? dataList.get_Item(0).Id : 0);
		for (int m = 0; m < dataList.Count; m++)
		{
			if (dataList.get_Item(m).Id == m_selectedId)
			{
				flag = true;
			}
			if (m_targetFoodId == 0 || dataList.get_Item(m).ProductIdList == null)
			{
				continue;
			}
			for (int n = 0; n < dataList.get_Item(m).ProductIdList.Count; n++)
			{
				if (dataList.get_Item(m).ProductIdList.get_Item(n) == m_targetFoodId)
				{
					selectedId = dataList.get_Item(m).Id;
				}
			}
		}
		if (m_targetFoodId != 0)
		{
			m_selectedId = selectedId;
			flag = true;
		}
		m_targetFoodId = 0;
		int id2 = (flag ? m_selectedId : ((dataList.Count > 0) ? dataList.get_Item(0).Id : 0));
		OnSelectTarget(id2, sourceAnimationType);
	}

	private void OnSelectTarget(int id, ESourceOfPlayModuleProductAnimation sourceAnimationType)
	{
		m_selectedId = id;
		if (m_buildingType == 12)
		{
			OnSelectIdCallback?.Invoke(0, arg2: false, sourceAnimationType);
			return;
		}
		bool arg = ((ListType == 2) ? RefreshSelectStateForList(m_formulaListCard.ModuleTable, m_cardDataList, id) : RefreshSelectStateForList(m_formulaListNormal.ModuleTable, m_normalDataList, id));
		OnSelectIdCallback?.Invoke(id, arg, sourceAnimationType);
	}

	private bool RefreshSelectStateForList<T>(TableComponent<T> table, List<ProductConfigData> dataList, int id) where T : UIEntity
	{
		if (dataList == null)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).Id == id && dataList.get_Item(i).IsFood)
			{
				result = true;
				break;
			}
		}
		foreach (T item in table)
		{
			if (item is IProduceTargetCell produceTargetCell)
			{
				bool flag = produceTargetCell.GetId() == id;
				produceTargetCell.SetSelected(flag);
				if (flag)
				{
					produceTargetCell.MarkNewRedDotAsRead();
				}
			}
		}
		return result;
	}

	public void OnSelectEgg(uint guid, ESourceOfPlayModuleProductAnimation sourceAnimationType)
	{
		m_selectedEggGuid = guid;
		foreach (CellProductPetEggItem item in m_formulaListEgg.ModuleTable)
		{
			item?.SetSelect(item.GetGuid() == guid);
		}
		OnSelectIdCallback?.Invoke((int)guid, arg2: false, sourceAnimationType);
	}

	private bool TryResolveJumpTargetTab(int targetId, out int tabId)
	{
		tabId = 0;
		if (m_buildData == null)
		{
			return false;
		}
		List<TDProducts> productsByGroup = TDProductsTable.GetProductsByGroup(m_homeBuildingProduction.groupId);
		if (productsByGroup == null || !TryFindProductByRewardItemId(productsByGroup, targetId, out var productTpl))
		{
			return false;
		}
		if (productTpl.type == 3)
		{
			TDFood data = TDBaseTable<TDFoodTable, TDFood, int>.GetData(targetId);
			if (data.id <= 0)
			{
				return false;
			}
			tabId = GetFoodTabId(data.foodType);
			m_targetFoodId = productTpl.id;
		}
		else
		{
			tabId = productTpl.tabId;
		}
		return tabId != 0;
	}

	private bool TryFindProductByRewardItemId(List<TDProducts> products, int rewardItemId, out TDProducts productTpl)
	{
		for (int i = 0; i < products.Count; i++)
		{
			List<RewardData> list = DataUtil.ParseRewardConfig(products.get_Item(i).rewardId);
			if (list != null && list.Count != 0 && list.get_Item(0).itemId == rewardItemId)
			{
				productTpl = products.get_Item(i);
				return true;
			}
		}
		productTpl = default;
		return false;
	}

	private int GetFoodTabId(int foodType)
	{
		return foodType switch
		{
			1 => 206, 
			3 => 204, 
			4 => 203, 
			_ => 0, 
		};
	}

	private void RefreshTraceTaskNode()
	{
		if (m_buildingGuid != 0)
		{
			RefreshTraceTaskIdData();
			RefreshTabListTaskTraceNode();
			RefreshProductTaskTraceNode(needFocus: true);
		}
	}

	private void RefreshTraceTaskIdData()
	{
		m_traceInfo.Clear();
		Dictionary<int, List<TraceInfoBase>> allTaskTraceInfos = AzurWorld.TaskMgr.GetAllTaskTraceInfos();
		if (allTaskTraceInfos == null)
		{
			return;
		}
		foreach (KeyValuePair<int, List<TraceInfoBase>> item in allTaskTraceInfos)
		{
			int key = item.Key;
			List<TraceInfoBase> value = item.Value;
			for (int i = 0; i < value.Count; i++)
			{
				TDTaskCondition data = TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetData((int)value.get_Item(i).TriggerData.targetId);
				if (data.id != 0 && data.formulaId != 0)
				{
					if (!m_traceInfo.TraceFormulaIdList.ContainsKey(key))
					{
						m_traceInfo.TraceTaskIds.Add(key);
						m_traceInfo.TraceFormulaIdList.set_Item(key, new List<int>());
					}
					m_traceInfo.TraceFormulaIdList.get_Item(key).Add(data.formulaId);
				}
			}
		}
		m_traceInfo.TraceTaskIds.Sort();
	}

	private void RefreshTabListTaskTraceNode()
	{
		if (m_activeTab.Value)
		{
			m_tabList.RefreshTabItemTraceNode(m_traceInfo.TraceTaskIds, m_traceInfo.TraceFormulaIdList);
		}
	}

	private LGridView GetCurrentProductList()
	{
		if (ListType != 2)
		{
			return m_produceTargetListNormal;
		}
		return m_produceTargetListCard;
	}

	private void RefreshProductTaskTraceNode(bool needFocus)
	{
		if (m_buildingType == 12)
		{
			return;
		}
		int selectedIndex = -1;
		if (ListType == 2)
		{
			RefreshCellTraceNodes(m_formulaListCard.ModuleTable, m_cardDataList, ref selectedIndex);
			if (needFocus && selectedIndex >= 0 && selectedIndex != m_lastTraceSelectedIndex)
			{
				m_lastTraceSelectedIndex = selectedIndex;
				m_produceTargetListCard.FocusItemIndex(selectedIndex, force: true, immediately: true);
			}
		}
		else
		{
			RefreshCellTraceNodes(m_formulaListNormal.ModuleTable, m_normalDataList, ref selectedIndex);
			if (needFocus && selectedIndex >= 0 && selectedIndex != m_lastTraceSelectedIndex)
			{
				m_lastTraceSelectedIndex = selectedIndex;
				m_produceTargetListNormal.FocusItemIndex(selectedIndex, force: true, immediately: true);
			}
		}
	}

	private void RefreshCellTraceNodes<T>(TableComponent<T> table, List<ProductConfigData> dataList, ref int selectedIndex) where T : UIEntity
	{
		if (dataList == null)
		{
			return;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			int num = FindTraceTaskIdByData(dataList.get_Item(i));
			if (table != null && table.TryGetCell(i, out var cell) && cell is IProduceTargetCell produceTargetCell)
			{
				if (num != 0)
				{
					produceTargetCell.RefreshTraceTaskNode(num);
				}
				else
				{
					produceTargetCell.HideTraceTaskNode();
				}
			}
			if (num != 0 && selectedIndex < 0)
			{
				selectedIndex = i;
			}
		}
	}

	private int GetTraceFocusOffset(List<ProductConfigData> dataList, int colNum)
	{
		if (!m_needFocusTraceTaskOnRefresh || dataList == null || colNum <= 0)
		{
			return 0;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			if (FindTraceTaskIdByData(dataList.get_Item(i)) != 0)
			{
				m_lastTraceSelectedIndex = i;
				return i / colNum * colNum;
			}
		}
		return 0;
	}

	private int FindTraceTaskIdByData(ProductConfigData data)
	{
		List<int> traceTaskIds = m_traceInfo.TraceTaskIds;
		Dictionary<int, List<int>> traceFormulaIdList = m_traceInfo.TraceFormulaIdList;
		for (int i = 0; i < traceTaskIds.Count; i++)
		{
			int num = traceTaskIds.get_Item(i);
			if (!traceFormulaIdList.TryGetValue(num, out var value))
			{
				continue;
			}
			for (int j = 0; j < value.Count; j++)
			{
				if (CheckDataNeedShowTrace(data, value.get_Item(j)))
				{
					return num;
				}
			}
		}
		return 0;
	}

	private bool CheckDataNeedShowTrace(ProductConfigData data, int traceProductId)
	{
		if (data == null)
		{
			return false;
		}
		if (data.ProductId != 0 && data.ProductId == traceProductId)
		{
			return true;
		}
		if (data.ProductIdList != null)
		{
			for (int i = 0; i < data.ProductIdList.Count; i++)
			{
				if (data.ProductIdList.get_Item(i) == traceProductId)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void HideAllTaskNodes()
	{
		if (m_buildingType == 12)
		{
			return;
		}
		if (ListType == 2)
		{
			foreach (CellProduceTarget_Card item in m_formulaListCard.ModuleTable)
			{
				item?.HideTraceTaskNode();
			}
			return;
		}
		foreach (CellProduceTarget item2 in m_formulaListNormal.ModuleTable)
		{
			item2?.HideTraceTaskNode();
		}
	}

	private void CheckGrayStateDirty(float deltaTime)
	{
		m_bagOrAttrDebounceTimerId = 0;
		if (m_buildingType != 12)
		{
			List<ProductConfigData> dataList = ((ListType == 2) ? m_cardDataList : m_normalDataList);
			CheckGrayStateDirtyForList(dataList);
		}
	}

	private void CheckGrayStateDirtyForList(List<ProductConfigData> dataList)
	{
		if (dataList == null)
		{
			return;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			ProductConfigData productConfigData = dataList.get_Item(i);
			if (productConfigData.Id != 0)
			{
				bool flag = m_productModule.GetProductGrayState(productConfigData) | productConfigData.IsLock;
				if (productConfigData.IsGray != flag)
				{
					OnChildDirty();
					break;
				}
			}
		}
	}

	private void SortPetEggList()
	{
		Dictionary<uint, PetEggData> allEgg = StoreManager.GetStore<PetStore>().GetAllEgg();
		m_petEggList.Clear();
		foreach (PetEggData value in allEgg.Values)
		{
			m_petEggList.Add(value);
		}
		PetStore petStore = StoreManager.GetStore<PetStore>();
		m_petEggList.Sort((PetEggData a, PetEggData b) =>
		{
			uint productGuidBySpecialGuid = m_productModule.GetProductGuidBySpecialGuid(m_buildingGuid, a.guid);
			int productState = (int)m_productModule.GetProductState(m_buildingGuid, productGuidBySpecialGuid);
			uint productGuidBySpecialGuid2 = m_productModule.GetProductGuidBySpecialGuid(m_buildingGuid, b.guid);
			HomeBuildProductState productState2 = m_productModule.GetProductState(m_buildingGuid, productGuidBySpecialGuid2);
			int eggIncubationTime = petStore.GetEggIncubationTime((int)a.configId, m_buildingGuid, isProduct: false, 0uL);
			int eggIncubationTime2 = petStore.GetEggIncubationTime((int)b.configId, m_buildingGuid, isProduct: false, 0uL);
			int element = TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData((int)a.configId).element;
			int element2 = TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData((int)b.configId).element;
			long num = (long)productState * 10000000L - (long)eggIncubationTime * 100L - element;
			long num2 = (long)productState2 * 10000000L - (long)eggIncubationTime2 * 100L - element2;
			return (num == num2) ? a.guid.CompareTo(b.guid) : num2.CompareTo(num);
		});
	}

	private void SetEggProductList(ESourceOfPlayModuleProductAnimation sourceAnimationType)
	{
		int count = Mathf.Max(Mathf.CeilToInt((float)m_petEggList.Count / 5f), 5) * 5;
		m_formulaListEgg.Count = count;
		if (m_produceTargetListEgg != null)
		{
			m_produceTargetListEgg.NavigationNum = m_petEggList?.Count ?? 0;
		}
		if (m_petEggList.Count > 0)
		{
			OnSelectEgg(m_petEggList.get_Item(0).guid, sourceAnimationType);
		}
		else
		{
			OnSelectEgg(0u, sourceAnimationType);
		}
	}

	private void SetTabId(int tabId)
	{
		m_currTabId = tabId;
	}

	private void ClearCurrentList()
	{
		if (m_buildingType == 12)
		{
			m_selectedEggGuid = 0u;
			m_formulaListEgg.Count = 0;
		}
		else if (ListType == 2)
		{
			m_cardDataList?.Clear();
			m_produceTargetListCard.totalCount = 0;
			m_produceTargetListCard.ReloadData();
		}
		else
		{
			m_normalDataList?.Clear();
			m_produceTargetListNormal.totalCount = 0;
			m_produceTargetListNormal.ReloadData();
		}
	}

	public void ResetGamepadNavigation()
	{
		if (navigationBinding != null)
		{
			navigationBinding.ResetCurrentArea();
			navigationBinding.SetSelectedIndex(0, 0);
		}
	}

	public void CancelPendingGamepadFocus()
	{
		ClearPendingGamepadFocus();
		ResetSkipAutoSubmitOnRestoreSelected();
	}

	private void ResetSkipAutoSubmitOnRestoreSelected()
	{
		if (navigationBinding != null)
		{
			navigationBinding.SetSkipAutoSubmitOnRestoreSelected(skip: false);
		}
	}

	public void FocusSelectedItemForGamepad()
	{
		int selectedIndex = GetSelectedIndex();
		if (selectedIndex < 0 || navigationBinding == null)
		{
			ResetSkipAutoSubmitOnRestoreSelected();
			return;
		}
		if (!navigationBinding.navigationEnabled)
		{
			navigationBinding.navigationEnabled = true;
		}
		LGridView lGridView = ((ListType == 2) ? m_produceTargetListCard : m_produceTargetListNormal);
		RequestGamepadFocusAfterGridRefresh(lGridView, selectedIndex);
		SuppressDefaultSelectionOnRefresh(lGridView);
		lGridView.FocusItemIndex(selectedIndex, force: true, immediately: true);
	}

	private void RequestGamepadFocusAfterGridRefresh(LGridView gridView, int selectedIndex)
	{
		ClearPendingGamepadFocus();
		if (!InputManager.IsEnableGamePad || gridView == null)
		{
			return;
		}
		m_pendingGamepadFocusGrid = gridView;
		m_pendingGamepadFocusIndex = selectedIndex;
		m_pendingGamepadFocusHandler = () =>
		{
			LGridView pendingGamepadFocusGrid = m_pendingGamepadFocusGrid;
			int pendingGamepadFocusIndex = m_pendingGamepadFocusIndex;
			ClearPendingGamepadFocus();
			if (pendingGamepadFocusGrid != null && pendingGamepadFocusIndex == GetSelectedIndex() && navigationBinding != null && !string.IsNullOrEmpty(navigationBinding.currentAreaName))
			{
				ScheduleGamepadFocusRestore(pendingGamepadFocusGrid, pendingGamepadFocusIndex);
			}
			else
			{
				ResetSkipAutoSubmitOnRestoreSelected();
			}
		};
		gridView.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(gridView.refreshCellsFinish, m_pendingGamepadFocusHandler);
	}

	private void ScheduleGamepadFocusRestore(LGridView gridView, int selectedIndex)
	{
		if (m_gamepadFocusRestoreTimerId != 0)
		{
			TimerMgr.instance.Stop(m_gamepadFocusRestoreTimerId);
		}
		m_gamepadFocusRestoreGrid = gridView;
		m_gamepadFocusRestoreIndex = selectedIndex;
		m_gamepadFocusRestoreRetry = 0;
		m_gamepadFocusRestoreTimerId = TimerMgr.instance.Once(OnGamepadFocusRestoreTimer, 0.02f);
	}

	private void OnGamepadFocusRestoreTimer(float deltaTime)
	{
		m_gamepadFocusRestoreTimerId = 0;
		LGridView gamepadFocusRestoreGrid = m_gamepadFocusRestoreGrid;
		int gamepadFocusRestoreIndex = m_gamepadFocusRestoreIndex;
		if (gamepadFocusRestoreGrid == null || gamepadFocusRestoreIndex != GetSelectedIndex() || navigationBinding == null || string.IsNullOrEmpty(navigationBinding.currentAreaName))
		{
			m_gamepadFocusRestoreGrid = null;
			m_gamepadFocusRestoreIndex = -1;
			ResetSkipAutoSubmitOnRestoreSelected();
			return;
		}
		int contentConstraintCount = gamepadFocusRestoreGrid.contentConstraintCount;
		int subIndex = ((contentConstraintCount > 0) ? (gamepadFocusRestoreIndex % contentConstraintCount) : 0);
		RestoreDefaultSelectionOnRefresh();
		LSelectable gamepadSelectableAtIndex = GetGamepadSelectableAtIndex(gamepadFocusRestoreIndex);
		if (gamepadSelectableAtIndex != null && EventSystem.current != null)
		{
			m_gamepadFocusRestoreGrid = null;
			m_gamepadFocusRestoreIndex = -1;
			gamepadSelectableAtIndex.SetNavigation(enabled: true);
			EventSystem.current.SetSelectedGameObject(gamepadSelectableAtIndex.gameObject);
			navigationBinding.TrySetCurrentSelectableObj(gamepadSelectableAtIndex.gameObject);
			ResetSkipAutoSubmitOnRestoreSelected();
		}
		else if (m_gamepadFocusRestoreRetry < 20)
		{
			m_gamepadFocusRestoreRetry++;
			m_gamepadFocusRestoreTimerId = TimerMgr.instance.Once(OnGamepadFocusRestoreTimer, 0.05f);
		}
		else
		{
			m_gamepadFocusRestoreGrid = null;
			m_gamepadFocusRestoreIndex = -1;
			navigationBinding.ResetCurrentArea(0, subIndex);
			ResetSkipAutoSubmitOnRestoreSelected();
		}
	}

	private LSelectable GetGamepadSelectableAtIndex(int index)
	{
		if (ListType == 2)
		{
			if (!m_formulaListCard.ModuleTable.TryGetCell(index, out var cell))
			{
				return null;
			}
			return GetManagedGamepadSelectable(cell.gameObject);
		}
		if (!m_formulaListNormal.ModuleTable.TryGetCell(index, out var cell2))
		{
			return null;
		}
		return GetManagedGamepadSelectable(cell2.gameObject);
	}

	private static LSelectable GetManagedGamepadSelectable(GameObject cellObject)
	{
		if (cellObject == null)
		{
			return null;
		}
		List<LSelectable> list = AzurCollectionPool<List<LSelectable>, LSelectable>.Get();
		try
		{
			cellObject.GetComponentsInChildren(includeInactive: true, list);
			LSelectable lSelectable = null;
			for (int i = 0; i < list.Count; i++)
			{
				LSelectable lSelectable2 = list.get_Item(i);
				if (lSelectable2.ShouldBeManaged() && lSelectable2.isActiveAndEnabled && lSelectable2.IsInteractable())
				{
					if (lSelectable2 is LButton)
					{
						return lSelectable2;
					}
					if ((object)lSelectable == null)
					{
						lSelectable = lSelectable2;
					}
				}
			}
			return lSelectable;
		}
		finally
		{
			AzurCollectionPool<List<LSelectable>, LSelectable>.Release(list);
		}
	}

	private void SuppressDefaultSelectionOnRefresh(LGridView gridView)
	{
		RestoreDefaultSelectionOnRefresh();
		if (gridView == null || navigationBinding == null || string.IsNullOrEmpty(navigationBinding.currentAreaName))
		{
			return;
		}
		UINavigationBinding.NavigationArea navigationArea = navigationBinding.FindAreaByName(navigationBinding.currentAreaName);
		if (navigationArea?.bindingConfigs == null)
		{
			return;
		}
		UINavigationBinding.NavigationBindingConfig[] bindingConfigs = navigationArea.bindingConfigs;
		foreach (UINavigationBinding.NavigationBindingConfig navigationBindingConfig in bindingConfigs)
		{
			if (navigationBindingConfig.objectType == ENavigationObjectType.Container && !(navigationBindingConfig.bindObject != gridView.gameObject))
			{
				m_suppressedDefaultSelectionConfig = navigationBindingConfig;
				m_suppressedDefaultSelectionValue = navigationBindingConfig.shouldSelectDefaultOnRefresh;
				navigationBindingConfig.shouldSelectDefaultOnRefresh = false;
				break;
			}
		}
	}

	private void RestoreDefaultSelectionOnRefresh()
	{
		if (m_suppressedDefaultSelectionConfig != null)
		{
			m_suppressedDefaultSelectionConfig.shouldSelectDefaultOnRefresh = m_suppressedDefaultSelectionValue;
		}
		m_suppressedDefaultSelectionConfig = null;
		m_suppressedDefaultSelectionValue = false;
	}

	private void ClearPendingGamepadFocus()
	{
		if (m_pendingGamepadFocusGrid != null && m_pendingGamepadFocusHandler != null)
		{
			LGridView pendingGamepadFocusGrid = m_pendingGamepadFocusGrid;
			pendingGamepadFocusGrid.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(pendingGamepadFocusGrid.refreshCellsFinish, m_pendingGamepadFocusHandler);
		}
		if (m_gamepadFocusRestoreTimerId != 0)
		{
			TimerMgr.instance.Stop(m_gamepadFocusRestoreTimerId);
		}
		m_pendingGamepadFocusGrid = null;
		m_pendingGamepadFocusHandler = null;
		m_pendingGamepadFocusIndex = -1;
		m_gamepadFocusRestoreGrid = null;
		m_gamepadFocusRestoreIndex = -1;
		m_gamepadFocusRestoreTimerId = 0;
		m_gamepadFocusRestoreRetry = 0;
		RestoreDefaultSelectionOnRefresh();
	}

	private int GetNavNumForProductConfigData(List<ProductConfigData> dataList)
	{
		int num = 0;
		foreach (ProductConfigData data in dataList)
		{
			if (data.IsFood || data.ItemData.itemType != 0 || data.ItemData.itemId != 0)
			{
				num++;
			}
		}
		return num;
	}
}
