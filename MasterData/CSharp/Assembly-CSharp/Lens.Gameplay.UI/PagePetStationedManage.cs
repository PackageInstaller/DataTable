using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageHomeCenterPetStationedManageNew")]
public class PagePetStationedManage : Page
{
	protected const string CUR_BOX_INDEX = "curBoxIndex";

	protected const string CUR_BOX_NAME = "curBoxName";

	protected const string ON_CLICK_NEXT_BOX = "onClick_nextBox";

	protected const string ON_CLICK_LAST_BOX = "onClick_lastBox";

	protected const string TXT_DROP_DOWN = "txt_dropDown";

	protected const string DROP_DOWN_CONTENT = "dropDownContent";

	protected const string TOGGLE_ARROW = "toggleArrow";

	protected const string ON_CLICK_SHOW_DROP_DOWN_CONTENT = "onClick_showDropDownContent";

	protected const string TEXT_PET_CUR_NUM = "text_petCurNum";

	protected const string TEXT_PET_MAX_NUM = "text_petMaxNum";

	protected const string STATIONED_TITLE1 = "stationedTitle1";

	protected const string STATIONED_TITLE2 = "stationedTitle2";

	protected const string SCROLL_LIST_RIGHT = "scrollList_right";

	protected const string ON_CHANGE_TOGGLE_GRADE_LIMIT = "onChange_toggleGradeLimit";

	protected const string TOGGLE_GRADE_LIMIT = "toggle_gradeLimit";

	protected const string ACTIVE_MODULE_PET_INFO_PART = "active_modulePetInfoPart";

	protected const string ON_CLICK_BTN_FILTER = "onClick_btnFilter";

	protected const string ACTIVE_MODULE_PET_LABOR = "active_modulePetLabor";

	protected const string ACTIVE_ADAPT_EMPTY_ROOT = "active_adaptEmptyRoot";

	protected const string MODULE_REWARD_PREVIEW = "moduleRewardPreview";

	protected const string ACTIVE_MOUDLE_REWARD_PREVIEW = "active_moudleRewardPreview";

	protected const string ACTIVE_MODULE_RANCH_PET_INFO = "active_moduleRanchPetInfo";

	protected const string MODULE_RANCH_PET_INFO = "moduleRanchPetInfo";

	protected const string ACTIVE_STATIONED_TITLE = "active_stationedTitle";

	protected const string ACTIVE_RANCH_TITLE = "active_ranchTitle";

	protected const string ON_CLICK_BTN_CLOSE = "onClick_btnClose";

	protected const string CELL_PET_BOX = "cellPetBox";

	protected const string LOOP_LIST_BOX = "loopListBox";

	protected const string ACTIVE_TOGGLE_GRADE_LIMIT = "active_toggleGradeLimit";

	protected const string ACTIVE_NEXT_BOX = "active_nextBox";

	protected const string ACTIVE_LAST_BOX = "active_lastBox";

	protected const string ACTIVE_BTN_FILTER = "active_btnFilter";

	protected const string ACTIVE_BG_TOGGLE = "active_bgToggle";

	protected const string ALPHA_CANVAS_GROUP = "alpha_canvasGroup";

	protected const string ACTIVE_FILTER_EMPTY = "active_filterEmpty";

	protected const string ACTIVE_FILTERING = "active_filtering";

	protected const string ON_CLICK_CANCEL_FILTER = "onClick_cancelFilter";

	protected const string ACTIVE_BOX_INFO = "active_boxInfo";

	protected LTextMeshProUGUIBinderWrap<string> m_curBoxIndex;

	protected LTextMeshProUGUIBinderWrap<string> m_curBoxName;

	protected LButtonBinderWrap<UnityAction> m_onClickNextBox;

	protected LButtonBinderWrap<UnityAction> m_onClickLastBox;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDropDown;

	protected GameObjectBinderWrapBool m_dropDownContent;

	protected LToggleBinderWrapBool m_toggleArrow;

	protected LButtonBinderWrap<UnityAction> m_onClickShowDropDownContent;

	protected LTextMeshProUGUIBinderWrap<string> m_textPetCurNum;

	protected LTextMeshProUGUIBinderWrap<string> m_textPetMaxNum;

	protected GameObjectBinderWrapBool m_stationedTitle1;

	protected GameObjectBinderWrapBool m_stationedTitle2;

	protected LGridViewBinderModuleWrap<CellPetStationedManage> m_scrollListRight;

	protected LToggleBinderWrap<UnityAction<bool>> m_onChangeToggleGradeLimit;

	protected LToggleBinderWrapBool m_toggleGradeLimit;

	protected GameObjectBinderWrapBool m_activeModulePetInfoPart;

	protected LButtonBinderWrap<UnityAction> m_onClickBtnFilter;

	protected GameObjectBinderWrapBool m_activeModulePetLabor;

	protected GameObjectBinderWrapBool m_activeAdaptEmptyRoot;

	protected UIBindingBinderWrap<ModuleHomeRanchReward> m_moduleRewardPreview;

	protected GameObjectBinderWrapBool m_activeMoudleRewardPreview;

	protected GameObjectBinderWrapBool m_activeModuleRanchPetInfo;

	protected UIBindingBinderWrap<ModuleRanchPetInfo> m_moduleRanchPetInfo;

	protected GameObjectBinderWrapBool m_activeStationedTitle;

	protected GameObjectBinderWrapBool m_activeRanchTitle;

	protected LButtonBinderWrap<UnityAction> m_onClickBtnClose;

	protected UIBindingBinderWrap<CellPetBox> m_cellPetBox;

	protected LTableViewBinderWrapTable m_loopListBox;

	protected GameObjectBinderWrapBool m_activeToggleGradeLimit;

	protected GameObjectBinderWrapBool m_activeNextBox;

	protected GameObjectBinderWrapBool m_activeLastBox;

	protected GameObjectBinderWrapBool m_activeBtnFilter;

	protected LToggleBinderWrapBool m_activeBgToggle;

	protected CanvasGroupBinderWrapFloat m_alphaCanvasGroup;

	protected GameObjectBinderWrapBool m_activeFilterEmpty;

	protected GameObjectBinderWrapBool m_activeFiltering;

	protected LButtonBinderWrap<UnityAction> m_onClickCancelFilter;

	protected GameObjectBinderWrapBool m_activeBoxInfo;

	private UnityAction<GameObject, int, bool, CellPetBox> m_loopListBox_CellPetBox_action;

	private TableComponent<CellPetBox> m_loopListBoxCellPetBoxTable;

	protected const string NAVIGATION_BINDING = "navigationBinding";

	protected const string LIST_BOX_PET_GRID_VIEW = "list_boxPetGridView";

	protected const string ANI_BTN_FILTER = "ani_btn_filter";

	protected const string SCROLL_LIST_RIGHT_GRID_VIEW = "scrollList_rightGridView";

	protected const string MODULE_PET_LABOR_TRANS = "modulePetLaborTrans";

	protected const string MODULE_PET_INFO_PART_TANS = "modulePetInfoPartTans";

	protected const string STATIONED_ANIM = "stationedAnim";

	protected const string BG_BLACK = "bg_black";

	protected UINavigationBinding m_navigationBinding;

	protected LGridView m_listBoxPetGridView;

	protected Animator m_aniBtnFilter;

	protected LGridView m_scrollListRightGridView;

	protected RectTransform m_modulePetLaborTrans;

	protected RectTransform m_modulePetInfoPartTans;

	protected Animation m_stationedAnim;

	protected RectTransform m_bgBlack;

	private TableComponent<CellPetBox> m_PetBoxTable;

	private PagePetStationedManageData m_UIData;

	private ModulePetLabor m_ModulePetLabor;

	private ModulePetInfo m_ModulePetInfo;

	private ulong m_SelectedPetGuid;

	private ulong m_RanchPetGuid;

	private LuaTable m_FilterLuaTable;

	private bool _skipOnShowRefresh;

	private const string NAV_AREA_LEFT = "Left";

	private const string NAV_AREA_RIGHT = "Right";

	private const string NAV_AREA_REWARD = "Reward";

	private BottomGamepadCutsEventArgs m_bottomInfoArgs = new BottomGamepadCutsEventArgs();

	private const string BOTTOM_GROUP_OUTSIDE_DISPATCH = "Outside-dispatch";

	private const string BOTTOM_GROUP_OUTSIDE_RECALL = "Outside-recall";

	private const string BOTTOM_GROUP_REWARD = "Reward";

	private int m_PendingStationReqCount;

