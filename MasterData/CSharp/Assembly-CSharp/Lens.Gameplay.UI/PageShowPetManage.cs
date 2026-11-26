using System;
using System.Collections;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using LitJson;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageShowPetManage")]
public class PageShowPetManage : Page
{
	protected const string CUR_BOX_INDEX = "curBoxIndex";

	protected const string CUR_BOX_NAME = "curBoxName";

	protected const string ON_CLICK_NEXT_BOX = "onClick_nextBox";

	protected const string ON_CLICK_LAST_BOX = "onClick_lastBox";

	protected const string ON_CLICK_BTN_FILTER = "onClick_btnFilter";

	protected const string CELL_PET_BOX = "cellPetBox";

	protected const string LOOP_LIST_BOX = "loopListBox";

	protected const string ACTIVE_NEXT_BOX = "active_nextBox";

	protected const string ACTIVE_LAST_BOX = "active_lastBox";

	protected const string ACTIVE_BTN_FILTER = "active_btnFilter";

	protected const string ON_CLICK_UP = "onClick_up";

	protected const string ACTIVE_UP = "active_up";

	protected const string ACTIVE_CUR_SHOW = "active_curShow";

	protected const string SHOW_PET = "showPet";

	protected const string MODULE_PAGE_TAB_SLIDER = "modulePageTabSlider";

	protected LTextMeshProUGUIBinderWrap<string> m_curBoxIndex;

	protected LTextMeshProUGUIBinderWrap<string> m_curBoxName;

	protected LButtonBinderWrap<UnityAction> m_onClickNextBox;

	protected LButtonBinderWrap<UnityAction> m_onClickLastBox;

	protected LButtonBinderWrap<UnityAction> m_onClickBtnFilter;

	protected UIBindingBinderWrap<CellPetBox> m_cellPetBox;

	protected LTableViewBinderWrapTable m_loopListBox;

	protected GameObjectBinderWrapBool m_activeNextBox;

	protected GameObjectBinderWrapBool m_activeLastBox;

	protected GameObjectBinderWrapBool m_activeBtnFilter;

	protected LButtonBinderWrap<UnityAction> m_onClickUp;

	protected GameObjectBinderWrapBool m_activeUp;

	protected GameObjectBinderWrapBool m_activeCurShow;

	protected UIBindingBinderWrap<ModuleMainCityShowPet> m_showPet;

	protected UIBindingBinderWrap<ModulePageTabSlider> m_modulePageTabSlider;

	private UnityAction<GameObject, int, bool, CellPetBox> m_loopListBox_CellPetBox_action;

	private TableComponent<CellPetBox> m_loopListBoxCellPetBoxTable;

	protected const string PET_MODEL_TRANS = "petModelTrans";

	protected const string NAVIGATION_BINDING = "navigationBinding";

	protected const string LIST_BOX_PET_GRID_VIEW = "list_boxPetGridView";

	protected const string ANI_BTN_FILTER = "ani_btn_filter";

	protected RectTransform m_petModelTrans;

	protected UINavigationBinding m_navigationBinding;

	protected LGridView m_listBoxPetGridView;

	protected Animator m_aniBtnFilter;

	private TableComponent<CellPetBox> m_PetBoxTable;

	private PageShowPetManageData m_UIData;

	private LuaTable m_FilterLuaTable;

	private ModuleShowPetModel m_petModel;

	private Coroutine m_resetNavCoroutine;

	public PageShowPetManageOption Option => options as PageShowPetManageOption;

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
		m_petModelTrans = bind.GetComponent<RectTransform>("petModelTrans");
		m_navigationBinding = bind.GetComponent<UINavigationBinding>("navigationBinding");
		m_listBoxPetGridView = bind.GetComponent<LGridView>("list_boxPetGridView");
		m_aniBtnFilter = bind.GetComponent<Animator>("ani_btn_filter");
		m_curBoxIndex = new LTextMeshProUGUIBinderWrap<string>("curBoxIndex", bind);
		m_curBoxName = new LTextMeshProUGUIBinderWrap<string>("curBoxName", bind);
		m_onClickNextBox = new LButtonBinderWrap<UnityAction>("onClick_nextBox", bind);
		m_onClickLastBox = new LButtonBinderWrap<UnityAction>("onClick_lastBox", bind);
		m_onClickBtnFilter = new LButtonBinderWrap<UnityAction>("onClick_btnFilter", bind);
		m_cellPetBox = new UIBindingBinderWrap<CellPetBox>("cellPetBox", bind, this);
		m_loopListBox = new LTableViewBinderWrapTable("loopListBox", bind);
		m_activeNextBox = new GameObjectBinderWrapBool("active_nextBox", bind);
		m_activeLastBox = new GameObjectBinderWrapBool("active_lastBox", bind);
		m_activeBtnFilter = new GameObjectBinderWrapBool("active_btnFilter", bind);
		m_onClickUp = new LButtonBinderWrap<UnityAction>("onClick_up", bind);
		m_activeUp = new GameObjectBinderWrapBool("active_up", bind);
		m_activeCurShow = new GameObjectBinderWrapBool("active_curShow", bind);
		m_showPet = new UIBindingBinderWrap<ModuleMainCityShowPet>("showPet", bind, this);
		m_modulePageTabSlider = new UIBindingBinderWrap<ModulePageTabSlider>("modulePageTabSlider", bind, this);
		m_loopListBoxCellPetBoxTable = AddComponent<TableComponent<CellPetBox>>();
		m_loopListBox.SetOnAddAction(AddloopListBoxAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellPetBox.Dispose();
		m_showPet.Dispose();
		m_modulePageTabSlider.Dispose();
	}

