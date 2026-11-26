using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModulePetTrain : UIModule
{
	private enum EFilterType
	{
		Grade = 1,
		Level = 2,
		Labor = 4
	}

	protected const string GRID_PET = "grid_pet";

	protected const string GO_SORT_CONTENT = "go_sort_content";

	protected const string BTN_SORT = "btn_sort";

	protected const string BTN_SORT_TYPE1 = "btn_sort_type1";

	protected const string BTN_SORT_TYPE2 = "btn_sort_type2";

	protected const string BTN_SORT_TYPE3 = "btn_sort_type3";

	protected const string TXT_SORT = "txt_sort";

	protected const string TOG_ARROW = "tog_arrow";

	protected const string BTN_SORT_MASK = "btn_sortMask";

	protected const string BTN_PROPERTY_MASK = "btn_propertyMask";

	protected const string GO_PROPERTY_MASK = "go_propertyMask";

	protected const string GO_EMPTY_TIPS = "go_emptyTips";

	protected const string TXT_TIPS1 = "txt_tips1";

	protected const string ACTIVE_BG = "active_bg";

	protected const string ACTIVE_MODULE_PET = "active_modulePet";

	protected const string ACTIVE_SCROLL_LIST = "active_scrollList";

	protected const string GO_EMTY_CLICK = "go_emtyClick";

	protected const string BTN_EMTY_CLICK = "btn_emtyClick";

	protected const string TXT_TIPS2 = "txt_tips2";

	protected const string ACTIVE_TIPS2 = "active_tips2";

	protected LGridViewBinderModuleWrap<CellPixelPet> m_gridPet;

	protected GameObjectBinderWrapBool m_goSortContent;

	protected LButtonBinderWrap<UnityAction> m_btnSort;

	protected LButtonBinderWrap<UnityAction> m_btnSortType1;

	protected LButtonBinderWrap<UnityAction> m_btnSortType2;

	protected LButtonBinderWrap<UnityAction> m_btnSortType3;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSort;

	protected LToggleBinderWrapBool m_togArrow;

	protected LButtonBinderWrap<UnityAction> m_btnSortMask;

	protected LButtonBinderWrap<UnityAction> m_btnPropertyMask;

	protected GameObjectBinderWrapBool m_goPropertyMask;

	protected GameObjectBinderWrapBool m_goEmptyTips;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTips1;

	protected GameObjectBinderWrapBool m_activeBg;

	protected GameObjectBinderWrapBool m_activeModulePet;

	protected GameObjectBinderWrapBool m_activeScrollList;

	protected GameObjectBinderWrapBool m_goEmtyClick;

	protected LDragButtonBinderWrap<UnityAction> m_btnEmtyClick;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTips2;

	protected GameObjectBinderWrapBool m_activeTips2;

	protected const string MODULE_PET_PROPERTY_RT = "modulePetPropertyRT";

	protected const string CELL_SORT1_RT = "cellSort1RT";

	protected const string CELL_SORT2_RT = "cellSort2RT";

	protected const string CELL_SORT3_RT = "cellSort3RT";

	protected const string MODULE_TRAIN_INFO_RT = "moduleTrainInfoRT";

	protected RectTransform m_modulePetPropertyRT;

	protected RectTransform m_cellSort1RT;

	protected RectTransform m_cellSort2RT;

	protected RectTransform m_cellSort3RT;

	protected RectTransform m_moduleTrainInfoRT;

	private ulong m_petGuid;

	private Action<bool> m_setPetListActiveCallback;

	private bool m_isTrainOpen;

	private bool m_isListeningStore;

	private ModulePetTrainInfo m_modulePetTrainInfo;

	private ulong m_trainResultPetGuid;

	private ulong m_trainResultPartnerGuid;

	private int m_trainResultPartnerConfigId;

	private int m_trainResultPartnerSpecialColor;

	private List<PetData> m_filteredPetList = new List<PetData>();

	private ModuleFormationPetProperty m_modulePetProperty;

	private bool m_isPetPropertyInitialized;

	private CellSortFilterDropdown m_cellSort1;

	private CellSortFilterDropdown m_cellSort2;

	private CellSortFilterDropdown m_cellSort3;

	private string m_sortType1Title;

	private string m_sortType2Title;

	private string m_sortType3Title;

	private EFilterType m_curFilterType = EFilterType.Grade;

	private ulong m_selectedPartnerGuid;

	private uint m_selectedAttrId;

	private readonly Dictionary<int, CellPixelPet> m_index2cell = new Dictionary<int, CellPixelPet>();

	private readonly int PET_SHOW_MIN_NUM = 20;

	public override void BindComponent()
	{
		base.BindComponent();
		m_modulePetPropertyRT = bind.GetComponent<RectTransform>("modulePetPropertyRT");
		m_cellSort1RT = bind.GetComponent<RectTransform>("cellSort1RT");
		m_cellSort2RT = bind.GetComponent<RectTransform>("cellSort2RT");
		m_cellSort3RT = bind.GetComponent<RectTransform>("cellSort3RT");
		m_moduleTrainInfoRT = bind.GetComponent<RectTransform>("moduleTrainInfoRT");
		m_gridPet = new LGridViewBinderModuleWrap<CellPixelPet>("grid_pet", bind, this);
		m_goSortContent = new GameObjectBinderWrapBool("go_sort_content", bind);
		m_btnSort = new LButtonBinderWrap<UnityAction>("btn_sort", bind);
		m_btnSortType1 = new LButtonBinderWrap<UnityAction>("btn_sort_type1", bind);
		m_btnSortType2 = new LButtonBinderWrap<UnityAction>("btn_sort_type2", bind);
		m_btnSortType3 = new LButtonBinderWrap<UnityAction>("btn_sort_type3", bind);
		m_txtSort = new LTextMeshProUGUIBinderWrap<string>("txt_sort", bind);
		m_togArrow = new LToggleBinderWrapBool("tog_arrow", bind);
		m_btnSortMask = new LButtonBinderWrap<UnityAction>("btn_sortMask", bind);
		m_btnPropertyMask = new LButtonBinderWrap<UnityAction>("btn_propertyMask", bind);
		m_goPropertyMask = new GameObjectBinderWrapBool("go_propertyMask", bind);
		m_goEmptyTips = new GameObjectBinderWrapBool("go_emptyTips", bind);
		m_txtTips1 = new LTextMeshProUGUIBinderWrap<string>("txt_tips1", bind);
		m_activeBg = new GameObjectBinderWrapBool("active_bg", bind);
		m_activeModulePet = new GameObjectBinderWrapBool("active_modulePet", bind);
		m_activeScrollList = new GameObjectBinderWrapBool("active_scrollList", bind);
		m_goEmtyClick = new GameObjectBinderWrapBool("go_emtyClick", bind);
		m_btnEmtyClick = new LDragButtonBinderWrap<UnityAction>("btn_emtyClick", bind);
		m_txtTips2 = new LTextMeshProUGUIBinderWrap<string>("txt_tips2", bind);
		m_activeTips2 = new GameObjectBinderWrapBool("active_tips2", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_gridPet.Dispose();
	}

	public override void Created()
	{
		m_modulePetProperty = AddModule<ModuleFormationPetProperty, GameObject>(this, m_modulePetPropertyRT.gameObject);
		m_modulePetTrainInfo = AddModule<ModulePetTrainInfo, GameObject>(this, m_moduleTrainInfoRT.gameObject);
		m_modulePetProperty.SetKiboFormationState();
		m_modulePetTrainInfo.SetOnBeforeTrain(OnBeforeTrain);
		m_modulePetTrainInfo.SetOnTrainResult(OnTrainResult);
		m_modulePetTrainInfo.SetOnSelectedAttrChanged(OnSelectedAttrChanged);
		m_modulePetTrainInfo.SetOnPartnerCleared(OnPartnerCleared);
		m_cellSort1 = UIEntityRegistry.CreateAndAddEntity<CellSortFilterDropdown, GameObject>(m_cellSort1RT.gameObject, this);
		m_cellSort2 = UIEntityRegistry.CreateAndAddEntity<CellSortFilterDropdown, GameObject>(m_cellSort2RT.gameObject, this);
		m_cellSort3 = UIEntityRegistry.CreateAndAddEntity<CellSortFilterDropdown, GameObject>(m_cellSort3RT.gameObject, this);
		m_gridPet.SetOnDeleteAction(OnPetCellDelete);
		m_gridPet.SetOnAddAction(OnPetCellAdd);
		m_btnSort.Add = OnBtnSortClick;
		m_btnSortType1.Add = OnBtnSortType1Click;
		m_btnSortType2.Add = OnBtnSortType2Click;
		m_btnSortType3.Add = OnBtnSortType3Click;
		m_btnSortMask.Add = () =>
		{
			CloseSortContent();
		};
		m_btnPropertyMask.Add = OnPropertyMaskClick;
		m_btnEmtyClick.Add = OnEmtyClick;
		m_sortType1Title = TDWordsTable.GetValue("ui_pageHomeCenterPetStationedManage_02");
		m_sortType2Title = TDWordsTable.GetValue("ui_pageHomeCenterPetStationedManage_01");
		m_sortType3Title = TDWordsTable.GetValue("ui_pageHomeCenterPetStationedManage_04");
		m_goEmtyClick.Value = false;
		m_activeTips2.Value = false;
		m_txtTips2.Value = string.Empty;
		gameObject.SetActive(value: false);
	}

	public override void OnClose()
	{
		CloseTrain();
		base.OnClose();
	}

	public override void Destroy()
	{
		StopListenStore();
		Clear(ref m_cellSort1);
		Clear(ref m_cellSort2);
		Clear(ref m_cellSort3);
		base.Destroy();
	}

	private void Clear(ref CellSortFilterDropdown cell)
	{
		if (cell != null)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(cell);
			cell.Destroy();
			cell = null;
		}
	}

	public void OpenTrain(ulong petGuid, Action<bool> setPetListActiveCallback, LuaTable sharedAttrInfo)
	{
		if (m_isTrainOpen)
		{
			CloseTrain();
		}
		m_petGuid = petGuid;
		m_setPetListActiveCallback = setPetListActiveCallback;
		LuaShitManager.L_PetStore.DoAction("setPetTrainPartnerContext", petGuid, 0u);
		m_isPetPropertyInitialized = false;
		m_modulePetTrainInfo.SetSharedAttrInfo(sharedAttrInfo);
		CloseTrainResultPage();
		m_goEmtyClick.Value = false;
		InitFilterInfo();
		RefreshPetList();
		RefreshFilteredPetList();
		m_isTrainOpen = true;
		gameObject.SetActive(value: true);
		ReBindGamepadComponent();
		StartListenStore();
		ChangePetModuleStatus(status: false);
	}

	public void CloseTrain()
	{
		if (!m_isTrainOpen)
		{
			StopListenStore();
			m_modulePetTrainInfo.ClearSharedAttrInfo();
			return;
		}
		m_isTrainOpen = false;
		LuaShitManager.L_PetStore.DoAction("setPetTrainPartnerContext", 0uL, 0u);
		StopListenStore();
		CloseTrainResultPage();
		m_modulePetTrainInfo.ResetTrainState();
		m_modulePetTrainInfo.ClearSharedAttrInfo();
		m_filteredPetList.Clear();
		m_index2cell.Clear();
		m_gridPet.Count = 0;
		m_selectedPartnerGuid = 0uL;
		m_selectedAttrId = 0u;
		m_isPetPropertyInitialized = false;
		m_goEmtyClick.Value = false;
		RefreshSelectedAttrTips();
		HidePetProperty();
		m_setPetListActiveCallback?.Invoke(obj: true);
		m_setPetListActiveCallback = null;
		m_petGuid = 0uL;
		m_trainResultPetGuid = 0uL;
		m_trainResultPartnerGuid = 0uL;
		m_trainResultPartnerConfigId = 0;
		m_trainResultPartnerSpecialColor = 0;
		gameObject.SetActive(value: false);
	}

	public bool IsTrainOpen()
	{
		return m_isTrainOpen;
	}

	public void SwitchTrainPet(ulong petGuid)
	{
		if (m_isTrainOpen && petGuid != 0L && m_petGuid != petGuid && StoreManager.GetStore<PetStore>().GetPet(petGuid) != null)
		{
			m_petGuid = petGuid;
			RefreshPetList();
			LuaShitManager.L_PetStore.DoAction("setPetTrainPartnerContext", petGuid, m_selectedAttrId);
			RefreshFilteredPetList();
		}
	}

	private void StartListenStore()
	{
		if (!m_isListeningStore)
		{
			EventAdapter<EPetStoreEvent>.instance.RegisterEvent(EPetStoreEvent.removePet, OnPetRemoved);
			LuaShitManager.L_PetStore.DoStoreListenCallFunc("refreshPetDatas", OnLuaPetRefreshed);
			m_isListeningStore = true;
		}
	}

	private void StopListenStore()
	{
		if (m_isListeningStore)
		{
			EventAdapter<EPetStoreEvent>.instance.UnregisterEvent(EPetStoreEvent.removePet, OnPetRemoved);
			LuaShitManager.L_PetStore.DoStoreUnListenCallFunc("refreshPetDatas", OnLuaPetRefreshed);
			m_isListeningStore = false;
		}
	}

	private void InitFilterInfo()
	{
		m_goSortContent.Value = false;
		m_cellSort1.SetName(m_sortType1Title);
		m_cellSort2.SetName(m_sortType2Title);
		m_cellSort3.SetName(m_sortType3Title);
		m_curFilterType = EFilterType.Grade;
		RefreshSortTitle();
		RefreshSortItemLightState();
	}

	private void RefreshSortTitle()
	{
		switch (m_curFilterType)
		{
		case EFilterType.Grade:
			m_txtSort.Value = m_sortType1Title;
			break;
		case EFilterType.Level:
			m_txtSort.Value = m_sortType2Title;
			break;
		case EFilterType.Labor:
			m_txtSort.Value = m_sortType3Title;
			break;
		case (EFilterType)3:
			break;
		}
	}

	private void RefreshSortItemLightState()
	{
		m_cellSort1.SetActive(m_curFilterType == EFilterType.Grade);
		m_cellSort2.SetActive(m_curFilterType == EFilterType.Level);
		m_cellSort3.SetActive(m_curFilterType == EFilterType.Labor);
	}

	private void FilterPetList()
	{
		m_filteredPetList.Clear();
		if (m_petGuid == 0L)
		{
			return;
		}
		PetStore store = StoreManager.GetStore<PetStore>();
		PetData pet = store.GetPet(m_petGuid);
		if (pet == null)
		{
			return;
		}
		foreach (KeyValuePair<ulong, PetData> item in store.GetOwnPetDic())
		{
			PetData value = item.Value;
			if (value.guid != pet.guid && value.configId == pet.configId && !value.isLock && store.CheckPetCanRelease(value.guid) && HasHigherComprehension(value, pet))
			{
				m_filteredPetList.Add(value);
			}
		}
	}

	private bool HasHigherComprehension(PetData candidate, PetData currentPet)
	{
		for (int i = 0; i < candidate.comprehension.Count; i++)
		{
			Comprehension comprehension = candidate.comprehension.get_Item(i);
			if (m_selectedAttrId != 0 && comprehension.attrId != m_selectedAttrId)
			{
				continue;
			}
			for (int j = 0; j < currentPet.comprehension.Count; j++)
			{
				Comprehension comprehension2 = currentPet.comprehension.get_Item(j);
				if (comprehension.attrId == comprehension2.attrId && comprehension.level > comprehension2.level)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OnSelectedAttrChanged(uint attrId)
	{
		bool flag = m_selectedAttrId != attrId;
		m_selectedAttrId = attrId;
		RefreshSelectedAttrTips();
		if (m_isTrainOpen && flag)
		{
			LuaShitManager.L_PetStore.DoAction("setPetTrainPartnerContext", m_petGuid, attrId);
			if (attrId == 0)
			{
				m_selectedPartnerGuid = 0uL;
				HidePetProperty();
				RefreshSelectState();
				ChangePetModuleStatus(status: false);
			}
			else
			{
				RefreshPetListTitle();
				RefreshFilteredPetList();
				ChangePetModuleStatus(status: true);
			}
		}
	}

	private void OnEmtyClick()
	{
		m_modulePetTrainInfo.ClearTrainSelection();
	}

	public void ClosePartnerList()
	{
		if (m_isTrainOpen)
		{
			m_modulePetTrainInfo.ClearTrainSelection();
			if (m_activeModulePet.Value)
			{
				ChangePetModuleStatus(status: false);
			}
		}
	}

	private void OnPartnerCleared()
	{
		m_selectedPartnerGuid = 0uL;
		HidePetProperty();
	}

	private void RefreshPetListTitle()
	{
		if (m_selectedAttrId == 0)
		{
			m_txtTips1.Value = TDWordsTable.GetValue("ui_pet_train_text_pet_can_be_selected");
			return;
		}
		TDPetLearningenum dataByEnumId = TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance().GetDataByEnumId((int)m_selectedAttrId);
		if (dataByEnumId == null)
		{
			m_txtTips1.Value = TDWordsTable.GetValue("ui_pet_train_text_pet_can_be_selected");
			return;
		}
		string value = TDWordsTable.GetValue("ui_pet_train_text_pet_can_be_selected_with_attribute");
		m_txtTips1.Value = string.Format(value, dataByEnumId.name);
	}

	private void RefreshSelectedAttrTips()
	{
		if (m_selectedAttrId == 0)
		{
			m_activeTips2.Value = false;
			m_txtTips2.Value = string.Empty;
			return;
		}
		TDPetLearningenum dataByEnumId = TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance().GetDataByEnumId((int)m_selectedAttrId);
		if (dataByEnumId == null)
		{
			m_activeTips2.Value = false;
			m_txtTips2.Value = string.Empty;
		}
		else
		{
			m_txtTips2.Value = string.Format(TDWordsTable.GetValue("ui_pet_train_text_pet_select_notice"), dataByEnumId.name);
			m_activeTips2.Value = true;
		}
	}

	private void RefreshFilteredPetList()
	{
		FilterPetList();
		SortFilteredPetList();
		m_index2cell.Clear();
		m_gridPet.Count = 0;
		m_gridPet.Count = Math.Max(m_filteredPetList.Count, PET_SHOW_MIN_NUM);
		m_goEmptyTips.Value = m_filteredPetList.Count == 0;
		m_activeScrollList.Value = m_filteredPetList.Count > 0;
		m_modulePetTrainInfo.SetTrainBtnInteractStatus(m_filteredPetList.Count != 0);
	}

	private void OnPetCellAdd(GameObject go, int index, bool isReload, CellPixelPet cell)
	{
		if (index < 0 || m_filteredPetList.Count == 0)
		{
			return;
		}
		if (index >= m_filteredPetList.Count && !m_goEmptyTips.Value)
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			cell.SetPetDataContent(0uL, luaTable);
			cell.ChangeCellSize(0.9f);
			luaTable.Dispose();
			return;
		}
		PetData petData = m_filteredPetList.get_Item(index);
		LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
		luaTable2.Set("filterType", (int)m_curFilterType);
		luaTable2.Set("isTranPixelCell", value: true);
		ulong petGuid = petData.guid;
		luaTable2.Set<string, Action>("clickCallback", () =>
		{
			OnPetClick(petGuid);
		});
		luaTable2.Set<string, Action>("clickRemoveHandle", () =>
		{
			OnPetClick(petGuid);
		});
		cell.SetPetDataContent(petData.guid, luaTable2);
		cell.ChangeCellSize(0.9f);
		cell.SetTrainReddotActive(m_petGuid, petData.guid, m_selectedPartnerGuid != petData.guid);
		luaTable2.Dispose();
		m_index2cell.set_Item(index, cell);
		cell.SetSelectNew(petData.guid == m_selectedPartnerGuid);
	}

	private void OnPetCellDelete(GameObject go, int index, bool isReload, CellPixelPet cell)
	{
		m_index2cell.Remove(index);
	}

	private void RefreshSelectState()
	{
		foreach (KeyValuePair<int, CellPixelPet> item in m_index2cell)
		{
			int key = item.Key;
			if (key >= 0 && key < m_filteredPetList.Count)
			{
				item.Value.SetSelectNew(m_filteredPetList.get_Item(key).guid == m_selectedPartnerGuid);
				item.Value.SetTrainReddotActive(m_petGuid, m_filteredPetList.get_Item(key).guid, m_selectedPartnerGuid != m_filteredPetList.get_Item(key).guid);
			}
		}
	}

	private void OnPetClick(ulong petGuid)
	{
		if (m_selectedPartnerGuid == petGuid)
		{
			m_selectedPartnerGuid = 0uL;
			HidePetProperty();
			m_modulePetTrainInfo.SetPartnerPet(null);
			RefreshPartnerCellSelectState(petGuid);
			return;
		}
		ulong selectedPartnerGuid = m_selectedPartnerGuid;
		m_selectedPartnerGuid = petGuid;
		m_modulePetProperty.HideAllDetails();
		if (m_isPetPropertyInitialized)
		{
			m_modulePetProperty.RefreshModuleInfo(petGuid);
		}
		else
		{
			ModuleFormationPetPropertyOptions moduleFormationPetPropertyOptions = ClassManager.Get<ModuleFormationPetPropertyOptions>();
			moduleFormationPetPropertyOptions.guid = petGuid;
			moduleFormationPetPropertyOptions.arrowActive = false;
			m_modulePetProperty.InitModules(moduleFormationPetPropertyOptions);
			ClassManager.Free(moduleFormationPetPropertyOptions);
			m_isPetPropertyInitialized = true;
		}
		m_modulePetProperty.CheckTipsHeight(canScroll: true);
		m_goPropertyMask.Value = false;
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(petGuid);
		if (pet != null)
		{
			m_modulePetTrainInfo.SetPartnerPet(pet);
		}
		RefreshPartnerCellSelectState(selectedPartnerGuid);
		RefreshPartnerCellSelectState(petGuid);
		ChangePetModuleStatus(status: true);
	}

	private void RefreshPartnerCellSelectState(ulong partnerGuid)
	{
		if (partnerGuid == 0L)
		{
			return;
		}
		foreach (KeyValuePair<int, CellPixelPet> item in m_index2cell)
		{
			int key = item.Key;
			if (key >= 0 && key < m_filteredPetList.Count)
			{
				ulong guid = m_filteredPetList.get_Item(key).guid;
				if (guid == partnerGuid)
				{
					item.Value.SetSelectNew(guid == m_selectedPartnerGuid);
					item.Value.SetTrainReddotActive(m_petGuid, guid, m_selectedPartnerGuid != guid);
					break;
				}
			}
		}
	}

	private void OnPropertyMaskClick()
	{
		m_modulePetProperty?.HideAllDetails();
	}

	private void HidePetProperty()
	{
		m_modulePetProperty?.Hide();
		m_goPropertyMask.Value = false;
	}

	private void OnBtnSortClick()
	{
		m_goSortContent.Value = !m_goSortContent.Value;
		m_togArrow.Value = m_goSortContent.Value;
		GameAudioManager.PlaySound(m_goSortContent.Value ? "Play_SFX_System_UI_General_Drop_Open" : "Play_SFX_System_UI_General_Drop_Close");
		NotifySortDropdownContentActive(m_goSortContent.Value);
	}

	private void CloseSortContent()
	{
		m_goSortContent.Value = false;
		m_togArrow.Value = false;
		NotifySortDropdownContentActive(isActive: false);
	}

	private void NotifySortDropdownContentActive(bool isActive)
	{
		if (m_goSortContent.bindData.obj is GameObject dropdownContent)
		{
			UIPageAreaStateMachine.instance.NotifyDropdownContentActive(dropdownContent, isActive);
		}
	}

	private void OnBtnSortType1Click()
	{
		OnSortTypeClick(EFilterType.Grade);
	}

	private void OnBtnSortType2Click()
	{
		OnSortTypeClick(EFilterType.Level);
	}

	private void OnBtnSortType3Click()
	{
		OnSortTypeClick(EFilterType.Labor);
	}

	private void OnSortTypeClick(EFilterType filterType)
	{
		m_curFilterType = filterType;
		CloseSortContent();
		RefreshSortTitle();
		RefreshSortItemLightState();
		SortFilteredPetList();
		m_gridPet.Count = 0;
		m_gridPet.Count = Math.Max(m_filteredPetList.Count, PET_SHOW_MIN_NUM);
		m_goEmptyTips.Value = m_filteredPetList.Count == 0;
		m_activeScrollList.Value = m_filteredPetList.Count > 0;
	}

	private void SortFilteredPetList()
	{
		if (m_curFilterType == EFilterType.Level)
		{
			m_filteredPetList.Sort((PetData petA, PetData petB) =>
			{
				int num = petB.lv.CompareTo(petA.lv);
				return (num == 0) ? petA.guid.CompareTo(petB.guid) : num;
			});
		}
		else if (m_curFilterType == EFilterType.Grade)
		{
			PetStore petStore = StoreManager.GetStore<PetStore>();
			m_filteredPetList.Sort((PetData petA, PetData petB) =>
			{
				int item = petStore.GetPetGradeNew(petA.guid).Item1;
				int item2 = petStore.GetPetGradeNew(petB.guid).Item1;
				int num = item2.CompareTo(item);
				return (num == 0) ? petA.guid.CompareTo(petB.guid) : num;
			});
		}
	}

	private void OnPetRemoved(EPetStoreEvent id, VarList args)
	{
		PetStore store = StoreManager.GetStore<PetStore>();
		for (int i = 0; i < m_filteredPetList.Count; i++)
		{
			if (!store.petDic.ContainsKey(m_filteredPetList.get_Item(i).guid))
			{
				RefreshPetList();
				RefreshFilteredPetList();
				break;
			}
		}
	}

	private void RefreshPetList()
	{
		m_selectedPartnerGuid = 0uL;
		HidePetProperty();
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(m_petGuid);
		if (pet != null)
		{
			m_modulePetTrainInfo.SetTrainPet(pet);
		}
		else
		{
			m_modulePetTrainInfo.SetPartnerPet(null);
		}
	}

	private void OnBeforeTrain(ulong trainGuid, ulong partnerGuid)
	{
		m_trainResultPetGuid = trainGuid;
		m_trainResultPartnerGuid = partnerGuid;
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(partnerGuid);
		m_trainResultPartnerConfigId = pet?.configId ?? 0;
		m_trainResultPartnerSpecialColor = pet?.GetSpecialColorParam() ?? 0;
	}

	private void OnTrainResult(bool isSuccess, uint deltaAttrId, int deltaValue, int previousLevel, int currentLevel, Rewards reward)
	{
		UIManager.Open("PagePetTrainResult", new PagePetTrainResultOptions
		{
			TrainPetGuid = m_trainResultPetGuid,
			PartnerPetGuid = m_trainResultPartnerGuid,
			PartnerConfigId = m_trainResultPartnerConfigId,
			PartnerSpecialColor = m_trainResultPartnerSpecialColor,
			IsSuccess = isSuccess,
			DeltaAttrId = deltaAttrId,
			DeltaValue = deltaValue,
			PreviousLevel = previousLevel,
			CurrentLevel = currentLevel,
			Reward = reward
		});
	}

	private static void CloseTrainResultPage()
	{
		if (UIManager.GetPage("PagePetTrainResult") != null)
		{
			UIManager.Close("PagePetTrainResult");
		}
	}

	private void OnLuaPetRefreshed()
	{
		m_modulePetTrainInfo.RefreshTrainPetDisplay();
		RefreshFilteredPetList();
	}

	private void ChangePetModuleStatus(bool status)
	{
		if (m_activeModulePet.Value != status)
		{
			GameAudioManager.PlaySound(status ? "Play_SFX_System_UI_General_Halfscreen_Open" : "Play_SFX_System_UI_General_Halfscreen_Close");
		}
		m_activeBg.Value = status;
		m_activeModulePet.Value = status;
		m_setPetListActiveCallback?.Invoke(!status);
		RefreshTopBarThemeStyle();
	}

	public void RefreshTopBarThemeStyle()
	{
		int topBarThemeStyle = (m_activeModulePet.Value ? 2 : 0);
		string topBarBackName = (m_activeModulePet.Value ? TDWordsTable.GetValue("ui_text_title_pet_train_02") : TDWordsTable.GetValue("ui_text_title_pet_train_01"));
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarBackName(topBarBackName);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarThemeStyle(topBarThemeStyle);
	}
}