	private ulong m_PendingReqGuid;

	private bool m_PendingReqIsStation;

	private bool m_PageClosed;

	private const int SPEED_MOVE_PAGE = 5000;

	private ulong m_GuidePetGuid;

	private int m_LastRemoveCellId = -1;

	private int m_PendingSelectCellId = -1;

	public virtual HomePetMgrOption Option => options as HomePetMgrOption;

	private void AddloopListBoxAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellPetBox")
		{
			CellPetBox arg = m_loopListBoxCellPetBoxTable.Spawn(go, index);
			m_loopListBox_CellPetBox_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_navigationBinding = bind.GetComponent<UINavigationBinding>("navigationBinding");
		m_listBoxPetGridView = bind.GetComponent<LGridView>("list_boxPetGridView");
		m_aniBtnFilter = bind.GetComponent<Animator>("ani_btn_filter");
		m_scrollListRightGridView = bind.GetComponent<LGridView>("scrollList_rightGridView");
		m_modulePetLaborTrans = bind.GetComponent<RectTransform>("modulePetLaborTrans");
		m_modulePetInfoPartTans = bind.GetComponent<RectTransform>("modulePetInfoPartTans");
		m_stationedAnim = bind.GetComponent<Animation>("stationedAnim");
		m_bgBlack = bind.GetComponent<RectTransform>("bg_black");
		m_curBoxIndex = new LTextMeshProUGUIBinderWrap<string>("curBoxIndex", bind);
		m_curBoxName = new LTextMeshProUGUIBinderWrap<string>("curBoxName", bind);
		m_onClickNextBox = new LButtonBinderWrap<UnityAction>("onClick_nextBox", bind);
		m_onClickLastBox = new LButtonBinderWrap<UnityAction>("onClick_lastBox", bind);
		m_txtDropDown = new LTextMeshProUGUIBinderWrap<string>("txt_dropDown", bind);
		m_dropDownContent = new GameObjectBinderWrapBool("dropDownContent", bind);
		m_toggleArrow = new LToggleBinderWrapBool("toggleArrow", bind);
		m_onClickShowDropDownContent = new LButtonBinderWrap<UnityAction>("onClick_showDropDownContent", bind);
		m_textPetCurNum = new LTextMeshProUGUIBinderWrap<string>("text_petCurNum", bind);
		m_textPetMaxNum = new LTextMeshProUGUIBinderWrap<string>("text_petMaxNum", bind);
		m_stationedTitle1 = new GameObjectBinderWrapBool("stationedTitle1", bind);
		m_stationedTitle2 = new GameObjectBinderWrapBool("stationedTitle2", bind);
		m_scrollListRight = new LGridViewBinderModuleWrap<CellPetStationedManage>("scrollList_right", bind, this);
		m_onChangeToggleGradeLimit = new LToggleBinderWrap<UnityAction<bool>>("onChange_toggleGradeLimit", bind);
		m_toggleGradeLimit = new LToggleBinderWrapBool("toggle_gradeLimit", bind);
		m_activeModulePetInfoPart = new GameObjectBinderWrapBool("active_modulePetInfoPart", bind);
		m_onClickBtnFilter = new LButtonBinderWrap<UnityAction>("onClick_btnFilter", bind);
		m_activeModulePetLabor = new GameObjectBinderWrapBool("active_modulePetLabor", bind);
		m_activeAdaptEmptyRoot = new GameObjectBinderWrapBool("active_adaptEmptyRoot", bind);
		m_moduleRewardPreview = new UIBindingBinderWrap<ModuleHomeRanchReward>("moduleRewardPreview", bind, this);
		m_activeMoudleRewardPreview = new GameObjectBinderWrapBool("active_moudleRewardPreview", bind);
		m_activeModuleRanchPetInfo = new GameObjectBinderWrapBool("active_moduleRanchPetInfo", bind);
		m_moduleRanchPetInfo = new UIBindingBinderWrap<ModuleRanchPetInfo>("moduleRanchPetInfo", bind, this);
		m_activeStationedTitle = new GameObjectBinderWrapBool("active_stationedTitle", bind);
		m_activeRanchTitle = new GameObjectBinderWrapBool("active_ranchTitle", bind);
		m_onClickBtnClose = new LButtonBinderWrap<UnityAction>("onClick_btnClose", bind);
		m_cellPetBox = new UIBindingBinderWrap<CellPetBox>("cellPetBox", bind, this);
		m_loopListBox = new LTableViewBinderWrapTable("loopListBox", bind);
		m_activeToggleGradeLimit = new GameObjectBinderWrapBool("active_toggleGradeLimit", bind);
		m_activeNextBox = new GameObjectBinderWrapBool("active_nextBox", bind);
		m_activeLastBox = new GameObjectBinderWrapBool("active_lastBox", bind);
		m_activeBtnFilter = new GameObjectBinderWrapBool("active_btnFilter", bind);
		m_activeBgToggle = new LToggleBinderWrapBool("active_bgToggle", bind);
		m_alphaCanvasGroup = new CanvasGroupBinderWrapFloat("alpha_canvasGroup", bind);
		m_activeFilterEmpty = new GameObjectBinderWrapBool("active_filterEmpty", bind);
		m_activeFiltering = new GameObjectBinderWrapBool("active_filtering", bind);
		m_onClickCancelFilter = new LButtonBinderWrap<UnityAction>("onClick_cancelFilter", bind);
		m_activeBoxInfo = new GameObjectBinderWrapBool("active_boxInfo", bind);
		m_loopListBoxCellPetBoxTable = AddComponent<TableComponent<CellPetBox>>();
		m_loopListBox.SetOnAddAction(AddloopListBoxAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_scrollListRight.Dispose();
		m_moduleRewardPreview.Dispose();
		m_moduleRanchPetInfo.Dispose();
		m_cellPetBox.Dispose();
	}

	public override void Created()
	{
		m_ModulePetLabor = AddModule<ModulePetLabor, GameObject>(this, m_modulePetLaborTrans.gameObject);
		m_ModulePetInfo = AddModule<ModulePetInfo, GameObject>(this, m_modulePetInfoPartTans.gameObject);
		m_PetBoxTable = AddComponent<TableComponent<CellPetBox>>();
		m_loopListBox.SetOnAddAction(OnPetBoxAdd);
		LTableView value = m_loopListBox.Value;
		value.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(value.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnPetBoxDelete));
		m_onClickLastBox.Add = OnClickLastBox;
		m_onClickNextBox.Add = OnClickNextBox;
		m_onClickBtnClose.Add = OnClickBtnClose;
		m_onClickCancelFilter.Add = OnClickCancelFilter;
		m_onChangeToggleGradeLimit.Add = OnChangeToggleGradeLimit;
		m_scrollListRight.SetOnAddAction(OnPetStationedAdd);
		m_scrollListRightGridView.onCellUnuse.AddListener(OnPetStationedRemoved);
		m_scrollListRightGridView.cellOnRefreshDelegate = OnPetStationedRefresh;
		m_onClickBtnFilter.Add = OnClickBtnFilter;
		m_UIData.PetGuidListSorted = AzurCollectionPool<List<ulong>, ulong>.Get();
		m_UIData.StationedPetGuidList = AzurCollectionPool<List<ulong>, ulong>.Get();
		m_UIData.StationedPetGuidListCached = AzurCollectionPool<List<ulong>, ulong>.Get();
		m_UIData.StationedPetGuidListCached.Clear();
		m_UIData.LastSyncedStationedList = AzurCollectionPool<List<ulong>, ulong>.Get();
		AzurWorld.IntegrateMgr.TopBarModule.SetIgnoreParentLayer(bIgnore: true);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarLayer("UI_TopLayer");
		m_UIData.FilterType = 5;
		m_UIData.FilterLaborIdList = AzurCollectionPool<List<uint>, uint>.Get();
		m_UIData.CurBoxIndex = 0;
		m_activeFiltering.Value = false;
		m_activeBoxInfo.Value = true;
		if (Option.RanchBlockId == 0)
		{
			Option.RanchBlockId = TDHomeBlockTable.GetIdsByBlockType(2).get_Item(0);
		}
		EventAdapter<EPetStoreEvent>.instance.RegisterEvent(EPetStoreEvent.refreshSinglePet, OnRefreshPetEvent);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeHubSync, OnHomeStoreEvent);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeRanchSync, OnHomeStoreEvent);
		m_bottomInfoArgs.moduleOrPageName = name;
	}

	private void OnClickCancelFilter()
	{
		m_FilterLuaTable = null;
		m_UIData.FilterLaborIdList.Clear();
		RefreshData();
		RefreshUI();
	}

	private void OnPetStationedRemoved(int idx)
	{
		if (m_scrollListRight.ModuleTable.TryGetCell(idx, out var cell))
		{
			cell.SetHide();
		}
	}

	private void OnClickBtnClose()
	{
		UIManager.Close(name);
	}

	private void SetObjVisible()
	{
		bool flag = Option.OpenSource == HomePetMgrOpenSource.RANCH;
		m_activeMoudleRewardPreview.Value = flag;
		m_activeModulePetLabor.Value = !flag;
		m_activeAdaptEmptyRoot.Value = flag;
		m_activeRanchTitle.Value = flag;
		m_activeStationedTitle.Value = !flag;
		m_activeBtnFilter.Value = !flag;
		m_activeBgToggle.Value = !flag;
	}

	private void OnPetBoxDelete(LTableViewCell cell)
	{
		CellPetBox cellByObject = m_PetBoxTable.GetCellByObject(cell.gameObject);
		if (cellByObject != null)
		{
			int num = m_PetBoxTable.IndexOf(cellByObject);
			if (num >= 0)
			{
				m_PetBoxTable.Despawn(num);
			}
		}
	}

	private void OnClickBtnFilter()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("type", 2);
		luaOptions.Set("systemId", 170);
		luaOptions.Set<string, Action<LuaTable>>("callback", OnClickBtnFilterCallback);
		luaOptions.Set("selectValue", m_FilterLuaTable);
		UIManager.Open("pageMultiplySortFilter", luaOptions);
	}

	private void InitFilter()
	{
		m_activeFilterEmpty.Value = false;
		m_activeFiltering.Value = false;
		m_activeBoxInfo.Value = true;
		if (Option.FilterLabor > 0)
		{
			int key = TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetData(TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(170).filterConfig).filterConfig.get_Item(0).get_Item(0);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
			luaTable2.Set(1, Option.FilterLabor);
			luaTable.Set(key, luaTable2);
			OnClickBtnFilterCallback(luaTable);
			m_FilterLuaTable = luaTable;
			m_UIData.FilterLaborIdList.Clear();
			m_UIData.FilterLaborIdList.Add((uint)Option.FilterLabor);
			_RefreshFilter();
		}
	}

	private void _RefreshFilter()
	{
		m_activeFiltering.Value = m_UIData.FilterLaborIdList.Count > 0;
		m_activeBoxInfo.Value = !m_activeFiltering.Value;
	}

	private void OnClickBtnFilterCallback(LuaTable filter)
	{
		m_FilterLuaTable = filter;
		int key = TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetData(TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(170).filterConfig).filterConfig.get_Item(0).get_Item(0);
		LuaTable luaTable = m_FilterLuaTable.Get<int, LuaTable>(key);
		m_UIData.FilterLaborIdList.Clear();
		if (luaTable != null)
		{
			for (int i = 0; i < luaTable.Length; i++)
			{
				m_UIData.FilterLaborIdList.Add(luaTable.Get<int, uint>(i + 1));
			}
		}
		RefreshData();
		RefreshUI();
	}

	private void OnRefreshPetEvent(EPetStoreEvent id, VarList args)
	{
		RefreshSinglePetBox(args.GetUlong(0));
	}

	private void RefreshSelectedPetInfo()
	{
		if (m_SelectedPetGuid == 0)
		{
			m_ModulePetInfo.PlayHideAni();
			NewOrResetTimer("WaitHide", (float _) =>
			{
				NewOrResetTimer("PlayHideAni", (float num) =>
				{
					m_activeModulePetInfoPart.Value = false;
				}, 0.167f);
			}, 0.3f);
		}
		else
		{
			StopTimer("WaitHide");
			StopTimer("PlayHideAni");
			m_activeModulePetInfoPart.Value = true;
			m_ModulePetInfo.RefreshUI(m_SelectedPetGuid);
			RefreshBottomGroup();
		}
	}

	private void RefreshRanchPetInfo()
	{
		if (m_RanchPetGuid == 0)
		{
			NewOrResetTimer("WaitHide", (float _) =>
			{
				m_moduleRanchPetInfo.Value.PlayHideAni();
				NewOrResetTimer("PlayHideAni", (float num) =>
				{
					m_activeModuleRanchPetInfo.Value = false;
				}, 0.167f);
			}, 0.3f);
		}
		else
		{
			StopTimer("WaitHide");
			StopTimer("PlayHideAni");
			m_activeModuleRanchPetInfo.Value = true;
			m_moduleRanchPetInfo.Value.RefreshUI(m_RanchPetGuid);
			RefreshBottomGroup();
		}
	}

	private void OnHomeStoreEvent(EHomeStoreEvent id, VarList args)
	{
		RefreshUI();
		EnsureRightAreaFocusAfterRemove();
	}

	private void OnChangeToggleGradeLimit(bool check)
	{
		m_UIData.FilterType = (check ? 4 : 5);
		RefreshBox();
		if (Option.OpenSource == HomePetMgrOpenSource.BUILD_STATIONED)
		{
			RefreshPetStationed();
		}
	}

	private void OnPetStationedRefresh(LTableViewCell cell)
	{
		if (m_scrollListRight.ModuleTable.TryGetCell(cell.id, out var cell2) && cell2.m_Index >= 0 && cell2.m_Index < m_UIData.StationedPetGuidListCached.Count)
		{
			OnPetStationedAdd(cell.gameObject, cell2.m_Index, arg2: false, cell2);
		}
	}

	private void OnPetStationedAdd(GameObject go, int idx, bool arg2, CellPetStationedManage cell)
	{
		if (cell.onClickPet == null)
		{
			cell.onClickPet = OnClickStationedPet;
			cell.onPointEnter = OnRanchPetPointEnter;
			cell.onPointExit = OnRanchPetPointExit;
			LuaTable luaTable = cell.scriptObject.Get<LuaTable>("bind");
			luaTable.Set("filterType", m_UIData.FilterType);
			if (Option.OpenSource == HomePetMgrOpenSource.RANCH)
			{
				luaTable.Set<string, Action<ulong>>("onPointEnter", OnRanchPetPointEnter);
				luaTable.Set<string, Action<ulong>>("onPointExit", OnRanchPetPointExit);
			}
			else if (Option.OpenSource == HomePetMgrOpenSource.BUILD_STATIONED)
			{
				luaTable.Set<string, Action<ulong>>("onPointEnter", OnBoxPetPointEnter);
				luaTable.Set<string, Action<ulong>>("onPointExit", OnBoxPetPointExit);
			}
		}
		if (idx < m_UIData.StationedPetGuidListCached.Count)
		{
			cell.SetBind("selected", m_SelectedPetGuid == m_UIData.StationedPetGuidListCached.get_Item(idx) || m_RanchPetGuid == m_UIData.StationedPetGuidListCached.get_Item(idx));
			cell.RefreshUI(m_UIData.StationedPetGuidListCached.get_Item(idx), idx, idx < m_UIData.UnlockedPetStationedNum, m_UIData.FilterType, out var _);
		}
	}

	private bool ClickIsInCd()
	{
		return m_PendingStationReqCount > 0;
	}

	private void SendStationedRequest(ulong guid, bool isStation)
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		m_PendingReqGuid = guid;
		m_PendingReqIsStation = isStation;
		m_PendingStationReqCount++;
		if (Option.OpenSource == HomePetMgrOpenSource.RANCH)
		{
			uint num = store.HomeRanchDataDic.get_Item(Option.RanchBlockId).GetSlotByGuid(guid);
			if (isStation && num == 0)
			{
				num = store.HomeRanchDataDic.get_Item(Option.RanchBlockId).GetEmptySlot(m_UIData.UnlockedPetStationedNum);
			}
			store.ReqSetProductPet(Option.RanchBlockId, num, guid, _OnStationReqEnd);
		}
		else if (isStation)
		{
			store.ReqPetStationHomeHub(guid, _OnStationReqEnd);
		}
		else
		{
			store.ReqPetExitHomeHub(guid, _OnStationReqEnd);
		}
	}

	private void OnClickStationedPet(ulong guid)
	{
		if (!ClickIsInCd())
		{
			m_SelectedPetGuid = 0uL;
			m_RanchPetGuid = 0uL;
			m_LastRemoveCellId = GetRightAreaFocusCellId();
			if (RefreshCellByGuid(guid, stationed: false))
			{
				SendStationedRequest(guid, isStation: false);
			}
			if (Option.OpenSource == HomePetMgrOpenSource.BUILD_STATIONED)
			{
				RefreshSelectedPetInfo();
			}
			else if (Option.OpenSource == HomePetMgrOpenSource.RANCH)
			{
				RefreshRanchPetInfo();
			}
			RefreshStationedPetNav();
		}
	}

	private void _OnNetCallback(int errorCode, object msgData)
	{
		_OnStationReqEnd(errorCode, msgData);
	}

	private void _OnStationReqEnd(int errorCode, object msgData)
	{
		if (!m_PageClosed)
		{
			if (m_PendingStationReqCount > 0)
			{
				m_PendingStationReqCount--;
			}
			if (errorCode > 0)
			{
				MJLog.LogError("派驻异常,code:{0},msg:{1}", errorCode, msgData);
				_RollbackPendingReq();
				RefreshUI();
			}
		}
	}

	private void _RollbackPendingReq()
	{
		ulong pendingReqGuid = m_PendingReqGuid;
		if (pendingReqGuid == 0L)
		{
			return;
		}
		if (m_PendingReqIsStation)
		{
			m_UIData.StationedPetGuidList.Remove(pendingReqGuid);
			for (int i = 0; i < m_UIData.StationedPetGuidListCached.Count; i++)
			{
				if (m_UIData.StationedPetGuidListCached.get_Item(i) == pendingReqGuid)
				{
					m_UIData.StationedPetGuidListCached.set_Item(i, 0uL);
				}
			}
			m_UIData.CurPetStationedNum = Math.Max(0, m_UIData.CurPetStationedNum - 1);
			RefreshPetBoxCell(pendingReqGuid, stationed: false);
		}
		m_PendingReqGuid = 0uL;
	}

	public override void OnPreOpen()
	{
		m_PageClosed = false;
		_InitFreeWorkPosId2UnlockCondition();
		_CalcMaxFreeWorkNum();
		InitFilter();
		if (Option.OpenSource != HomePetMgrOpenSource.RANCH)
		{
			m_ModulePetLabor.RefreshUI(Option.OpenSource, Option.RanchBlockId);
		}
		SetObjVisible();
		RefreshUI();
		_skipOnShowRefresh = true;
	}

	public override void OnClose()
	{
		m_PendingStationReqCount = 0;
		m_PageClosed = true;
		m_loopListBox.SetOnAddAction(null);
		AzurCollectionPool<List<ulong>, ulong>.Release(m_UIData.PetGuidListSorted);
		AzurCollectionPool<List<ulong>, ulong>.Release(m_UIData.StationedPetGuidList);
		AzurCollectionPool<List<ulong>, ulong>.Release(m_UIData.StationedPetGuidListCached);
		AzurCollectionPool<List<ulong>, ulong>.Release(m_UIData.LastSyncedStationedList);
		AzurCollectionPool<List<uint>, uint>.Release(m_UIData.FilterLaborIdList);
		LTableView value = m_loopListBox.Value;
		value.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Remove(value.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnPetBoxDelete));
		m_scrollListRightGridView.onCellUnuse.RemoveListener(OnPetStationedRemoved);
		ClearPendingSelect();
		AzurWorld.IntegrateMgr.TopBarModule.SetIgnoreParentLayer(bIgnore: false);
		AzurCollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Release(m_UIData.FreeWorkPosId2UnlockCondition);
		EventAdapter<EPetStoreEvent>.instance.UnregisterEvent(EPetStoreEvent.refreshSinglePet, OnRefreshPetEvent);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeHubSync, OnHomeStoreEvent);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeRanchSync, OnHomeStoreEvent);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L2, OnKeyEventPrevArea);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_R2, OnKeyEventNextArea);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_Triangle, OnKeyEventNavRewardArea);
		m_navigationBinding.OnNavAreaChangeDelegate -= OnNavAreaChange;
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnGamepadControlSchemeChange);
	}

	public override void OnShow()
	{
		if (!_skipOnShowRefresh)
		{
			SetObjVisible();
			RefreshUI();
		}
		_skipOnShowRefresh = false;
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L2, OnKeyEventPrevArea);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_R2, OnKeyEventNextArea);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_Triangle, OnKeyEventNavRewardArea);
		m_navigationBinding.OnNavAreaChangeDelegate += OnNavAreaChange;
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnGamepadControlSchemeChange);
	}

	private void OnGamepadControlSchemeChange(BaseEventArgs param)
	{
		if (InputManager.IsEnableGamePad && isOnTop && !(m_navigationBinding == null) && (!(EventSystem.current != null) || !(EventSystem.current.currentSelectedGameObject != null)))
		{
			m_navigationBinding.EnableAndSelectArea(null);
		}
	}

	private void OnClickNextBox()
	{
		m_UIData.CurBoxIndex++;
		int intVal = TDGameTable.GetData("PET_BOX_NUM").intVal;
		if (m_UIData.CurBoxIndex >= intVal)
		{
			m_UIData.CurBoxIndex = 0;
		}
		RefreshUI();
		m_listBoxPetGridView.ScrollToCellImmediate(0);
	}

	private void OnClickLastBox()
	{
		if (m_UIData.CurBoxIndex > 0)
		{
			m_UIData.CurBoxIndex--;
		}
		else
		{
			int intVal = TDGameTable.GetData("PET_BOX_NUM").intVal;
			m_UIData.CurBoxIndex = intVal - 1;
		}
		RefreshUI();
		m_listBoxPetGridView.ScrollToCellImmediate(0);
	}

	private void RefreshData()
	{
		List<ulong> list = null;
		switch (Option.OpenSource)
		{
		case HomePetMgrOpenSource.BUILD_STATIONED:
			list = StoreManager.GetStore<HomeStore>().GetHomeHubStationedPetGuidList();
			break;
		case HomePetMgrOpenSource.RANCH:
		{
			Dictionary<uint, Lens.Gameplay.UI.Home.HomeRanchProductPetInfo> productPets = StoreManager.GetStore<HomeStore>().HomeRanchDataDic.get_Item(Option.RanchBlockId).productPets;
			list = new List<ulong>(productPets.Count);
			foreach (KeyValuePair<uint, Lens.Gameplay.UI.Home.HomeRanchProductPetInfo> item3 in productPets)
			{
				list.Add(item3.Value.petGuid);
			}
			break;
		}
		}
		_ = StoreManager.GetStore<PetStore>().petGuid2RoulettteType;
		if (m_UIData.FilterLaborIdList.Count > 0)
		{
			m_UIData.PetGuidListSorted.Clear();
			Dictionary<ulong, Tuple<int, int>> tmpPetIdExp = AzurCollectionPool<Dictionary<ulong, Tuple<int, int>>, KeyValuePair<ulong, Tuple<int, int>>>.Get();
			foreach (KeyValuePair<ulong, PetData> item4 in StoreManager.GetStore<PetStore>().GetOwnPetDic())
			{
				List<laborInfo> laborInfoList = item4.Value.GetLaborInfoList();
				if (m_UIData.FilterLaborIdList.Count > 0)
				{
					bool flag = false;
					for (int i = 0; i < laborInfoList.Count; i++)
					{
						for (int j = 0; j < m_UIData.FilterLaborIdList.Count; j++)
						{
							if (laborInfoList.get_Item(i).laborId == m_UIData.FilterLaborIdList.get_Item(j))
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							break;
						}
					}
					if (!flag)
					{
						continue;
					}
				}
				if (laborInfoList.Count > 0)
				{
					List<laborInfo> list2 = new List<laborInfo>(laborInfoList);
					list2.Sort((laborInfo a, laborInfo b) => a.laborGrade.CompareTo(b.laborGrade));
					for (int num = list2.Count - 1; num >= 0; num--)
					{
						if (m_UIData.FilterLaborIdList.Contains(list2.get_Item(num).laborId))
						{
							laborInfo laborInfo2 = list2.get_Item(num);
							tmpPetIdExp.Add(item4.Value.guid, new Tuple<int, int>((int)laborInfo2.laborId, (int)laborInfo2.laborGrade));
							break;
						}
					}
				}
				m_UIData.PetGuidListSorted.Add(item4.Key);
			}
			m_UIData.PetGuidListSorted.Sort((ulong a, ulong b) =>
			{
				if (!tmpPetIdExp.ContainsKey(a) || !tmpPetIdExp.ContainsKey(b))
				{
					return 0;
				}
				tmpPetIdExp.get_Item(a).Deconstruct(out var item, out var item2);
				int num7 = item;
				int num8 = item2;
				tmpPetIdExp.get_Item(b).Deconstruct(out item2, out item);
				int num9 = item2;
				int num10 = item;
				return (num8 != num10) ? (num10 - num8) : (num7 - num9);
			});
			m_activeFilterEmpty.Value = m_UIData.PetGuidListSorted.Count == 0;
			AzurCollectionPool<Dictionary<ulong, Tuple<int, int>>, KeyValuePair<ulong, Tuple<int, int>>>.Release(tmpPetIdExp);
		}
		else
		{
			m_activeFilterEmpty.Value = false;
			m_UIData.PetGuidListSorted.Clear();
			int intVal = TDGameTable.GetData("PET_BOX_LIMIT").intVal;
			for (int num2 = 0; num2 < intVal; num2++)
			{
				m_UIData.PetGuidListSorted.Add(0uL);
			}
			m_UIData.CurBoxName = StoreManager.GetStore<PetStore>().petBoxNameDict.get_Item((uint)m_UIData.CurBoxIndex);
			foreach (KeyValuePair<uint, ulong> item5 in StoreManager.GetStore<PetStore>().petBoxDict[(uint)m_UIData.CurBoxIndex].Value)
			{
				if (item5.Key < m_UIData.PetGuidListSorted.Count)
				{
					m_UIData.PetGuidListSorted.set_Item((int)item5.Key, item5.Value);
				}
			}
		}
		_ = m_UIData;
		m_UIData.CurPetStationedNum = list.Count;
		m_UIData.StationedPetGuidList.Clear();
		m_UIData.StationedPetGuidList.AddRange(list);
		m_UIData.UnlockedPetStationedNum = GetUnlockedPetStationedNum();
		m_UIData.LastSyncedStationedList.Clear();
		m_UIData.LastSyncedStationedList.AddRange(list);
		bool flag2 = m_PendingStationReqCount > 0 && m_PendingReqGuid != 0;
		for (int num3 = 0; num3 < m_UIData.StationedPetGuidListCached.Count; num3++)
		{
			ulong num4 = m_UIData.StationedPetGuidListCached.get_Item(num3);
			if (num4 != 0L && (!flag2 || num4 != m_PendingReqGuid) && !m_UIData.StationedPetGuidList.Contains(num4))
			{
				m_UIData.StationedPetGuidListCached.set_Item(num3, 0uL);
			}
		}
		for (int num5 = 0; num5 < m_UIData.MaxPetStationedNum; num5++)
		{
			if (num5 >= m_UIData.StationedPetGuidListCached.Count)
			{
				m_UIData.StationedPetGuidListCached.Add(0uL);
			}
		}
		foreach (ulong stationedPetGuid in m_UIData.StationedPetGuidList)
		{
			if (m_UIData.StationedPetGuidListCached.Contains(stationedPetGuid))
			{
				continue;
			}
			for (int num6 = 0; num6 < m_UIData.MaxPetStationedNum && num6 < m_UIData.StationedPetGuidListCached.Count; num6++)
			{
				if (m_UIData.StationedPetGuidListCached.get_Item(num6) == 0L)
				{
					m_UIData.StationedPetGuidListCached.set_Item(num6, stationedPetGuid);
					break;
				}
			}
		}
	}

	private void RefreshUI()
	{
		_RefreshFilter();
		RefreshData();
		RefreshPetStationedPart();
		RefreshPetBoxPart();
		RefreshSelectedPetInfo();
		RefreshRanchPetInfo();
		if (Option.OpenSource == HomePetMgrOpenSource.RANCH)
		{
			m_moduleRewardPreview.Value.RefreshView(Option.RanchBlockId, m_UIData.StationedPetGuidList, preview: true);
		}
		else
		{
			m_ModulePetLabor.RefreshUI(Option.OpenSource, Option.RanchBlockId);
		}
	}

	private bool RefreshCellByGuid(ulong guid, bool stationed)
	{
		int num = -1;
		if (stationed)
		{
			if (m_UIData.StationedPetGuidList.Contains(guid))
			{
				return false;
			}
			for (int i = 0; i < m_UIData.StationedPetGuidListCached.Count; i++)
			{
				if (m_UIData.StationedPetGuidListCached.get_Item(i) == guid)
				{
					m_UIData.StationedPetGuidListCached.set_Item(i, 0uL);
				}
			}
			for (int j = 0; j < m_UIData.StationedPetGuidListCached.Count; j++)
			{
				if (m_UIData.StationedPetGuidListCached.get_Item(j) == 0L)
				{
					num = j;
					break;
				}
			}
		}
		else
		{
			if (!m_UIData.StationedPetGuidList.Contains(guid) && !m_UIData.StationedPetGuidListCached.Contains(guid))
			{
				return false;
			}
			for (int k = 0; k < m_UIData.StationedPetGuidListCached.Count; k++)
			{
				if (m_UIData.StationedPetGuidListCached.get_Item(k) == guid)
				{
					num = k;
					break;
				}
			}
		}
		if (num < 0)
		{
			return false;
		}
		if (stationed)
		{
			m_UIData.StationedPetGuidListCached.set_Item(num, guid);
			m_UIData.StationedPetGuidList.Add(guid);
			m_scrollListRightGridView.RefreshItemByIndex(num);
			m_scrollListRightGridView.ScrollToShowCell(num, 1000f, 1);
		}
		else if (num < m_UIData.StationedPetGuidListCached.Count)
		{
			m_UIData.StationedPetGuidList.Remove(guid);
			m_UIData.StationedPetGuidListCached.set_Item(num, 0uL);
			m_scrollListRightGridView.RefreshItemByIndex(num);
		}
		RefreshPetBoxCell(guid, stationed);
		return true;
	}

	private void RefreshPetStationedPart()
	{
		m_textPetCurNum.Value = $"{m_UIData.StationedPetGuidList.Count}";
		m_textPetMaxNum.Value = $"/{m_UIData.UnlockedPetStationedNum}";
		if (m_scrollListRight.Count != m_UIData.UnlockedPetStationedNum)
		{
			m_scrollListRight.Count = m_UIData.UnlockedPetStationedNum;
			return;
		}
		IReadOnlyList<LTableViewCell> usingCells = m_scrollListRightGridView.usingCells;
		Dictionary<GameObject, CellPetStationedManage> cells = m_scrollListRight.ModuleTable.GetCells();
		for (int i = 0; i < usingCells.Count; i++)
		{
			LTableViewCell lTableViewCell = usingCells.get_Item(i);
			int id = lTableViewCell.id;
			if (id >= 0 && id < m_UIData.StationedPetGuidListCached.Count && cells.TryGetValue(lTableViewCell.gameObject, out var value))
			{
				ulong num = m_UIData.StationedPetGuidListCached.get_Item(id);
				if (value.m_Guid != num || value.m_Index != id)
				{
					value.RefreshUI(num, id, id < m_UIData.UnlockedPetStationedNum, m_UIData.FilterType, out var _);
				}
			}
		}
	}

	private void RefreshPetStationed()
	{
		IReadOnlyList<LTableViewCell> usingCells = m_scrollListRightGridView.usingCells;
		Dictionary<GameObject, CellPetStationedManage> cells = m_scrollListRight.ModuleTable.GetCells();
		for (int i = 0; i < usingCells.Count; i++)
		{
			LTableViewCell lTableViewCell = usingCells.get_Item(i);
			int id = lTableViewCell.id;
			if (id >= 0 && id < m_UIData.StationedPetGuidListCached.Count && cells.TryGetValue(lTableViewCell.gameObject, out var value))
			{
				value.SetBind("filterType", m_UIData.FilterType);
				value.RefreshUI(m_UIData.StationedPetGuidListCached.get_Item(id), id, id < m_UIData.UnlockedPetStationedNum, m_UIData.FilterType, out var _);
			}
		}
	}

	private void RefreshPetBoxPart()
	{
		if (Option.OpenSource == HomePetMgrOpenSource.RANCH)
		{
			m_UIData.FilterType = 6;
			m_activeToggleGradeLimit.Value = false;
		}
		else
		{
			m_activeToggleGradeLimit.Value = false;
			m_toggleGradeLimit.Value = m_UIData.FilterType == 4;
		}
		RefreshBox();
	}

	private int GetBoxCount()
	{
		return (m_UIData.PetGuidListSorted.Count + 20 - 1) / 20;
	}

	private int CaculateRealIndex(int snapIndex)
	{
		int boxCount = GetBoxCount();
		if (snapIndex < 0)
		{
			int num = math.abs(snapIndex) % boxCount;
			if (num == 0)
			{
				num = boxCount;
			}
			return boxCount - num;
		}
		return snapIndex % boxCount;
	}

	private void OnPetBoxAdd(GameObject go, int index, bool isAn, string type)
	{
		int index2 = CaculateRealIndex(index);
		CellPetBox cellPetBox = m_PetBoxTable.Spawn(go, index2);
		if (cellPetBox.OnClickPetInPetBox == null)
		{
			cellPetBox.OnPreOpen();
			cellPetBox.OnClickPetInPetBox = OnClickPetInPetBox;
			LuaTable luaTable = cellPetBox.scriptObject.Get<LuaTable>("bind");
			luaTable.Set("OnClickPetInPetBox", cellPetBox.OnClickPetInPetBox);
			luaTable.Set<string, Action<ulong>>("OnRemoveClickPetInPetBox", OnRemoveClickPetInPetBox);
			if (Option.OpenSource == HomePetMgrOpenSource.BUILD_STATIONED)
			{
				luaTable.Set<string, Action<ulong>>("OnPointEnter", OnBoxPetPointEnter);
				luaTable.Set<string, Action<ulong>>("OnPointExit", OnBoxPetPointExit);
			}
			else
			{
				luaTable.Set<string, Action<ulong>>("OnPointEnter", OnRanchPetPointEnter);
				luaTable.Set<string, Action<ulong>>("OnPointExit", OnRanchPetPointExit);
			}
		}
		m_curBoxName.Value = TDWordsTable.GetValue("ui_homecenter_petbox");
		cellPetBox.RefreshUI(m_UIData.PetGuidListSorted, index2, m_UIData.FilterType);
	}

	private void RefreshPetBoxCell(ulong petGuid, bool stationed, bool nothingChanged = false)
	{
		CellPetBox value = m_cellPetBox.Value;
		value.scriptObject.Get<LuaTable>("bind");
		value.scriptObject.DoAction("refreshSinglePetStationed", petGuid, stationed, nothingChanged, LuaCallMode.Self);
	}

	private void RefreshSinglePetBox(ulong guid)
	{
		NewOrResetTimer("delaySinglePetRefresh", (float _) =>
		{
			m_cellPetBox.Value.RefreshSinglePet(guid);
		}, 0.05f);
	}

	private void RefreshPetBox()
	{
		CellPetBox cell = m_cellPetBox.Value;
		if (cell.OnClickPetInPetBox == null)
		{
			cell.OnPreOpen();
			cell.OnClickPetInPetBox = OnClickPetInPetBox;
			LuaTable luaTable = cell.scriptObject.Get<LuaTable>("bind");
			luaTable.Set("OnClickPetInPetBox", cell.OnClickPetInPetBox);
			luaTable.Set<string, Action<ulong>>("OnRemoveClickPetInPetBox", OnRemoveClickPetInPetBox);
			if (Option.OpenSource == HomePetMgrOpenSource.BUILD_STATIONED)
			{
				luaTable.Set<string, Action<ulong>>("OnPointEnter", OnBoxPetPointEnter);
				luaTable.Set<string, Action<ulong>>("OnPointExit", OnBoxPetPointExit);
			}
			else
			{
				luaTable.Set<string, Action<ulong>>("OnPointEnter", OnRanchPetPointEnter);
				luaTable.Set<string, Action<ulong>>("OnPointExit", OnRanchPetPointExit);
			}
		}
		if (m_UIData.FilterLaborIdList.Count == 0)
		{
			m_activeLastBox.Value = true;
			m_activeNextBox.Value = true;
			m_curBoxName.Value = m_UIData.CurBoxName;
			m_aniBtnFilter.SetBool("On", value: false);
		}
		else
		{
			m_aniBtnFilter.SetBool("On", value: true);
			m_activeLastBox.Value = false;
			m_activeNextBox.Value = false;
			m_curBoxName.Value = TDWordsTable.GetValue("ui_homecenter_petbox_filter");
		}
		NewOrResetTimer("delayRefresh", (float _) =>
		{
			cell.RefreshUI(m_UIData.PetGuidListSorted, (m_UIData.FilterLaborIdList.Count > 0) ? (-m_UIData.FilterLaborIdList.Count) : m_UIData.CurBoxIndex, m_UIData.FilterType);
			ReApplyNav();
		});
	}

	private void OnRemoveClickPetInPetBox(ulong guid)
	{
		if (!ClickIsInCd())
		{
			m_SelectedPetGuid = 0uL;
			m_RanchPetGuid = 0uL;
			bool flag = RefreshCellByGuid(guid, stationed: false);
			switch (Option.OpenSource)
			{
			case HomePetMgrOpenSource.BUILD_STATIONED:
				RefreshSelectedPetInfo();
				break;
			case HomePetMgrOpenSource.RANCH:
				RefreshSelectedPetInfo();
				break;
			}
			if (flag)
			{
				SendStationedRequest(guid, isStation: false);
			}
			RefreshBottomGroup("Outside-dispatch");
		}
	}

	private void OnRanchPetPointEnter(ulong guid)
	{
		m_RanchPetGuid = guid;
		RefreshRanchPetInfo();
	}

	private void OnRanchPetPointExit(ulong guid)
	{
		m_RanchPetGuid = 0uL;
		RefreshRanchPetInfo();
	}

	private void OnBoxPetPointEnter(ulong guid)
	{
		m_SelectedPetGuid = guid;
		RefreshSelectedPetInfo();
	}

	private void OnBoxPetPointExit(ulong guid)
	{
		m_SelectedPetGuid = 0uL;
		RefreshSelectedPetInfo();
	}

	private void OnClickPetInPetBox(ulong guid)
	{
		if (ClickIsInCd())
		{
			return;
		}
		if (m_UIData.CurPetStationedNum >= m_UIData.UnlockedPetStationedNum)
		{
			m_SelectedPetGuid = 0uL;
			m_RanchPetGuid = 0uL;
			RefreshPetBoxCell(guid, stationed: false, nothingChanged: true);
			RefreshSelectedPetInfo();
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.Get((Option.OpenSource == HomePetMgrOpenSource.RANCH) ? "notice_moduleHomePasturePet" : "notice_moduleHomeCenterPet"));
			return;
		}
		PetStore store = StoreManager.GetStore<PetStore>();
		HomeStore hs = StoreManager.GetStore<HomeStore>();
		if (!store.petDic.TryGetValue(guid, out var pd))
		{
			return;
		}
		string text = string.Empty;
		bool flag = StoreManager.GetStore<PetStore>().petGuid2RoulettteType.TryGetValue(pd.guid, out var value);
		if (pd.workStatus == PetStationedWorkStatusType.PswstRanchWork)
		{
			text = TDWordsTable.GetValue("notice_homecenter_manage_04");
		}
		else if (pd.workStatus != PetStationedWorkStatusType.PswstNone)
		{
			text = TDWordsTable.GetValue("notice_homecenter_manage_05");
		}
		else if (flag && value == 1)
		{
			text = TDWordsTable.GetValue("notice_homecenter_manage_01");
		}
		else if (pd.roulettePos != 0)
		{
			text = TDWordsTable.GetValue("notice_homecenter_manage_03");
		}
		else if (pd.heroId != 0)
		{
			text = TDWordsTable.GetValue("notice_homecenter_manage_02");
		}
		else if (pd.showBuildGuid != 0)
		{
			text = TDWordsTable.GetValue("ui_homecenter_pethome_state_showing1");
		}
		if (!string.IsNullOrEmpty(text))
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = text;
			pageCommonTipParams.cancelCallback = () =>
			{
				m_RanchPetGuid = 0uL;
				m_SelectedPetGuid = 0uL;
				RefreshPetBoxCell(guid, stationed: false, nothingChanged: true);
				RefreshSelectedPetInfo();
			};
			pageCommonTipParams.confirmCallback = () =>
			{
				if (Option.OpenSource == HomePetMgrOpenSource.BUILD_STATIONED)
				{
					m_SelectedPetGuid = guid;
				}
				else if (Option.OpenSource == HomePetMgrOpenSource.RANCH)
				{
					m_RanchPetGuid = guid;
				}
				if (!RefreshCellByGuid(guid, stationed: true))
				{
					RefreshUI();
				}
				else
				{
					m_UIData.CurPetStationedNum++;
					if (Option.OpenSource == HomePetMgrOpenSource.BUILD_STATIONED)
					{
						if (pd.workStatus == PetStationedWorkStatusType.PswstRanchWork)
						{
							uint slotByGuid = StoreManager.GetStore<HomeStore>().HomeRanchDataDic.get_Item(Option.RanchBlockId).GetSlotByGuid(guid);
							m_PendingReqGuid = guid;
							m_PendingReqIsStation = true;
							m_PendingStationReqCount += 2;
							hs.ReqSetProductPet(Option.RanchBlockId, slotByGuid, guid, (int errorCode, object msgData) =>
							{
								if (m_PendingStationReqCount > 0)
								{
									m_PendingStationReqCount--;
								}
								if (errorCode > 0)
								{
									MJLog.LogError("派驻异常,code:{0},msg:{1}", errorCode, msgData);
									_RollbackPendingReq();
								}
								hs.ReqPetStationHomeHub(guid, _OnStationReqEnd);
							});
						}
						else
						{
							SendStationedRequest(guid, isStation: true);
						}
					}
					else if (Option.OpenSource == HomePetMgrOpenSource.RANCH)
					{
						SendStationedRequest(guid, isStation: true);
					}
					RefreshSelectedPetInfo();
				}
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
			return;
		}
		if (Option.OpenSource == HomePetMgrOpenSource.BUILD_STATIONED)
		{
			m_SelectedPetGuid = guid;
		}
		else if (Option.OpenSource == HomePetMgrOpenSource.RANCH)
		{
			m_RanchPetGuid = guid;
		}
		if (!RefreshCellByGuid(guid, stationed: true))
		{
			RefreshUI();
			return;
		}
		m_UIData.CurPetStationedNum++;
		if (Option.OpenSource == HomePetMgrOpenSource.BUILD_STATIONED)
		{
			SendStationedRequest(guid, isStation: true);
		}
		else if (Option.OpenSource == HomePetMgrOpenSource.RANCH)
		{
			SendStationedRequest(guid, isStation: true);
		}
		RefreshSelectedPetInfo();
	}

	private void RefreshBox()
	{
		RefreshPetBox();
	}

	private int GetUnlockedPetStationedNum()
	{
		return Option.OpenSource switch
		{
			HomePetMgrOpenSource.BUILD_STATIONED => TDGameTable.QueryInt(ConstType.HOME_KIBO_WORK_MANAGE_POSITION) + HomeUtil.GetBasicCountByHomeLevel(EHomeLevelPropertyType.WorkerMax), 
			HomePetMgrOpenSource.RANCH => TDBaseTable<TDHomeRanchTable, TDHomeRanch, int>.GetData((int)StoreManager.GetStore<HomeStore>().HomeRanchDataDic.get_Item(Option.RanchBlockId).lv).petLimit + HomeUtil.GetBasicCountByHomeLevel(EHomeLevelPropertyType.PastureWokerMax), 
			_ => 0, 
		};
	}

	private void _InitFreeWorkPosId2UnlockCondition()
	{
		m_UIData.FreeWorkPosId2UnlockCondition = AzurCollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Get();
	}

	private void _CalcMaxFreeWorkNum()
	{
		m_UIData.MaxPetStationedNum = TDGameTable.QueryInt(ConstType.HOME_KIBO_WORK_MANAGE_POSITION);
		switch (Option.OpenSource)
		{
		case HomePetMgrOpenSource.BUILD_STATIONED:
			m_UIData.MaxPetStationedNum += HomeUtil.GetBasicCountByHomeLevel(EHomeLevelPropertyType.WorkerMax);
			break;
		case HomePetMgrOpenSource.RANCH:
			m_UIData.MaxPetStationedNum += HomeUtil.GetBasicCountByHomeLevel(EHomeLevelPropertyType.PastureWokerMax);
			break;
		}
	}

	private bool _FindPet(uint needLaborType, out int box, out ulong petGuid)
	{
		box = int.MaxValue;
		petGuid = ulong.MaxValue;
		int num = int.MaxValue;
		ulong num2 = ulong.MaxValue;
		bool flag = false;
		int intVal = TDGameTable.GetData("PET_BOX_NUM").intVal;
		Dictionary<ulong, PetData> petDic = StoreManager.GetStore<PetStore>().petDic;
		Dictionary<ulong, uint> petGuid2RoulettteType = StoreManager.GetStore<PetStore>().petGuid2RoulettteType;
		for (int i = 0; i < intVal; i++)
		{
			foreach (KeyValuePair<uint, ulong> item in StoreManager.GetStore<PetStore>().petBoxDict[(uint)i].Value)
			{
				if (item.Key < m_UIData.PetGuidListSorted.Count && petDic.TryGetValue(item.Value, out var value) && value.GetLaborInfoList().Find((laborInfo v) => v.laborId == needLaborType) != null)
				{
					if (!value.IsInMountRoulette() && value.heroId == 0 && !value.IsInCanteen() && !petGuid2RoulettteType.ContainsKey(item.Value) && (value.workStatus == PetStationedWorkStatusType.PswstNone || value.workStatus == PetStationedWorkStatusType.PswstCenter))
					{
						box = i;
						petGuid = value.guid;
						return true;
					}
					if (!flag)
					{
						flag = true;
						num = i;
						num2 = value.guid;
					}
				}
			}
		}
		if (flag)
		{
			box = num;
			petGuid = num2;
			return true;
		}
		return false;
	}

	public override bool CheckCanFindTargetCellItem(int guideSerializeId, int guideParam)
	{
		if (guideSerializeId != 10)
		{
			return false;
		}
		if (!_FindPet((uint)guideParam, out var box, out var petGuid))
		{
			return false;
		}
		m_GuidePetGuid = petGuid;
		m_UIData.CurBoxIndex = box;
		RefreshUI();
		return true;
	}

	public override GameObject FindTargetCellItem(int guideSerializeId, int guideParam)
	{
		if (guideSerializeId != 10)
		{
			return null;
		}
		return m_cellPetBox.Value.GetGameObjectByGuid(m_GuidePetGuid);
	}

	private void OnKeyEventPrevArea(bool isPress)
	{
		UIPageAreaStateMachine.instance.RequireSwitchArea(name, "Left", isReplace: true);
	}

	private LTableViewCell FindRightGridCell(Transform child)
	{
		LTableViewCell lTableViewCell = child.GetComponentInParent<LTableViewCell>();
		while ((bool)lTableViewCell && lTableViewCell.transform.parent != m_scrollListRightGridView.content)
		{
			lTableViewCell = (lTableViewCell.transform.parent ? lTableViewCell.transform.parent.GetComponentInParent<LTableViewCell>() : null);
		}
		return lTableViewCell;
	}

	private void OnKeyEventNextArea(bool isPress)
	{
		bool flag = false;
		for (int i = 0; i < m_UIData.StationedPetGuidListCached.Count; i++)
		{
			if (m_UIData.StationedPetGuidListCached.get_Item(i) != 0L)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			int num = Mathf.Clamp(GetRightAreaLastFocusCellId(), 0, Mathf.Max(0, m_scrollListRight.Count - 1));
			if (!IsRightCellInstantiated(num))
			{
				m_scrollListRightGridView.ScrollToCellImmediate(num);
			}
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "Right", isReplace: true);
			if (m_navigationBinding.currentAreaName == "Right" && !SelectRightCellSelectable(num) && m_scrollListRightGridView.usingCells.Count > 0)
			{
				SelectRightCellSelectable(m_scrollListRightGridView.usingCells.get_Item(0).id);
			}
		}
	}

	private int GetRightAreaLastFocusCellId()
	{
		GameObject gameObject = m_navigationBinding.FindAreaByName("Right")?.CurrentSelectableObj;
		if ((bool)gameObject && gameObject.activeInHierarchy)
		{
			LTableViewCell lTableViewCell = FindRightGridCell(gameObject.transform);
			if ((bool)lTableViewCell)
			{
				return lTableViewCell.id;
			}
		}
		return 0;
	}

	private bool IsRightCellInstantiated(int cellId)
	{
		IReadOnlyList<LTableViewCell> usingCells = m_scrollListRightGridView.usingCells;
		for (int i = 0; i < usingCells.Count; i++)
		{
			if (usingCells.get_Item(i).id == cellId)
			{
				return true;
			}
		}
		return false;
	}

	private bool SelectRightCellSelectable(int cellId)
	{
		foreach (LTableViewCell usingCell in m_scrollListRightGridView.usingCells)
		{
			if (usingCell.id != cellId)
			{
				continue;
			}
			LSelectable[] componentsInChildren = usingCell.GetComponentsInChildren<LSelectable>(includeInactive: true);
			foreach (LSelectable lSelectable in componentsInChildren)
			{
				if (lSelectable.ShouldBeManaged() && lSelectable.isActiveAndEnabled && lSelectable.interactable)
				{
					bool autoSubmitAfterNavigate = lSelectable.AutoSubmitAfterNavigate;
					lSelectable.SetAutoSubmitAfterNavigate(isEnabled: false);
					UINavigationBinding.NavigationArea navigationArea = ((m_navigationBinding != null) ? m_navigationBinding.FindAreaByName("Right") : null);
					if (navigationArea != null)
					{
						navigationArea.SelectChildSuppressAutoScroll(lSelectable);
					}
					else
					{
						lSelectable.Select();
					}
					lSelectable.SetAutoSubmitAfterNavigate(autoSubmitAfterNavigate);
					return true;
				}
			}
			return false;
		}
		return false;
	}

	private void OnKeyEventNavRewardArea(bool isPress)
	{
		if (m_moduleRewardPreview.Value.GetNumOfRewards() != 0)
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "Reward");
		}
	}

	private void ReApplyNav()
	{
		if (m_navigationBinding.currentAreaName == "Left")
		{
			m_navigationBinding.DisableAllArea();
			m_navigationBinding.SelectArea("Left");
		}
	}

	private void RefreshStationedPetNav()
	{
		bool flag = false;
		for (int i = 0; i < m_UIData.StationedPetGuidListCached.Count; i++)
		{
			if (m_UIData.StationedPetGuidListCached.get_Item(i) != 0L)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			m_navigationBinding.SelectArea(null);
			EnsureRightAreaFocusAfterRemove();
			return;
		}
		UIPageAreaStateMachine.instance.RequireSwitchArea(name, "Left", isReplace: true);
		GameObject gameObject = EventSystem.current?.currentSelectedGameObject;
		if (!(gameObject == null) && gameObject.activeInHierarchy)
		{
			return;
		}
		m_navigationBinding.SelectArea("Right");
		int num = ((m_LastRemoveCellId >= 0) ? m_LastRemoveCellId : 0);
		if (!IsRightCellInstantiated(num))
		{
			m_scrollListRightGridView.ScrollToCellImmediate(num);
		}
		if (!SelectRightCellSelectable(num))
		{
			IReadOnlyList<LTableViewCell> usingCells = m_scrollListRightGridView.usingCells;
			if (usingCells.Count == 0 || !SelectRightCellSelectable(usingCells.get_Item(0).id))
			{
				TrySelectRightCellWhenReady(num);
			}
		}
	}

	private int GetRightAreaFocusCellId()
	{
		GameObject gameObject = EventSystem.current?.currentSelectedGameObject;
		if ((bool)gameObject && gameObject.activeInHierarchy)
		{
			LTableViewCell lTableViewCell = FindRightGridCell(gameObject.transform);
			if ((bool)lTableViewCell)
			{
				return lTableViewCell.id;
			}
		}
		return GetRightAreaLastFocusCellId();
	}

	private void EnsureRightAreaFocusAfterRemove()
	{
		if (m_navigationBinding.currentAreaName != "Right" || !InputManager.IsEnableGamePad)
		{
			return;
		}
		GameObject gameObject = EventSystem.current?.currentSelectedGameObject;
		if (gameObject != null && gameObject.activeInHierarchy)
		{
			return;
		}
		int num = ((m_LastRemoveCellId >= 0) ? m_LastRemoveCellId : GetRightAreaLastFocusCellId());
		int num2 = -1;
		for (int i = 0; i < m_UIData.StationedPetGuidListCached.Count; i++)
		{
			int num3 = num + i;
			if (num3 < m_UIData.StationedPetGuidListCached.Count && m_UIData.StationedPetGuidListCached.get_Item(num3) != 0L)
			{
				num2 = num3;
				break;
			}
			int num4 = num - i;
			if (num4 >= 0 && m_UIData.StationedPetGuidListCached.get_Item(num4) != 0L)
			{
				num2 = num4;
				break;
			}
		}
		if (num2 < 0)
		{
			return;
		}
		if (!IsRightCellInstantiated(num2))
		{
			m_scrollListRightGridView.ScrollToCellImmediate(num2);
		}
		if (!SelectRightCellSelectable(num2))
		{
			IReadOnlyList<LTableViewCell> usingCells = m_scrollListRightGridView.usingCells;
			if (usingCells.Count == 0 || !SelectRightCellSelectable(usingCells.get_Item(0).id))
			{
				TrySelectRightCellWhenReady(num2);
			}
		}
	}

	private void TrySelectRightCellWhenReady(int cellId)
	{
		m_PendingSelectCellId = cellId;
		LGridView scrollListRightGridView = m_scrollListRightGridView;
		scrollListRightGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(scrollListRightGridView.cellOnUseDelegate, new CellOnUseDelegate(OnPendingSelectCellReady));
		LGridView scrollListRightGridView2 = m_scrollListRightGridView;
		scrollListRightGridView2.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(scrollListRightGridView2.cellOnUseDelegate, new CellOnUseDelegate(OnPendingSelectCellReady));
		LGridView scrollListRightGridView3 = m_scrollListRightGridView;
		scrollListRightGridView3.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(scrollListRightGridView3.refreshCellsFinish, new RefreshCellsFinish(OnPendingSelectFinish));
		LGridView scrollListRightGridView4 = m_scrollListRightGridView;
		scrollListRightGridView4.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(scrollListRightGridView4.refreshCellsFinish, new RefreshCellsFinish(OnPendingSelectFinish));
	}

	private void OnPendingSelectCellReady(LTableViewCell cell, bool isStart, bool isReload)
	{
		if (!(cell == null) && cell.id == m_PendingSelectCellId && m_navigationBinding.currentAreaName == "Right" && SelectRightCellSelectable(cell.id))
		{
			ClearPendingSelect();
		}
	}

	private void OnPendingSelectFinish()
	{
		if (m_PendingSelectCellId >= 0 && m_navigationBinding.currentAreaName == "Right" && SelectRightCellSelectable(m_PendingSelectCellId))
		{
			ClearPendingSelect();
		}
	}

	private void ClearPendingSelect()
	{
		LGridView scrollListRightGridView = m_scrollListRightGridView;
		scrollListRightGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(scrollListRightGridView.cellOnUseDelegate, new CellOnUseDelegate(OnPendingSelectCellReady));
		LGridView scrollListRightGridView2 = m_scrollListRightGridView;
		scrollListRightGridView2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(scrollListRightGridView2.refreshCellsFinish, new RefreshCellsFinish(OnPendingSelectFinish));
		m_PendingSelectCellId = -1;
	}

	private string GetGroupNameByCurrentPet()
	{
		ulong item = ((Option.OpenSource == HomePetMgrOpenSource.BUILD_STATIONED) ? m_SelectedPetGuid : m_RanchPetGuid);
		string result = "Outside-dispatch";
		if (!m_UIData.StationedPetGuidList.Contains(item))
		{
			return result;
		}
		return "Outside-recall";
	}

	private void OnNavAreaChange(string newNavArea)
	{
		switch (newNavArea)
		{
		default:
			return;
		case "Reward":
			m_bottomInfoArgs.changeGroupName = "Reward";
			break;
		case "Left":
		case "Right":
			m_bottomInfoArgs.changeGroupName = GetGroupNameByCurrentPet();
			break;
		}
		if ((bool)inputActionBinding)
		{
			inputActionBinding.SetBottomCutsGroupInitName(m_bottomInfoArgs.changeGroupName, newNavArea, bDispatchEvent: true);
		}
	}

	private void RefreshBottomGroup(string specificGroupName = null)
	{
		if (string.IsNullOrEmpty(specificGroupName))
		{
			string changeGroupName = m_bottomInfoArgs.changeGroupName;
			if (!(changeGroupName == "Outside-dispatch") && !(changeGroupName == "Outside-recall"))
			{
				return;
			}
			m_bottomInfoArgs.changeGroupName = GetGroupNameByCurrentPet();
		}
		else
		{
			m_bottomInfoArgs.changeGroupName = specificGroupName;
		}
		if ((bool)inputActionBinding && (bool)m_navigationBinding)
		{
			inputActionBinding.SetBottomCutsGroupInitName(m_bottomInfoArgs.changeGroupName, m_navigationBinding.currentAreaName, bDispatchEvent: true);
		}
	}
}