	public override void Created()
	{
		m_PetBoxTable = AddComponent<TableComponent<CellPetBox>>();
		m_onClickLastBox.Add = OnClickLastBox;
		m_onClickNextBox.Add = OnClickNextBox;
		m_onClickBtnFilter.Add = OnClickBtnFilter;
		m_UIData.PetGuidListSorted = AzurCollectionPool<List<ulong>, ulong>.Get();
		AzurWorld.IntegrateMgr.TopBarModule.SetIgnoreParentLayer(bIgnore: true);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarLayer("UI_TopLayer");
		m_UIData.FilterIdList = AzurCollectionPool<List<uint>, uint>.Get();
		m_UIData.CurBoxIndex = 0;
		int intVal = TDGameTable.GetData("PET_BOX_NUM").intVal;
		m_modulePageTabSlider.Value.SetPageIndex(m_UIData.CurBoxIndex, intVal);
		m_UIData.FilterType = 6;
		m_petModel = AddModule<ModuleShowPetModel, GameObject>(this, m_petModelTrans.gameObject);
		EventAdapter<EPetStoreEvent>.instance.RegisterEvent(EPetStoreEvent.refreshSinglePet, OnRefreshPetEvent);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeHubSync, OnHomeStoreEvent);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeRanchSync, OnHomeStoreEvent);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeBuildSync, OnHomeStoreEvent);
		m_onClickUp.Add = OnClickShowPetUp;
		m_UIData.CurBuildData = StoreManager.GetStore<HomeStore>().GetBuildData(Option.BuildingGuid);
		if (m_UIData.CurBuildData.showPetGuid != 0)
		{
			_FocusToPetBox(m_UIData.CurBuildData.showPetGuid);
			m_UIData.StartPetGuid = m_UIData.CurBuildData.showPetGuid;
		}
		m_activeCurShow.Value = false;
		m_activeUp.Value = false;
		m_curBoxName.Value = TDWordsTable.GetValue("ui_homecenter_petbox");
		m_curBoxIndex.Value = $"{m_UIData.CurBoxIndex + 1:D2}";
		ReportLog(isOpen: true, replace: false, m_UIData.CurBuildData.showPetGuid);
	}

	private void ReportLog(bool isOpen, bool replace, ulong petGuid)
	{
		if (isOpen)
		{
			m_UIData.OpenTime = TimeUtility.NowServer;
		}
		JsonData jsonData = new JsonData();
		jsonData.set_Item("building_id", (JsonData)m_UIData.CurBuildData.buildId);
		jsonData.set_Item("building_guid", (JsonData)m_UIData.CurBuildData.guid);
		if (m_UIData.CurPetGuid != 0)
		{
			jsonData.set_Item("pet_id", (JsonData)StoreManager.GetStore<PetStore>().petDic.get_Item(petGuid).PetCfgId());
			jsonData.set_Item("pet_guid", (JsonData)petGuid);
		}
		jsonData.set_Item("act_type", (JsonData)(isOpen ? 1 : (replace ? 3 : 2)));
		jsonData.set_Item("duration", (JsonData)(TimeUtility.NowServer - m_UIData.OpenTime));
		GameUtil.LogEvent("client_home_center", jsonData);
	}

	private void OnClickShowPetUp()
	{
		AudioManager.Play("Play_SFX_System_UI_QiboHouse_Select");
		if (!StoreManager.GetStore<PetStore>().petDic.TryGetValue(m_UIData.CurPetGuid, out var value))
		{
			return;
		}
		if (value.workStatus == PetStationedWorkStatusType.PswstRanchWork)
		{
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("notice_homecenter_showpet_ranch"));
		}
		else if (value.workStatus != PetStationedWorkStatusType.PswstNone)
		{
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("notice_homecenter_showpet_station"));
		}
		else if (value.showBuildGuid != 0)
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_homecenter_showpet_transfer");
			pageCommonTipParams.confirmCallback = () =>
			{
				_SendUpReq();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			_SendUpReq();
		}
	}

	private void _SendUpReq()
	{
		CSHomePetShowSet cSHomePetShowSet = ProtoFactory.Get<CSHomePetShowSet>();
		cSHomePetShowSet.buildGuid = m_UIData.CurBuildData.guid;
		cSHomePetShowSet.petGuid = m_UIData.CurPetGuid;
		NetManager.SendMessage(CSProtoIDType.CSProtoHomePetShowSet, cSHomePetShowSet, _OnNetCb);
	}

	private void _OnNetCb(int errorCode, object msgData)
	{
		if (errorCode == 0)
		{
			ReportLog(isOpen: false, m_UIData.StartPetGuid != 0, m_UIData.CurBuildData.showPetGuid);
			UIManager.Close(name);
		}
	}

	private void OnClickBtnClose()
	{
		UIManager.Close(name);
	}

	private void SetObjVisible()
	{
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
	}

	private void OnClickBtnFilterCallback(LuaTable filter)
	{
		m_FilterLuaTable = filter;
		int key = TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetData(TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(170).filterConfig).filterConfig.get_Item(0).get_Item(0);
		LuaTable luaTable = m_FilterLuaTable.Get<int, LuaTable>(key);
		m_UIData.FilterIdList.Clear();
		if (luaTable != null)
		{
			for (int i = 0; i < luaTable.Length; i++)
			{
				m_UIData.FilterIdList.Add(luaTable.Get<int, uint>(i + 1));
			}
		}
		RefreshData();
		RefreshUI();
	}

	private void OnRefreshPetEvent(EPetStoreEvent id, VarList args)
	{
		RefreshUI();
	}

	private void RefreshSelectedPetInfo()
	{
		if (m_UIData.CurPetGuid == 0L)
		{
			m_UIData.CurPetGuid = m_UIData.CurBuildData.showPetGuid;
		}
		if (m_UIData.CurPetGuid == 0L)
		{
			m_activeCurShow.Value = false;
			m_activeUp.Value = false;
		}
		else if (m_UIData.CurPetGuid == m_UIData.CurBuildData.showPetGuid)
		{
			m_activeCurShow.Value = true;
			m_activeUp.Value = false;
		}
		else
		{
			m_activeCurShow.Value = false;
			m_activeUp.Value = true;
		}
		if (StoreManager.GetStore<PetStore>().petDic.TryGetValue(m_UIData.CurPetGuid, out var value))
		{
			m_petModel.ReloadPet(value);
			m_showPet.Value.RefreshPet(value.guid);
		}
	}

	private void OnHomeStoreEvent(EHomeStoreEvent id, VarList args)
	{
		RefreshUI();
	}

	private void _OnNetCallback(int errorCode, object msgData)
	{
		if (errorCode > 0)
		{
			MJLog.LogError("派驻异常,code:{0},msg:{1}", errorCode, msgData);
		}
	}

	public override void OnPreOpen()
	{
		InitFilter();
	}

	public override void OnClose()
	{
		m_loopListBox.SetOnAddAction(null);
		StopResetNavCoroutine();
		AzurCollectionPool<List<ulong>, ulong>.Release(m_UIData.PetGuidListSorted);
		AzurCollectionPool<List<uint>, uint>.Release(m_UIData.FilterIdList);
		LTableView value = m_loopListBox.Value;
		value.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Remove(value.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnPetBoxDelete));
		AzurWorld.IntegrateMgr.TopBarModule.SetIgnoreParentLayer(bIgnore: false);
		EventAdapter<EPetStoreEvent>.instance.UnregisterEvent(EPetStoreEvent.refreshSinglePet, OnRefreshPetEvent);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeHubSync, OnHomeStoreEvent);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeRanchSync, OnHomeStoreEvent);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnHomeStoreEvent);
	}

	public override void OnShow()
	{
		SetObjVisible();
		RefreshUI();
	}

	private void DelayResetNavArea()
	{
		StopResetNavCoroutine();
		m_resetNavCoroutine = bind.uiBinding.StartCoroutine(_DelayResetNavArea());
	}

	private IEnumerator _DelayResetNavArea()
	{
		yield return null;
		UINavigationBinding uINavigationBinding = navigationBinding;
		if (!(uINavigationBinding == null))
		{
			uINavigationBinding.navigationEnabled = true;
		}
	}

	private void StopResetNavCoroutine()
	{
		if (m_resetNavCoroutine != null && bind != null && bind.uiBinding != null)
		{
			bind.uiBinding.StopCoroutine(m_resetNavCoroutine);
		}
		m_resetNavCoroutine = null;
	}

	private void OnClickNextBox()
	{
		AudioManager.Play("Play_SFX_System_UI_QiboHouse_Switch");
		m_UIData.CurBoxIndex++;
		int intVal = TDGameTable.GetData("PET_BOX_NUM").intVal;
		if (m_UIData.CurBoxIndex >= intVal)
		{
			m_UIData.CurBoxIndex = 0;
		}
		RefreshUI();
		m_listBoxPetGridView.ScrollToCellImmediate(0);
		m_modulePageTabSlider.Value.SetPageIndex(m_UIData.CurBoxIndex, intVal);
		DelayResetNavArea();
	}

	private void OnClickLastBox()
	{
		AudioManager.Play("Play_SFX_System_UI_QiboHouse_Switch");
		int intVal = TDGameTable.GetData("PET_BOX_NUM").intVal;
		if (m_UIData.CurBoxIndex > 0)
		{
			m_UIData.CurBoxIndex--;
		}
		else
		{
			m_UIData.CurBoxIndex = intVal - 1;
		}
		RefreshUI();
		m_listBoxPetGridView.ScrollToCellImmediate(0);
		m_modulePageTabSlider.Value.SetPageIndex(m_UIData.CurBoxIndex, intVal);
		DelayResetNavArea();
	}

	private void RefreshData()
	{
		m_UIData.PetGuidListSorted.Clear();
		int intVal = TDGameTable.GetData("PET_BOX_LIMIT").intVal;
		for (int i = 0; i < intVal; i++)
		{
			m_UIData.PetGuidListSorted.Add(0uL);
		}
		m_UIData.CurBoxName = StoreManager.GetStore<PetStore>().petBoxNameDict.get_Item((uint)m_UIData.CurBoxIndex);
		foreach (KeyValuePair<uint, ulong> item in StoreManager.GetStore<PetStore>().petBoxDict[(uint)m_UIData.CurBoxIndex].Value)
		{
			if (item.Key < m_UIData.PetGuidListSorted.Count)
			{
				m_UIData.PetGuidListSorted.set_Item((int)item.Key, item.Value);
			}
		}
	}

	private void _FocusToPetBox(ulong petGuid)
	{
		uint petBoxIdx = StoreManager.GetStore<PetStore>().GetPetBoxIdx(petGuid);
		m_UIData.CurBoxIndex = (int)petBoxIdx;
		int intVal = TDGameTable.GetData("PET_BOX_NUM").intVal;
		m_modulePageTabSlider.Value.SetPageIndex(m_UIData.CurBoxIndex, intVal);
	}

	private void RefreshUI()
	{
		RefreshData();
		RefreshPetBoxPart();
		RefreshSelectedPetInfo();
	}

	private void RefreshPetBoxPart()
	{
		RefreshBox();
	}

	private void RefreshPetBox()
	{
		CellPetBox cell = m_cellPetBox.Value;
		if (cell.OnClickPetInPetBox == null)
		{
			cell.OnPreOpen();
			cell.OnClickPetInPetBox = OnClickPetInPetBox;
			cell.scriptObject.Get<LuaTable>("bind").Set("OnClickPetInPetBox", cell.OnClickPetInPetBox);
			cell.scriptObject.Set("isShowPet", value: true);
		}
		if (m_UIData.FilterIdList.Count == 0)
		{
			m_activeLastBox.Value = true;
			m_activeNextBox.Value = true;
			m_curBoxIndex.Value = $"{m_UIData.CurBoxIndex + 1:D2}";
			m_aniBtnFilter.SetBool("On", value: false);
		}
		else
		{
			m_aniBtnFilter.SetBool("On", value: true);
			m_activeLastBox.Value = false;
			m_activeNextBox.Value = false;
			m_curBoxIndex.Value = $"{m_UIData.CurBoxIndex + 1:D2}";
		}
		NewOrResetTimer("delayRefresh", (float _) =>
		{
			cell.scriptObject.Set("curShowPetGuid", m_UIData.CurPetGuid);
			cell.RefreshUI(m_UIData.PetGuidListSorted, 0, m_UIData.FilterType);
		});
	}

	private void OnClickPetInPetBox(ulong guid)
	{
		m_UIData.CurPetGuid = guid;
		RefreshPetBox();
		RefreshSelectedPetInfo();
	}

	private void RefreshBox()
	{
		RefreshPetBox();
	}
}
