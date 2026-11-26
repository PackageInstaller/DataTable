using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.SortFilter;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.Tools.RuntimeInspectorNamespace;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class moduleCommonTeamEdit : UIModule
{
	protected const string GO_PET_BOX = "go_petBox";

	protected const string BTN_NEXT = "btn_next";

	protected const string BTN_LAST = "btn_last";

	protected const string GO_HERO_BOX = "go_heroBox";

	protected const string LIST_HERO_BOX = "list_heroBox";

	protected const string TXT_HOUSE_NAME = "txt_houseName";

	protected const string BTN_CLOSE = "btn_close";

	protected const string POS_HERO_DRAG = "pos_heroDrag";

	protected const string GO_IMG_HERO_DRAG = "go_imgHeroDrag";

	protected const string POS_PET_DRAG = "pos_petDrag";

	protected const string GO_IMG_PET_DRAG = "go_imgPetDrag";

	protected const string BTN_SHOW_DETAIL = "btn_showDetail";

	protected const string ACTIVE_C_SHARP_SORT_FILTER = "activeCSharpSortFilter";

	protected const string ACTIVE_LUA_SORT_FILTER = "activeLuaSortFilter";

	protected const string ACTIVE_BLUR_BACKGROUND_SETTING = "activeBlurBackgroundSetting";

	protected const string GO_BTN_LAST = "go_btn_last";

	protected const string GO_BTN_NEXT = "go_btn_next";

	protected const string FILTER_PET_BOX = "filterPetBox";

	protected const string GO_FILTER_PET_BOX = "go_filterPetBox";

	protected const string GO_LIST_PET_BOX = "go_list_petBox";

	protected const string MODULE_SWITCH_NAME = "moduleSwitchName";

	protected const string GO_BTN_SHOW_DETAIL = "go_btn_showDetail";

	protected const string BTN_RETURN_OBJ = "btn_return_obj";

	protected GameObjectBinderWrapBool m_goPetBox;

	protected LButtonBinderWrap<UnityAction> m_btnNext;

	protected LButtonBinderWrap<UnityAction> m_btnLast;

	protected GameObjectBinderWrapBool m_goHeroBox;

	protected LGridViewBinderModuleWrap<CellIconUnit> m_listHeroBox;

	protected LTextMeshProUGUIBinderWrap<string> m_txtHouseName;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected RectTransformBinderWrapVector2 m_posHeroDrag;

	protected GameObjectBinderWrapBool m_goImgHeroDrag;

	protected RectTransformBinderWrapVector2 m_posPetDrag;

	protected GameObjectBinderWrapBool m_goImgPetDrag;

	protected LButtonBinderWrap<UnityAction> m_btnShowDetail;

	protected GameObjectBinderWrapBool m_activeCSharpSortFilter;

	protected GameObjectBinderWrapBool m_activeLuaSortFilter;

	protected GameObjectBinderWrapBool m_activeBlurBackgroundSetting;

	protected GameObjectBinderWrapBool m_goBtnLast;

	protected GameObjectBinderWrapBool m_goBtnNext;

	protected UIBindingBinderWrap<cellCommonPetBox> m_filterPetBox;

	protected GameObjectBinderWrapBool m_goFilterPetBox;

	protected GameObjectBinderWrapBool m_goListPetBox;

	protected UIBindingBinderWrap<ModuleSwitchName> m_moduleSwitchName;

	protected GameObjectBinderWrapBool m_goBtnShowDetail;

	protected GameObjectBinderWrapBool m_btnReturnObj;

	protected const string RECT_MODULE_SORT_FILTER_BLACK_C_SHARP = "rect_moduleSortFilterBlackCSharp";

	protected const string MODULE_SORT_FILTER_BLACK = "moduleSortFilterBlack";

	protected const string LIST_PET_BOX_TABLE_VIEW = "listPetBoxTableView";

	protected const string BOARD = "board";

	protected const string GRID_VIEW_HERO_BOX = "gridView_heroBox";

	protected const string RECT_PET_CELL = "rect_petCell";

	protected const string IMG_DRAG = "img_drag";

	protected RectTransform m_rectModuleSortFilterBlackCsharp;

	protected RectTransform m_moduleSortFilterBlack;

	protected LTableView m_listPetBoxTableView;

	protected RectTransform m_board;

	protected LGridView m_gridViewHeroBox;

	protected RectTransform m_rectPetCell;

	protected LImage m_imgDrag;

	private ETeamEditMode m_editMode;

	private LuaTable m_sortFilter;

	private SortFilterInstance<Azur.Gameplay.PlayerModule.HeroData> m_HeroSortFilterInstance;

	private Action m_filterCallback;

	private Action m_closeCallback;

	private Action<GameObject, ulong> m_dragEndFunc;

	private Action<GameObject, ulong> m_dragStartFunc;

	private Action<GameObject, ulong> m_dragMoveFunc;

	public Action<ulong> m_clickSelectHero;

	public Action<ulong> m_clickSelectPet;

	public Func<ulong, int> m_getTeamIndexByGuid;

	public Func<bool> m_checkInfoJump;

	private ModuleSortFilter m_moduleSortFilter;

	private ModuleSortFilterCSharp m_moduleSortFilterCSharp;

	private List<Azur.Gameplay.PlayerModule.HeroData> m_HeroDataList = new List<Azur.Gameplay.PlayerModule.HeroData>();

	private LuaTable m_petBoxTable;

	private LuaTable m_petBoxFilterTable;

	private ulong m_selectedGuid;

	private int boxIndex;

	private int m_filterSortType;

	private TableComponent<cellCommonPetBox> m_tableCellPetBox;

	private const int SPEED_MOVE_PAGE = 5000;

	private LImageCacheComponent _imageCache;

	private ulong m_guid;

	private ulong m_initShowGuid;

	private CellPixelPetFormation m_petCell;

	private bool bindEventFlag;

	private bool m_isCanDrag;

	private bool m_isOnFilter;

	private bool m_showNameReplaceLevel;

	private bool m_showOrginName;

	private const string SWITCH_KEY_PET = "moduleCommonTeamEditPet";

	private const string SWITCH_KEY_HERO = "moduleCommonTeamEditHero";

	public ETeamEditMode EditMode => m_editMode;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectModuleSortFilterBlackCsharp = bind.GetComponent<RectTransform>("rect_moduleSortFilterBlackCSharp");
		m_moduleSortFilterBlack = bind.GetComponent<RectTransform>("moduleSortFilterBlack");
		m_listPetBoxTableView = bind.GetComponent<LTableView>("listPetBoxTableView");
		m_board = bind.GetComponent<RectTransform>("board");
		m_gridViewHeroBox = bind.GetComponent<LGridView>("gridView_heroBox");
		m_rectPetCell = bind.GetComponent<RectTransform>("rect_petCell");
		m_imgDrag = bind.GetComponent<LImage>("img_drag");
		m_goPetBox = new GameObjectBinderWrapBool("go_petBox", bind);
		m_btnNext = new LButtonBinderWrap<UnityAction>("btn_next", bind);
		m_btnLast = new LButtonBinderWrap<UnityAction>("btn_last", bind);
		m_goHeroBox = new GameObjectBinderWrapBool("go_heroBox", bind);
		m_listHeroBox = new LGridViewBinderModuleWrap<CellIconUnit>("list_heroBox", bind, this);
		m_txtHouseName = new LTextMeshProUGUIBinderWrap<string>("txt_houseName", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_posHeroDrag = new RectTransformBinderWrapVector2("pos_heroDrag", bind);
		m_goImgHeroDrag = new GameObjectBinderWrapBool("go_imgHeroDrag", bind);
		m_posPetDrag = new RectTransformBinderWrapVector2("pos_petDrag", bind);
		m_goImgPetDrag = new GameObjectBinderWrapBool("go_imgPetDrag", bind);
		m_btnShowDetail = new LButtonBinderWrap<UnityAction>("btn_showDetail", bind);
		m_activeCSharpSortFilter = new GameObjectBinderWrapBool("activeCSharpSortFilter", bind);
		m_activeLuaSortFilter = new GameObjectBinderWrapBool("activeLuaSortFilter", bind);
		m_activeBlurBackgroundSetting = new GameObjectBinderWrapBool("activeBlurBackgroundSetting", bind);
		m_goBtnLast = new GameObjectBinderWrapBool("go_btn_last", bind);
		m_goBtnNext = new GameObjectBinderWrapBool("go_btn_next", bind);
		m_filterPetBox = new UIBindingBinderWrap<cellCommonPetBox>("filterPetBox", bind, this);
		m_goFilterPetBox = new GameObjectBinderWrapBool("go_filterPetBox", bind);
		m_goListPetBox = new GameObjectBinderWrapBool("go_list_petBox", bind);
		m_moduleSwitchName = new UIBindingBinderWrap<ModuleSwitchName>("moduleSwitchName", bind, this);
		m_goBtnShowDetail = new GameObjectBinderWrapBool("go_btn_showDetail", bind);
		m_btnReturnObj = new GameObjectBinderWrapBool("btn_return_obj", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listHeroBox.Dispose();
		m_filterPetBox.Dispose();
		m_moduleSwitchName.Dispose();
	}

	public override void Created()
	{
		InitFields();
		BindUIEvents();
		LuaShitManager.L_PetStore.DoStoreListenCallFunc("refreshPetDatas", OnPetDataRefreshed);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnShow()
	{
		base.OnShow();
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, RefreshReturnButtonVisible);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, RefreshReturnButtonVisible);
		RefreshReturnButtonVisible();
		if (gameObject.activeSelf)
		{
			if (m_editMode == ETeamEditMode.Hero)
			{
				RefreshHeroShow();
			}
			else if (m_editMode == ETeamEditMode.Pet)
			{
				RefreshPetCells();
			}
		}
		AzurWorld.JumpMgr.LockJump(lockState: false, "ui_abyys_ban");
	}

	public override void OnHide()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, RefreshReturnButtonVisible);
		base.OnHide();
	}

	private void RefreshReturnButtonVisible(BaseEventArgs args = null)
	{
		m_btnReturnObj.Value = !InputManager.IsEnableGamePad;
	}

	public override void OnClose()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, RefreshReturnButtonVisible);
		base.OnClose();
		LuaShitManager.L_PetStore.DoStoreUnListenCallFunc("refreshPetDatas", OnPetDataRefreshed);
		ClearDirty();
	}

	public override void Destroy()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, RefreshReturnButtonVisible);
		base.Destroy();
		ClearDirty();
	}

	private void InitFields()
	{
		m_moduleSortFilter = AddModule<ModuleSortFilter, GameObject>(this, m_moduleSortFilterBlack.gameObject);
		m_moduleSortFilterCSharp = AddModule<ModuleSortFilterCSharp, GameObject>(this, m_rectModuleSortFilterBlackCsharp.gameObject);
		SetShowNameModuleByType();
		m_listPetBoxTableView.disableScroll = true;
		_imageCache = new LImageCacheComponent(3);
		m_filterCallback = () =>
		{
			RefreshUI(reloadList: false, keepKiboHouse: true);
		};
		LuaTable table = LuaShitManager.GetTable("L_Const");
		if (table != null)
		{
			LuaTable luaTable = table.SafeGet<LuaTable>("cellIconUnitType");
			m_filterSortType = luaTable.SafeGet<int>("quickTeamUp");
		}
		m_tableCellPetBox = AddComponent<TableComponent<cellCommonPetBox>>();
		bindEventFlag = false;
		m_petCell = AddModule<CellPixelPetFormation, GameObject>(this, m_rectPetCell.gameObject);
	}

	private void OnCloseModule()
	{
		ClearDirty();
		if (m_closeCallback != null)
		{
			m_closeCallback();
		}
		else
		{
			SetActive(isActive: false);
		}
	}

	private void SetShowNameModuleByType()
	{
		if (m_editMode == ETeamEditMode.Hero)
		{
			m_moduleSwitchName.Value.InitData("moduleCommonTeamEditHero", ChangeShowNameReplaceLevel);
		}
		else if (m_editMode == ETeamEditMode.Pet)
		{
			m_moduleSwitchName.Value.InitData("moduleCommonTeamEditPet", ChangeShowNameReplaceLevel);
		}
	}

	private void ShowDetailPage()
	{
		if (m_checkInfoJump != null && !m_checkInfoJump())
		{
			return;
		}
		if (m_selectedGuid == 0L)
		{
			string value = TDWordsTable.GetValue("residual_code_pageroguequickformation_01");
			if (!string.IsNullOrEmpty(value))
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(value);
			}
			return;
		}
		if (m_editMode == ETeamEditMode.Hero)
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.Set("heroId", m_selectedGuid);
			luaOptions.Set("pageType", 1);
			UIManager.Open("pageHero", luaOptions);
		}
		if (m_editMode != ETeamEditMode.Pet)
		{
			return;
		}
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("defaultPetGuid", m_selectedGuid);
		UIManager.Open("pagePetBox", ClassManager.Get<LuaUIOptions>().SetTable(luaTable), (bool isSuccess) =>
		{
			if (isSuccess)
			{
				AzurWorld.JumpMgr.LockJump(lockState: true, "ui_abyys_ban");
			}
		});
	}

	private void RefreshPetHouseShow()
	{
		if (m_isOnFilter)
		{
			TDWords data = TDWordsTable.GetData("ui_moduleSelectPet");
			if (data != null)
			{
				m_txtHouseName.Value = data.words.value;
			}
			return;
		}
		TDWords data2 = TDWordsTable.GetData("ui_petState");
		if (data2 != null)
		{
			m_txtHouseName.Value = string.Format(data2.words.value, boxIndex);
		}
		LuaTable table = LuaShitManager.GetTable("L_PetStore");
		if (table == null)
		{
			return;
		}
		LuaTable luaTable = table.DoFunc<LuaTable>("getPetBoxNameList");
		if (luaTable == null)
		{
			return;
		}
		string text = luaTable.SafeGet<string>(boxIndex);
		if (!string.IsNullOrEmpty(text))
		{
			TDWords data3 = TDWordsTable.GetData("notice_pagePetBox_07");
			if (!string.IsNullOrEmpty(data3.words.value) && data3.words.value != text)
			{
				m_txtHouseName.Value = text;
			}
		}
	}

	private void InitFilter(ETeamEditMode preMode, ETeamEditMode nowMode)
	{
		bool flag = nowMode == ETeamEditMode.Hero;
		bool flag2 = nowMode == ETeamEditMode.Pet;
		m_activeCSharpSortFilter.Value = flag;
		m_activeLuaSortFilter.Value = flag2;
		if (!flag && !flag2 && !preMode.Equals(nowMode))
		{
			if (m_sortFilter != null)
			{
				m_sortFilter.DoAction("resetSortFiter", m_moduleSortFilter.scriptObject);
			}
			if (m_HeroSortFilterInstance != null)
			{
				m_HeroSortFilterInstance.ResetSortFilter(m_moduleSortFilterCSharp);
			}
		}
		if (flag2 && !preMode.Equals(nowMode))
		{
			if (m_sortFilter == null)
			{
				LuaTable table = LuaShitManager.GetTable("L_SortFilterManager");
				int t = 4009;
				m_sortFilter = table.DoFunc<int, Action, Action, LuaTable>("createSortFilter", t, m_filterCallback, m_filterCallback);
				m_sortFilter.DoAction("bindModule", m_moduleSortFilter.scriptObject);
			}
			else
			{
				m_sortFilter.DoAction("resetSortFiter", m_moduleSortFilter.scriptObject);
			}
		}
		if (!flag || preMode.Equals(nowMode))
		{
			return;
		}
		if (m_HeroSortFilterInstance == null)
		{
			int systemId = 4008;
			m_HeroSortFilterInstance = SortFilterManager.Instance.CreateInstance(systemId, (Azur.Gameplay.PlayerModule.HeroData data) => new SortFilterIdentity(1, data.configId, (long)data.guid), m_filterCallback, m_filterCallback);
			m_HeroSortFilterInstance.BindModule(m_moduleSortFilterCSharp);
		}
		else
		{
			m_HeroSortFilterInstance.ResetSortFilter(m_moduleSortFilterCSharp);
		}
	}

	public void ClearDirty()
	{
		OnClearDrag();
		RestorePetBoxListView();
		m_gridViewHeroBox.disableScroll = false;
		m_sortFilter = null;
		m_editMode = ETeamEditMode.None;
		SetPetCellScrollable(enable: true);
		m_selectedGuid = 0uL;
		m_initShowGuid = 0uL;
		UnBindScreenEvents();
		AzurWorld.JumpMgr.LockJump(lockState: false, "ui_abyys_ban");
		AzurWorld.IntegrateMgr.TopBarModule.setTopBarVisible(isShow: true);
	}

	public void ResetSortFilterState()
	{
		if (m_sortFilter != null)
		{
			m_sortFilter.DoAction("resetSortFiter", m_moduleSortFilter.scriptObject);
		}
		if (m_HeroSortFilterInstance != null)
		{
			m_HeroSortFilterInstance.ResetSortFilter(m_moduleSortFilterCSharp);
		}
		m_isOnFilter = false;
		if (m_editMode == ETeamEditMode.Hero)
		{
			RefreshHeroShow();
		}
		else if (m_editMode == ETeamEditMode.Pet)
		{
			RefreshPetFilterView();
			RefreshPetShow();
		}
	}

	public void RestorePetBoxListView()
	{
		if (m_editMode == ETeamEditMode.Pet && !(m_listPetBoxTableView == null))
		{
			m_listPetBoxTableView.StopMovement();
			ResetPetBoxPos();
			if (m_petBoxTable != null && m_petBoxTable.Length > 0)
			{
				int value = ((boxIndex > 0) ? (boxIndex - 1) : 0);
				value = Mathf.Clamp(value, 0, m_petBoxTable.Length - 1);
				m_listPetBoxTableView.ScrollToCellImmediate(value);
				OnScrollEnd(value);
			}
		}
	}

	private void OnClearDrag()
	{
		SetTeamListDragable(canDrag: true);
		showDragImg(isShow: false, Vector2.zero, ETeamEditMode.None);
	}

	public void RefreshCellsTeamShow()
	{
		if (m_editMode == ETeamEditMode.Hero)
		{
			RefreshHeroCells();
		}
		else if (m_editMode == ETeamEditMode.Pet)
		{
			RefreshPetCells();
		}
	}

	public void RefreshHeroCells()
	{
		Dictionary<GameObject, CellIconUnit>.ValueCollection values = m_listHeroBox.ModuleTable.GetCells().Values;
		if (values.Count == 0)
		{
			return;
		}
		foreach (CellIconUnit item in values)
		{
			int num = -1;
			if (m_getTeamIndexByGuid != null)
			{
				num = m_getTeamIndexByGuid(item.Guid);
			}
			bool isOnTeam = num >= 0;
			item.SetOnTeamShow(isOnTeam, num + 1);
			bool selectedShow = m_selectedGuid == item.Guid;
			item.SetSelectedShow(selectedShow);
			item.ShowNameReplaceLevel(m_showNameReplaceLevel);
		}
	}

	public void RefreshPetCells()
	{
		if (m_isOnFilter)
		{
			m_filterPetBox.Value.RefreshCells(m_selectedGuid);
			return;
		}
		Dictionary<GameObject, cellCommonPetBox>.ValueCollection values = m_tableCellPetBox.GetCells().Values;
		if (values.Count == 0)
		{
			return;
		}
		foreach (cellCommonPetBox item in values)
		{
			item.RefreshCells(m_selectedGuid);
		}
	}

	public void ReloadPetCells()
	{
		IReadOnlyList<LTableViewCell> usingCells = m_listPetBoxTableView.usingCells;
		if (usingCells == null || usingCells.Count == 0 || m_petBoxTable.Get<LuaTable>(boxIndex) == null)
		{
			return;
		}
		foreach (LTableViewCell item in usingCells)
		{
			if (m_tableCellPetBox.GetCells().TryGetValue(item.gameObject, out var value))
			{
				value?.RefreshList();
			}
		}
	}

	public cellCommonPetBox GetCurPetBoxItem()
	{
		if (m_isOnFilter)
		{
			return m_filterPetBox.Value;
		}
		IReadOnlyList<LTableViewCell> readOnlyList = m_listPetBoxTableView?.usingCells;
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			return null;
		}
		if (m_petBoxTable.Get<LuaTable>(boxIndex) == null)
		{
			return null;
		}
		foreach (LTableViewCell item in readOnlyList)
		{
			if (CaculateRealIndex(item.id) == boxIndex)
			{
				m_tableCellPetBox.GetCells().TryGetValue(item.gameObject, out var value);
				return value;
			}
		}
		return null;
	}

	public void InitData(moduleCommonTeamEditParams data)
	{
		if (m_editMode == data.editMode)
		{
			if (m_initShowGuid == data.initGuid && m_selectedGuid == data.initGuid)
			{
				if (data.editMode == ETeamEditMode.Pet)
				{
					MoveToSelectedPetBox();
					RefreshPetHouseShow();
				}
				RefreshCellsTeamShow();
			}
			else
			{
				RefreshShow(data.initGuid);
			}
			return;
		}
		m_isOnFilter = false;
		InitFilter(m_editMode, data.editMode);
		m_editMode = data.editMode;
		m_selectedGuid = data.initGuid;
		m_initShowGuid = data.initGuid;
		m_clickSelectHero = data.clickSelectHero;
		m_clickSelectPet = data.clickSelectPet;
		m_dragEndFunc = data.dragEndFunc;
		m_dragStartFunc = data.dragStartFunc;
		m_dragMoveFunc = data.dragMoveFunc;
		m_closeCallback = data.closeAction;
		m_getTeamIndexByGuid = data.getTeamIndexByGuid;
		m_checkInfoJump = data.checkInfoJump;
		m_goBtnShowDetail.Value = !data.HideDetailBtn;
		BindScreenEvents();
		SetShowNameModuleByType();
		RefreshUI();
	}

	public void RefreshShow(ulong guid, bool isUpdateOtherSlot = false)
	{
		if (!isUpdateOtherSlot && m_selectedGuid == guid)
		{
			return;
		}
		m_selectedGuid = guid;
		m_initShowGuid = guid;
		if (m_editMode == ETeamEditMode.Hero)
		{
			RefreshHeroCells();
		}
		else if (m_editMode == ETeamEditMode.Pet)
		{
			if (m_isOnFilter && m_sortFilter != null)
			{
				m_sortFilter.DoAction("resetSortFiter", m_moduleSortFilter.scriptObject);
				m_isOnFilter = false;
			}
			if (guid != 0)
			{
				boxIndex = CaculateRealIndex(0);
			}
			RefreshPetFilterView();
			if (guid == 0L)
			{
				RestorePetBoxListView();
			}
			else
			{
				MoveToSelectedPetBox();
			}
			RefreshPetCells();
			RefreshPetHouseShow();
		}
	}

	public void RefreshUI(bool reloadList = true, bool keepKiboHouse = false, bool forceHeroReload = false)
	{
		m_goHeroBox.Value = m_editMode == ETeamEditMode.Hero;
		m_goPetBox.Value = m_editMode == ETeamEditMode.Pet;
		m_isOnFilter = m_moduleSortFilter.scriptObject.DoFunc<bool>("isOnFilter");
		if (m_editMode == ETeamEditMode.Hero)
		{
			RefreshHeroShow(forceHeroReload);
		}
		else
		{
			if (m_editMode != ETeamEditMode.Pet)
			{
				return;
			}
			if (!keepKiboHouse)
			{
				boxIndex = CaculateRealIndex(0);
			}
			RefreshPetFilterView();
			if (m_isOnFilter)
			{
				RefreshFilterPetShow();
			}
			else
			{
				RefreshPetShow(reloadList);
				if (reloadList)
				{
					MoveToSelectedPetBox();
					RefreshPetCells();
				}
			}
			RefreshPetHouseShow();
		}
	}

	private void RefreshPetFilterView()
	{
		m_goBtnLast.Value = !m_isOnFilter;
		m_goBtnNext.Value = !m_isOnFilter;
		m_goListPetBox.Value = !m_isOnFilter;
		m_goFilterPetBox.Value = m_isOnFilter;
	}

	public void ResetBlurBackgroundSettingState(bool state)
	{
		m_activeBlurBackgroundSetting.Value = state;
	}

	private void ChangeShowNameReplaceLevel(bool changeName)
	{
		m_showNameReplaceLevel = changeName;
		if (m_editMode == ETeamEditMode.Hero)
		{
			foreach (CellIconUnit value2 in m_listHeroBox.ModuleTable.GetCells().Values)
			{
				(value2.scriptObject?.Get<LuaTable>("bind"))?.Set("showNameReplaceLevel", m_showNameReplaceLevel);
				LuaTable scriptObject = value2.scriptObject;
				if (scriptObject != null)
				{
					scriptObject.DoAction("refresh");
				}
			}
			return;
		}
		if (m_isOnFilter)
		{
			m_filterPetBox.Value.ChangeShowNameReplaceLevel(m_showNameReplaceLevel);
			return;
		}
		IReadOnlyList<LTableViewCell> usingCells = m_listPetBoxTableView.usingCells;
		if (usingCells == null)
		{
			return;
		}
		foreach (LTableViewCell item in usingCells)
		{
			if (m_tableCellPetBox.GetCells().TryGetValue(item.gameObject, out var value))
			{
				value?.ChangeShowNameReplaceLevel(m_showNameReplaceLevel);
			}
		}
	}

	private void OnAddHeroItem(GameObject go, int index, bool isStart, CellIconUnit cellHero)
	{
		if (index < m_HeroDataList.Count)
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = m_HeroDataList.get_Item(index);
			Action<LuaTable> value = OnSelectedHero;
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemType", 1);
			luaTable.Set("itemId", heroData.configId);
			luaTable.Set("guid", heroData.guid);
			luaTable.Set("heroIndex", index + 1);
			luaTable.Set("callback", value);
			long num = (long)AzurWorld.formationMgr.GetFormationHeroHp(heroData.guid);
			luaTable.Set("hp", num <= 0);
			luaTable.Set("type", m_filterSortType);
			luaTable.Set("showNameReplaceLevel", m_showNameReplaceLevel);
			ulong guid = heroData.guid;
			cellHero.ManulBindData(guid);
			int num2 = -1;
			if (m_getTeamIndexByGuid != null)
			{
				num2 = m_getTeamIndexByGuid(guid);
			}
			bool isOnTeam = num2 >= 0;
			cellHero.SetOnTeamShow(isOnTeam, num2 + 1);
			cellHero.SetHeroDataContent(guid, luaTable);
			bool selectedShow = m_selectedGuid == guid;
			cellHero.SetSelectedShow(selectedShow);
		}
	}

	private void RefreshHeroShow(bool forceReload = false)
	{
		Dictionary<ulong, Azur.Gameplay.PlayerModule.HeroData> normalHero = AzurWorld.heroMgr.GetNormalHero();
		List<Azur.Gameplay.PlayerModule.HeroData> list = new List<Azur.Gameplay.PlayerModule.HeroData>();
		foreach (Azur.Gameplay.PlayerModule.HeroData value in normalHero.Values)
		{
			list.Add(value);
		}
		List<Azur.Gameplay.PlayerModule.HeroData> list2 = m_HeroSortFilterInstance.Execute(list);
		bool flag = forceReload || m_HeroDataList.Count != list2.Count;
		if (!flag)
		{
			for (int i = 0; i < list2.Count; i++)
			{
				if (m_HeroDataList.get_Item(i).guid != list2.get_Item(i).guid)
				{
					flag = true;
					break;
				}
			}
		}
		m_HeroDataList = list2;
		if (flag || m_listHeroBox.Count != m_HeroDataList.Count)
		{
			m_listHeroBox.Count = m_HeroDataList.Count;
		}
		else
		{
			RefreshHeroCells();
		}
	}

	private void OnSelectedHero(LuaTable heroCell)
	{
		if (heroCell != null)
		{
			LuaTable luaTable = heroCell.SafeGet<LuaTable>("bind");
			if (luaTable != null)
			{
				ulong obj = (m_selectedGuid = luaTable.SafeGet<ulong>("guid"));
				m_clickSelectHero?.Invoke(obj);
				RefreshCellsTeamShow();
			}
		}
	}

	private void ResetPetBoxTable()
	{
		m_petBoxTable = LuaManager.GetLuaEnv().NewTable();
	}

	private void ResetPetBoxFilterTable()
	{
		m_petBoxFilterTable = LuaManager.GetLuaEnv().NewTable();
	}

	private void OnPetDataRefreshed()
	{
		if (m_editMode == ETeamEditMode.Pet)
		{
			RefreshUI(reloadList: false, keepKiboHouse: true);
		}
	}

	private void RefreshPetShow(bool reloadList = true)
	{
		LuaTable table = LuaShitManager.GetTable("L_PetStore");
		if (table == null)
		{
			return;
		}
		m_listPetBoxTableView.StopMovement();
		ResetPetBoxTable();
		LuaTable luaTable = table.DoFunc<LuaTable>("getPetBoxList");
		LuaTable luaTable2 = table.DoFunc<LuaTable>("getPetBoxNameList");
		for (int i = 0; i < luaTable.Length; i++)
		{
			int num = i + 1;
			LuaTable luaTable3 = luaTable.SafeGet<int, LuaTable>(num);
			if (luaTable3 != null)
			{
				LuaTable luaTable4 = LuaManager.GetLuaEnv().NewTable();
				luaTable4.Set("index", num);
				luaTable4.Set("petList", luaTable3);
				luaTable4.Set("boxIndex", num);
				luaTable4.Set("boxName", luaTable2.SafeGet<string>(num));
				m_petBoxTable.Set(num, luaTable4);
			}
		}
		m_listPetBoxTableView.totalCount = m_petBoxTable.Length;
		if (reloadList)
		{
			m_listPetBoxTableView.ReloadData();
		}
		else
		{
			ReloadPetCells();
		}
	}

	private void RefreshFilterPetShow()
	{
		LuaTable table = LuaShitManager.GetTable("L_PetStore");
		if (table != null)
		{
			ResetPetBoxFilterTable();
			LuaTable data = table.DoFunc<LuaTable>("getPetGuidList");
			m_filterPetBox.Value.InitData(1, data, OnSelectPet, m_getTeamIndexByGuid, m_sortFilter, m_isOnFilter, m_showNameReplaceLevel);
		}
	}

	private void MoveToSelectedPetBox()
	{
		if (m_selectedGuid == 0L || m_editMode != ETeamEditMode.Pet)
		{
			return;
		}
		LuaTable table = LuaShitManager.GetTable("L_PetStore");
		if (table == null)
		{
			return;
		}
		LuaTable luaTable = table.DoFunc<LuaTable>("getPetBoxList");
		for (int i = 0; i < luaTable.Length; i++)
		{
			int key = i + 1;
			LuaTable luaTable2 = luaTable.SafeGet<int, LuaTable>(key);
			if (luaTable2 == null)
			{
				continue;
			}
			int length = luaTable2.Length;
			for (int j = 0; j < length; j++)
			{
				int num = j + 1;
				ulong num2 = luaTable2.SafeGet<ulong>(num);
				if (m_selectedGuid == num2)
				{
					boxIndex = CaculateRealIndex(i);
					RestorePetBoxListView();
					return;
				}
			}
		}
	}

	private void ShowNextPagePets()
	{
		foreach (cellCommonPetBox value in m_tableCellPetBox.GetCells().Values)
		{
			value.SetNavigationEnabled(isEnabled: false);
		}
		int snapIndex = m_listPetBoxTableView.GetSnapIndex();
		m_listPetBoxTableView.ScrollToCell(++snapIndex, 5000f, null, OnScrollEnd);
		GameAudioManager.PlaySound("Play_SFX_System_UI_QiboHouse_Switch");
		ResetPetBoxPos();
		boxIndex = CaculateRealIndex(snapIndex);
		RefreshPetHouseShow();
	}

	private void ShowLastPagePets()
	{
		foreach (cellCommonPetBox value in m_tableCellPetBox.GetCells().Values)
		{
			value.SetNavigationEnabled(isEnabled: false);
		}
		int snapIndex = m_listPetBoxTableView.GetSnapIndex();
		m_listPetBoxTableView.ScrollToCell(--snapIndex, 5000f, null, OnScrollEnd);
		GameAudioManager.PlaySound("Play_SFX_System_UI_QiboHouse_Switch");
		ResetPetBoxPos();
		boxIndex = CaculateRealIndex(snapIndex);
		RefreshPetHouseShow();
	}

	private void OnScrollEnd(int index)
	{
		if (this == null || gameObject == null || !gameObject.activeInHierarchy)
		{
			return;
		}
		cellCommonPetBox curPetBoxItem = GetCurPetBoxItem();
		foreach (cellCommonPetBox value in m_tableCellPetBox.GetCells().Values)
		{
			if (value != curPetBoxItem)
			{
				value.SetNavigationEnabled(isEnabled: false);
			}
		}
		if (curPetBoxItem != null)
		{
			curPetBoxItem.SetNavigationEnabled(isEnabled: true);
			curPetBoxItem.RefreshNavigation();
		}
	}

	private void ResetPetBoxPos()
	{
		if (m_tableCellPetBox == null || m_tableCellPetBox.GetCells().Count == 0)
		{
			return;
		}
		foreach (cellCommonPetBox item in m_tableCellPetBox)
		{
			item.ResetPos();
		}
	}

	private void SetPetCellScrollable(bool enable)
	{
		if (m_isOnFilter)
		{
			m_filterPetBox.Value?.SetScrollEnable(enable);
		}
		else
		{
			if (m_tableCellPetBox == null || m_tableCellPetBox.GetCells().Count == 0)
			{
				return;
			}
			foreach (cellCommonPetBox item in m_tableCellPetBox)
			{
				item.SetScrollEnable(enable);
			}
		}
	}

	private void OnAddPetCellRefresh(LTableViewCell cell, bool isStart, bool isReload)
	{
		if (m_petBoxTable != null)
		{
			int index = cell.id + 1;
			int num = CaculateRealIndex(cell.id);
			LuaTable luaTable = m_petBoxTable.SafeGet<int, LuaTable>(num);
			if (luaTable != null)
			{
				cellCommonPetBox cellCommonPetBox2 = m_tableCellPetBox.Spawn(cell.gameObject, index);
				LuaTable luaTable2 = luaTable.SafeGet<LuaTable>("petList");
				luaTable2.Set("curSelectedGuid", m_selectedGuid);
				cellCommonPetBox2.InitData(luaTable.SafeGet<int>("boxIndex"), luaTable2, OnSelectPet, m_getTeamIndexByGuid, m_sortFilter, m_isOnFilter, m_showNameReplaceLevel);
				cellCommonPetBox2.SetNavigationEnabled(num == boxIndex);
			}
		}
	}

	private int CaculateRealIndex(int snapIndex)
	{
		if (m_petBoxTable == null)
		{
			return 1;
		}
		int length = m_petBoxTable.Length;
		if (snapIndex < 0)
		{
			int num = Mathf.Abs(snapIndex) % length;
			if (num == 0)
			{
				num = length;
			}
			return length - num + 1;
		}
		return snapIndex % length + 1;
	}

	private void OnSelectPet(LuaTable petCell)
	{
		ulong num = petCell.SafeGet<LuaTable>("bind").SafeGet<ulong>("guid");
		m_clickSelectPet?.Invoke(num);
		m_selectedGuid = num;
		m_initShowGuid = num;
		RefreshCellsTeamShow();
	}

	private void BindUIEvents()
	{
		m_listPetBoxTableView.cellOnUseDelegate = OnAddPetCellRefresh;
		m_listHeroBox.SetOnAddAction(OnAddHeroItem);
		m_btnNext.Add = ShowNextPagePets;
		m_btnLast.Add = ShowLastPagePets;
		m_btnClose.Add = OnCloseModule;
		m_btnShowDetail.Add = ShowDetailPage;
	}

	private void BindScreenEvents()
	{
		if (!bindEventFlag)
		{
			ScreenTouch.OnUI_LongTapStart += OnLongPressStart;
			ScreenTouch.OnUI_Drag += OnDrag;
			ScreenTouch.OnUI_DragEnd += OnDragEnd;
			ScreenTouch.OnUI_LongTapEnd += OnLongTapEnd;
			ScreenTouch.OnUI_TouchEnd += OnTouchEnd;
			ScreenTouch.OnUI_PinchEnd += OnTouchEnd;
			ScreenTouch.OnUI_Click += OnTouchEnd;
			bindEventFlag = true;
		}
	}

	private void UnBindScreenEvents()
	{
		if (bindEventFlag)
		{
			ScreenTouch.OnUI_LongTapStart -= OnLongPressStart;
			ScreenTouch.OnUI_Drag -= OnDrag;
			ScreenTouch.OnUI_DragEnd -= OnDragEnd;
			ScreenTouch.OnUI_LongTapEnd -= OnLongTapEnd;
			ScreenTouch.OnUI_TouchEnd -= OnTouchEnd;
			ScreenTouch.OnUI_PinchEnd -= OnTouchEnd;
			ScreenTouch.OnUI_Click -= OnTouchEnd;
			bindEventFlag = false;
		}
	}

	private void OnLongTapEnd(Gesture gesture)
	{
		if (gesture != null && !(gesture.go == null))
		{
			showDragImg(isShow: false, Vector2.zero, ETeamEditMode.None);
			m_dragEndFunc(gesture.GetCurrentFirstPickedUIElement(), 0uL);
		}
	}

	private void OnTouchEnd(Gesture gesture)
	{
		if (gesture != null && !(gesture.go == null))
		{
			showDragImg(isShow: false, Vector2.zero, ETeamEditMode.None);
		}
	}

	private void OnLongPressStart(Gesture gesture)
	{
		if (gesture == null || gesture.go == null)
		{
			return;
		}
		ETeamEditMode eTeamEditMode = ETeamEditMode.None;
		ulong num = 0uL;
		ulong num2 = 0uL;
		if (EditMode == ETeamEditMode.Hero)
		{
			num = GetHeroHoldInfoGUID(gesture.go);
		}
		if (EditMode == ETeamEditMode.Pet)
		{
			num2 = GetPetHoldInfoGUID(gesture.go);
		}
		if (num2 != 0L || num != 0L)
		{
			eTeamEditMode = EditMode;
			m_isCanDrag = true;
			switch (eTeamEditMode)
			{
			case ETeamEditMode.Hero:
				OnLongPressTouchHandle(gesture, num, eTeamEditMode);
				break;
			case ETeamEditMode.Pet:
				OnLongPressTouchHandle(gesture, num2, eTeamEditMode);
				break;
			case ETeamEditMode.None:
				break;
			}
		}
	}

	private void OnLongPressTouchHandle(Gesture gesture, ulong guid, ETeamEditMode mode)
	{
		Vector2 touchPos = Vector2.zero;
		ScreenToLocalPoint(gesture.position, out touchPos);
		LuaTable table = LuaShitManager.GetTable("L_FlyMsgManager");
		if (table == null)
		{
			return;
		}
		Action t = () =>
		{
			if (!m_isCanDrag)
			{
				SetTeamListDragable(canDrag: true);
			}
			else
			{
				SetTeamListDragable(canDrag: false);
				m_guid = guid;
				showDragImg(isShow: true, touchPos, mode);
				if (m_dragStartFunc != null)
				{
					m_dragStartFunc(gesture.GetCurrentFirstPickedUIElement(), guid);
				}
			}
		};
		table.DoAction("startLongPress", gesture, 0.2f, t);
	}

	private void showDragImg(bool isShow, Vector2 pos, ETeamEditMode mode)
	{
		if (!m_isCanDrag)
		{
			return;
		}
		if (isShow)
		{
			switch (mode)
			{
			case ETeamEditMode.Hero:
				ShowHeroIcon(m_guid);
				m_posHeroDrag.Value = new Vector2(pos.x, pos.y);
				break;
			case ETeamEditMode.Pet:
				ShowPetIcon(m_guid);
				m_posPetDrag.Value = new Vector2(pos.x, pos.y);
				break;
			}
		}
		else
		{
			m_guid = 0uL;
			m_isCanDrag = false;
			SetTeamListDragable(canDrag: true);
		}
		m_goImgHeroDrag.Value = mode == ETeamEditMode.Hero && isShow;
		if (!isShow)
		{
			m_posPetDrag.Value = Vector2.one * 9999f;
		}
	}

	private void ShowHeroIcon(ulong guid)
	{
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(guid);
		int configId;
		if (hero == null)
		{
			if (EntityManager.GetAliveEntityByUUID(guid) == null)
			{
				return;
			}
			configId = EntityManager.GetAliveEntityByUUID(guid).entity.data.configId;
		}
		else
		{
			configId = hero.configId;
		}
		if (!TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetData(configId).Equals(null) && configId != 0)
		{
			string img_head = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(guid, configId)).avatarTexture[1];
			InsertArray(configId, img_head);
		}
	}

	public void ShowPetIcon(ulong petGuid)
	{
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(petGuid);
		if (petGuid != 0)
		{
			if (pet != null)
			{
				m_petCell.SyncBindData(5, pet.configId, petGuid);
			}
			else
			{
				m_petCell.SyncBindData(5, 0, 0uL);
			}
		}
		else
		{
			m_petCell.SyncBindData(5, 0, 0uL);
		}
		m_petCell.RefreshView();
	}

	private void InsertArray(int _heroId, string img_head)
	{
		int defaultHeroId = GetDefaultHeroId();
		if (_heroId == defaultHeroId)
		{
			PhotoManager.ReleaseTexture(m_imgDrag.GetTexture() as Texture2D);
			GameObject t = m_imgDrag.gameObject;
			LuaShitManager.PhotoManager.DoAction<object, GameObject, object, int>("fillMainHead", bind, t, null, 6);
		}
		else
		{
			m_imgDrag.SetSprite(_imageCache.GetSprite(img_head));
		}
	}

	private int GetDefaultHeroId()
	{
		ulong defaultHeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid();
		return AzurWorld.heroMgr.GetHero().get_Item(defaultHeroGuid)?.configId ?? TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID_FEMALE"));
	}

	private void SetTeamListDragable(bool canDrag)
	{
		SetListDragable(canDrag);
	}

	private bool ScreenToLocalPoint(Vector2 screenPos, out Vector2 localPos)
	{
		localPos = Vector2.zero;
		if (m_board == null)
		{
			return false;
		}
		return RectTransformUtility.ScreenPointToLocalPointInRectangle(m_board, screenPos, CameraManager.uiCamera, out localPos);
	}

	public void SetListDragable(bool canDrag)
	{
		if (m_gridViewHeroBox != null)
		{
			m_gridViewHeroBox.disableScroll = !canDrag;
		}
		if (m_listPetBoxTableView != null)
		{
			SetPetCellScrollable(canDrag);
		}
	}

	private void OnDragEnd(Gesture gesture)
	{
		if (gesture == null || gesture.go == null || m_guid == 0L)
		{
			return;
		}
		if (m_dragEndFunc != null)
		{
			ulong arg = 0uL;
			if (m_editMode == ETeamEditMode.Hero)
			{
				arg = GetHeroHoldInfoGUID(gesture.go);
			}
			if (m_editMode == ETeamEditMode.Pet)
			{
				arg = GetPetHoldInfoGUID(gesture.go);
			}
			m_dragEndFunc(gesture.GetCurrentFirstPickedUIElement(), arg);
		}
		showDragImg(isShow: false, Vector2.zero, ETeamEditMode.None);
		RefreshCellsTeamShow();
	}

	private void OnDrag(Gesture gesture)
	{
		if (gesture == null || !m_isCanDrag || m_guid == 0L)
		{
			return;
		}
		if (ScreenToLocalPoint(gesture.position, out var localPos))
		{
			if (EditMode == ETeamEditMode.Hero)
			{
				m_posHeroDrag.Value = new Vector3(localPos.x, localPos.y, 0f);
			}
			else if (EditMode == ETeamEditMode.Pet)
			{
				m_posPetDrag.Value = new Vector3(localPos.x, localPos.y, 0f);
			}
		}
		if (m_dragMoveFunc != null)
		{
			m_dragMoveFunc(gesture.GetCurrentFirstPickedUIElement(), m_guid);
		}
	}

	private Azur.Gameplay.PlayerModule.HeroData GetHeroHoldInfo(GameObject go)
	{
		IReadOnlyList<LTableViewCell> usingCells = m_gridViewHeroBox.usingCells;
		if (usingCells == null || usingCells.Count == 0)
		{
			return null;
		}
		foreach (LTableViewCell item in usingCells)
		{
			if (go.transform.IsChildOf(item.transform))
			{
				return m_HeroDataList.get_Item(item.id);
			}
		}
		return null;
	}

	private LuaTable GetPetHoldInfo(GameObject go)
	{
		return GetCurPetBoxItem()?.GetPetHoldInfo(go);
	}

	public ulong GetHeroHoldInfoGUID(GameObject go)
	{
		return GetHeroHoldInfo(go)?.guid ?? 0;
	}

	public ulong GetPetHoldInfoGUID(GameObject go)
	{
		return GetPetHoldInfo(go)?.SafeGet<ulong>("guid") ?? 0;
	}
}
