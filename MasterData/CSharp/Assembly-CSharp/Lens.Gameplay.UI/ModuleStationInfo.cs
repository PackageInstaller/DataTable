using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Gameplay.UI.Page.Common;
using Lens.Framework.Managers;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleStationInfo : UIModule
{
	private struct LaborTagData
	{
		public uint LaborId;

		public uint LaborGrade;

		public uint TalentId;
	}

	protected const string PET_ICON_ACTIVE = "petIconActive";

	protected const string IMG_BUILD = "img_build";

	protected const string PET_ICON_OUT_LINE_ACTIVE = "petIconOutLineActive";

	protected const string ADD_PET_ACTIVE = "addPetActive";

	protected const string TOGGLE_HAS_PET = "toggle_hasPet";

	protected const string IMG_TALENT_ICON = "img_talentIcon";

	protected const string TXT_TALENT_LEVEL = "txt_talentLevel";

	protected const string TXT_TALENT_DESC = "txt_talentDesc";

	protected const string IMG_TALENT_FRAME_BG = "img_talentFrameBg";

	protected const string IMG_TALENT_ICON_LIGHT = "img_talentIconLight";

	protected const string LIST_PET_HOME_LABOR_TAG = "list_petHomeLaborTag";

	protected const string ACTIVE_SAIETY_ACCESSORY = "active_saiety_accessory";

	protected const string GO_PROGRESS = "go_progress";

	protected const string TXT_ACCESSORY_TIP = "txt_accessoryTip";

	protected const string ACTIVE_ACCESSORY_TIP = "active_accessoryTip";

	protected const string IMG_ACCESSORY_ICON = "img_accessoryIcon";

	protected const string IMG_SATIETY = "img_satiety";

	protected const string ACTIVE_IMG_SATIETY = "active_imgSatiety";

	protected const string ACTIVE_WORK_DESC = "active_workDesc";

	protected const string TXT_WORK_DESC = "txt_workDesc";

	protected const string ON_CLICK_ADD_PET_BTN = "onClick_addPetBtn";

	protected const string ON_CLICK_SWITCH_PET_BTN = "onClick_switchPetBtn";

	protected GameObjectBinderWrapBool m_petIconActive;

	protected LImageBinderWrap<string> m_imgBuild;

	protected GameObjectBinderWrapBool m_petIconOutLineActive;

	protected GameObjectBinderWrapBool m_addPetActive;

	protected LToggleBinderWrapBool m_toggleHasPet;

	protected LImageBinderWrap<string> m_imgTalentIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTalentLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTalentDesc;

	protected LImageBinderWrap<string> m_imgTalentFrameBg;

	protected LImageBinderWrap<string> m_imgTalentIconLight;

	protected LListBinderModuleWrap<CellTagPetHomeLabor> m_listPetHomeLaborTag;

	protected GameObjectBinderWrapBool m_activeSaietyAccessory;

	protected GameObjectBinderWrapBool m_goProgress;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAccessoryTip;

	protected GameObjectBinderWrapBool m_activeAccessoryTip;

	protected LImageBinderWrap<string> m_imgAccessoryIcon;

	protected LImageBinderWrap<string> m_imgSatiety;

	protected GameObjectBinderWrapBool m_activeImgSatiety;

	protected GameObjectBinderWrapBool m_activeWorkDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtWorkDesc;

	protected LButtonBinderWrap<UnityAction> m_onClickAddPetBtn;

	protected LButtonBinderWrap<UnityAction> m_onClickSwitchPetBtn;

	protected const string RECT_ADD_BTN = "rect_addBtn";

	protected const string RECT_SWITCH_BTN = "rect_switchBtn";

	protected const string MESH_RENDERER_GO_PROGRESS = "meshRenderer_goProgress";

	protected const string PROGRESS_MATERIAL_TEMP = "progressMaterialTemp";

	protected const string RECT_MODULE_STATION_BUILDING_TOP = "rect_module_stationBuildingTop";

	protected const string RECT_MODULE_PET_ICON = "rect_module_petIcon";

	protected const string RECT_MODULE_BUILD_FRAME_TEXTURE = "rect_module_buildFrameTexture";

	protected const string RECT_MODULE_PET_ICON_OUT_LINE = "rect_module_petIconOutLine";

	protected RectTransform m_rectAddBtn;

	protected RectTransform m_rectSwitchBtn;

	protected MeshRenderer m_meshRendererGoProgress;

	protected MeshRenderer m_progressMaterialTemp;

	protected RectTransform m_rectModuleStationBuildingTop;

	protected RectTransform m_rectModulePetIcon;

	protected RectTransform m_rectModuleBuildFrameTexture;

	protected RectTransform m_rectModulePetIconOutLine;

	private const int FrameTextureConfigId_Ranch = 17;

	private const string SatietyLevel1TexPath = "UI/Atlas/PageHomeBuilding/tex_homebuilding_dec_kibohungry_fx1.png";

	private const string SatietyLevel2TexPath = "UI/Atlas/PageHomeBuilding/tex_homebuilding_dec_kibohungry_fx2.png";

	private static readonly List<int> CommonPetSizeList = new List<int> { 1, 2, 3, 4 };

	private ulong m_guid;

	private EStationType m_stationType;

	private int m_capacityId;

	private int m_needCapacityId;

	private List<int> m_needLaborType = new List<int>();

	private List<int> m_petSize = new List<int>();

	private uint m_buildType;

	private ulong m_buildGuid;

	private ulong m_selectGuid;

	private ulong m_souceBuildGuid;

	private int m_collectionId;

	private int m_blockId;

	private int m_homeCollectionBuildId;

	private int m_buildingType;

	private bool m_previewPet;

	private bool m_previewPetSelected;

	private uint m_selectLaborGrade;

	private bool m_isProduct;

	private bool m_gamepadShortCutEnable;

	private ModuleStationBuildingTop m_moduleBuildingTop;

	private ModulePetFrameIcon m_modulePetIcon;

	private ModulePetFrameIcon m_modulePetIconOutLine;

	private ModuleFrameTextureCSharp m_moduleBuildFrameTexture;

	private readonly List<LaborTagData> m_matchedLaborInfos = new List<LaborTagData>();

	public Action<ulong> OnRefreshPreviewPetGuidFunc;

	private HomeStore m_homeStore => StoreManager.GetStore<HomeStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectAddBtn = bind.GetComponent<RectTransform>("rect_addBtn");
		m_rectSwitchBtn = bind.GetComponent<RectTransform>("rect_switchBtn");
		m_meshRendererGoProgress = bind.GetComponent<MeshRenderer>("meshRenderer_goProgress");
		m_progressMaterialTemp = bind.GetComponent<MeshRenderer>("progressMaterialTemp");
		m_rectModuleStationBuildingTop = bind.GetComponent<RectTransform>("rect_module_stationBuildingTop");
		m_rectModulePetIcon = bind.GetComponent<RectTransform>("rect_module_petIcon");
		m_rectModuleBuildFrameTexture = bind.GetComponent<RectTransform>("rect_module_buildFrameTexture");
		m_rectModulePetIconOutLine = bind.GetComponent<RectTransform>("rect_module_petIconOutLine");
		m_petIconActive = new GameObjectBinderWrapBool("petIconActive", bind);
		m_imgBuild = new LImageBinderWrap<string>("img_build", bind);
		m_petIconOutLineActive = new GameObjectBinderWrapBool("petIconOutLineActive", bind);
		m_addPetActive = new GameObjectBinderWrapBool("addPetActive", bind);
		m_toggleHasPet = new LToggleBinderWrapBool("toggle_hasPet", bind);
		m_imgTalentIcon = new LImageBinderWrap<string>("img_talentIcon", bind);
		m_txtTalentLevel = new LTextMeshProUGUIBinderWrap<string>("txt_talentLevel", bind);
		m_txtTalentDesc = new LTextMeshProUGUIBinderWrap<string>("txt_talentDesc", bind);
		m_imgTalentFrameBg = new LImageBinderWrap<string>("img_talentFrameBg", bind);
		m_imgTalentIconLight = new LImageBinderWrap<string>("img_talentIconLight", bind);
		m_listPetHomeLaborTag = new LListBinderModuleWrap<CellTagPetHomeLabor>("list_petHomeLaborTag", bind, this);
		m_activeSaietyAccessory = new GameObjectBinderWrapBool("active_saiety_accessory", bind);
		m_goProgress = new GameObjectBinderWrapBool("go_progress", bind);
		m_txtAccessoryTip = new LTextMeshProUGUIBinderWrap<string>("txt_accessoryTip", bind);
		m_activeAccessoryTip = new GameObjectBinderWrapBool("active_accessoryTip", bind);
		m_imgAccessoryIcon = new LImageBinderWrap<string>("img_accessoryIcon", bind);
		m_imgSatiety = new LImageBinderWrap<string>("img_satiety", bind);
		m_activeImgSatiety = new GameObjectBinderWrapBool("active_imgSatiety", bind);
		m_activeWorkDesc = new GameObjectBinderWrapBool("active_workDesc", bind);
		m_txtWorkDesc = new LTextMeshProUGUIBinderWrap<string>("txt_workDesc", bind);
		m_onClickAddPetBtn = new LButtonBinderWrap<UnityAction>("onClick_addPetBtn", bind);
		m_onClickSwitchPetBtn = new LButtonBinderWrap<UnityAction>("onClick_switchPetBtn", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listPetHomeLaborTag.Dispose();
	}

	public override void Created()
	{
		m_modulePetIcon = AddModuleMulti<ModulePetFrameIcon, GameObject>(this, m_rectModulePetIcon.gameObject);
		m_modulePetIconOutLine = AddModuleMulti<ModulePetFrameIcon, GameObject>(this, m_rectModulePetIconOutLine.gameObject);
		m_moduleBuildFrameTexture = AddModule<ModuleFrameTextureCSharp, GameObject>(this, m_rectModuleBuildFrameTexture.gameObject);
		m_moduleBuildingTop = AddModule<ModuleStationBuildingTop, GameObject>(this, m_rectModuleStationBuildingTop.gameObject);
		m_listPetHomeLaborTag.SetOnAddAction(OnLaborTagAdded);
		m_onClickAddPetBtn.Add = OnClickAddPetBtn;
		m_onClickSwitchPetBtn.Add = OnClickSwitchPetBtn;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		EventAdapter<EPetStoreEvent>.instance.RegisterEvent(EPetStoreEvent.refreshSatiety, OnEvent_RefreshSatiety);
		EventAdapter<EPetStoreEvent>.instance.RegisterEvent(EPetStoreEvent.refreshPet, OnEvent_RefreshPetEvent);
		LuaShitManager.L_ProductStore.DoStoreListenCallFunc("productStore_refreshHomeProduct", OnEvent_RefreshHomeProduct);
	}

	public override void OnClose()
	{
		EventAdapter<EPetStoreEvent>.instance.UnregisterEvent(EPetStoreEvent.refreshSatiety, OnEvent_RefreshSatiety);
		EventAdapter<EPetStoreEvent>.instance.UnregisterEvent(EPetStoreEvent.refreshPet, OnEvent_RefreshPetEvent);
		LuaShitManager.L_ProductStore.DoStoreUnListenCallFunc("productStore_refreshHomeProduct", OnEvent_RefreshHomeProduct);
		m_onClickAddPetBtn.Remove = OnClickAddPetBtn;
		m_onClickSwitchPetBtn.Remove = OnClickSwitchPetBtn;
		base.OnClose();
	}

	private void OnEvent_RefreshSatiety(EPetStoreEvent id, VarList args)
	{
		RefreshSatiety();
	}

	private void OnEvent_RefreshPetEvent(EPetStoreEvent id, VarList args)
	{
		RefreshPet();
	}

	private void OnEvent_RefreshHomeProduct()
	{
		RefreshPet();
	}

	private void OnClickAddPetBtn()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(91))
		{
			DealChangePet();
		}
		EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeProductCloseTargetInfo);
	}

	private void OnClickSwitchPetBtn()
	{
		DealChangePet();
	}

	private void DealChangePet()
	{
		OpenStationPage();
	}

	private void OpenStationPage()
	{
		Action<ulong, bool, int> value = (ulong petGuid, bool isOutHomeHub, int capacityId) =>
		{
			if (m_stationType == EStationType.Ranch)
			{
				m_homeStore.ReqSetGatherPet((uint)m_blockId, petGuid, (int errorCode, object msgData) =>
				{
					RefreshPet();
				}, isOutHomeHub);
			}
			else if (m_stationType == EStationType.HomeBuilding || m_stationType == EStationType.CollectionManage || m_stationType == EStationType.HomeCollection)
			{
				AzurWorld.petMgr.ReqPetStation(petGuid, m_buildType, (uint)m_buildGuid, (uint)m_souceBuildGuid, isOutHomeHub, (int errorCode, object msgData) =>
				{
					RefreshPet();
				});
			}
			else if (m_stationType == EStationType.Collection)
			{
				AzurWorld.petMgr.ReqPetStation(petGuid, m_buildType, (uint)m_collectionId, (uint)m_souceBuildGuid, isOutHomeHub, (int errorCode, object msgData) =>
				{
					RefreshPet();
				});
			}
		};
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("capacityId", m_capacityId);
		if (m_needLaborType != null && m_needLaborType.Count > 1)
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			for (int num = 0; num < m_needLaborType.Count; num++)
			{
				luaTable.Set(num + 1, m_needLaborType.get_Item(num));
			}
			luaOptions.table.Set("needLaborType", luaTable);
		}
		else
		{
			luaOptions.table.Set("needLaborType", GetFirstLaborType());
		}
		luaOptions.table.Set("selectGuid", (!m_previewPetSelected) ? m_selectGuid : 0);
		LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
		for (int num2 = 0; num2 < m_petSize.Count; num2++)
		{
			luaTable2.Set(num2 + 1, m_petSize.get_Item(num2));
		}
		luaOptions.table.Set("petSize", luaTable2);
		luaOptions.table.Set("stationType", (int)m_stationType);
		luaOptions.table.Set("buildGuid", m_buildGuid);
		luaOptions.table.Set("callback", value);
		UIManager.Open("pageStation", luaOptions);
	}

	public void InitBuilding(uint buildingGuid, bool previewPet = false)
	{
		m_guid = buildingGuid;
		m_stationType = EStationType.HomeBuilding;
		HomeBuildData buildData = m_homeStore.GetBuildData(buildingGuid);
		if (buildData == null)
		{
			return;
		}
		TDHomeBuildingProduction data = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData((int)buildData.buildId);
		m_capacityId = data.petHomeAttribute;
		SetNeedLaborTypeList(data.laborType);
		SetPetSizeList(data.petSize);
		m_buildType = 1u;
		m_buildGuid = buildingGuid;
		m_selectGuid = buildData.petGuid;
		m_previewPet = previewPet;
		m_previewPetSelected = false;
		if (m_previewPet && IsEmpty(m_selectGuid))
		{
			m_selectGuid = GetPreviewPetGuid();
			m_previewPetSelected = !IsEmpty(m_selectGuid);
		}
		m_buildingType = HomeUtil.GetBuildingType(buildingGuid);
		TDHomeBuilding data2 = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildData.buildId);
		if (buildData.products != null && buildData.products.Count > 0)
		{
			List<HomeBuildProductData> products = buildData.products;
			if (products.get_Item(products.Count - 1).totalCount != 0)
			{
				m_moduleBuildFrameTexture.SetFrameId(data2.frameTexture);
				m_imgBuild.Value = "";
				goto IL_0144;
			}
		}
		m_moduleBuildFrameTexture.SetFrameId(0);
		m_imgBuild.Value = data2.buildingPixelIcon.SafeGetData(0);
		goto IL_0144;
		IL_0144:
		m_moduleBuildingTop.InitModule(EStationBuildingType.HomeBuilding, (int)buildingGuid);
		RefreshView();
	}

	public void InitRanch(int blockId)
	{
		m_stationType = EStationType.Ranch;
		m_capacityId = 6001;
		SetNeedLaborTypeList(9);
		SetPetSizeList(CommonPetSizeList);
		HomeRanchData ranchData = m_homeStore.GetRanchData((uint)blockId);
		m_blockId = blockId;
		m_buildingType = 53;
		m_selectGuid = ranchData?.harvestPetGuid ?? 0;
		m_moduleBuildFrameTexture.SetFrameId(17);
		m_moduleBuildingTop.InitModule(EStationBuildingType.Ranch, 0, blockId);
		RefreshView();
	}

	public void SetHomeCollectionModule(uint buildingGuid, int homeCollectionBuildId)
	{
		m_guid = buildingGuid;
		m_stationType = EStationType.HomeCollection;
		m_homeCollectionBuildId = homeCollectionBuildId;
		m_buildingType = HomeUtil.GetBuildingType(buildingGuid);
		TDHomeBuildingHomecollection data = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(homeCollectionBuildId);
		HomeBuildData buildData = m_homeStore.GetBuildData(buildingGuid);
		m_capacityId = data.petCapacity;
		SetNeedLaborTypeList(data.laborType);
		SetPetSizeList(data.petSize);
		m_buildType = 1u;
		m_buildGuid = buildingGuid;
		m_selectGuid = buildData?.petGuid ?? 0;
		m_previewPetSelected = false;
		if (m_previewPet && IsEmpty(m_selectGuid))
		{
			m_selectGuid = GetPreviewPetGuid();
			m_previewPetSelected = !IsEmpty(m_selectGuid);
		}
		if (m_homeStore.HomeCollectModule.LuaGetHomeCollectionIsWorking(buildingGuid))
		{
			m_moduleBuildFrameTexture.SetFrameId(data.frameTexture);
			m_imgBuild.Value = "";
		}
		else
		{
			TDHomeBuilding data2 = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(homeCollectionBuildId);
			m_moduleBuildFrameTexture.SetFrameId(0);
			m_imgBuild.Value = data2.buildingPixelIcon.SafeGetData(0);
		}
		m_moduleBuildingTop.InitModule(EStationBuildingType.HomeCollection, 0, 0, 0, homeCollectionBuildId);
		RefreshView();
	}

	private void SetCollectionManageModule(uint buildingGuid)
	{
		m_guid = buildingGuid;
		m_stationType = EStationType.CollectionManage;
		HomeBuildData buildData = m_homeStore.GetBuildData(buildingGuid);
		m_capacityId = 5002;
		SetPetSizeList(CommonPetSizeList);
		m_buildType = 2u;
		m_buildGuid = buildingGuid;
		m_selectGuid = buildData?.petGuid ?? 0;
		if (buildData != null)
		{
			TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildData.buildId);
			m_imgBuild.Value = data.buildingPixelIcon.SafeGetData(0);
		}
		m_moduleBuildingTop.InitModule(EStationBuildingType.HomeBuilding, (int)buildingGuid);
		RefreshView();
	}

	public void SetAttributionProduct(bool isProduct)
	{
		m_isProduct = isProduct;
	}

	public void SetPreviewPetIconColor(Color color)
	{
		m_modulePetIcon.SetColor(color);
		m_modulePetIconOutLine.SetColor(color);
	}

	public int NeedLaborType()
	{
		return GetFirstLaborType();
	}

	private void RefreshPet()
	{
		m_activeAccessoryTip.Value = false;
		switch (m_stationType)
		{
		case EStationType.Ranch:
			InitRanch(m_blockId);
			break;
		case EStationType.HomeBuilding:
			InitBuilding((uint)m_buildGuid, m_previewPet);
			break;
		case EStationType.HomeCollection:
			SetHomeCollectionModule((uint)m_buildGuid, m_homeCollectionBuildId);
			break;
		case EStationType.CollectionManage:
			SetCollectionManageModule((uint)m_buildGuid);
			break;
		}
		if (m_buildingType == 8)
		{
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeProductAccessoryRefresh);
		}
	}

	private void RefreshView()
	{
		bool flag = !IsEmpty(m_selectGuid);
		m_petIconActive.Value = flag;
		m_petIconOutLineActive.Value = flag;
		m_toggleHasPet.Value = flag;
		m_addPetActive.Value = !flag;
		if (m_addPetActive.Value)
		{
			IntegrateModule_SystemUnlock systemUnlockModule = AzurWorld.IntegrateMgr.SystemUnlockModule;
			int systemId = 91;
			m_addPetActive.Value = systemUnlockModule.getSystemIsOpen(systemId) || systemUnlockModule.CanButtonShow(systemId);
		}
		if (flag)
		{
			m_modulePetIcon.SetGuid(m_selectGuid, autoPlay: true);
			m_modulePetIconOutLine.SetGuid(m_selectGuid, autoPlay: true);
			RefreshPetTalent(m_selectGuid);
			RefreshHomeLaborTag();
		}
		RefreshSatiety();
		RefreshWorkDesc();
	}

	private void RefreshSatiety()
	{
		if (IsEmpty(m_selectGuid))
		{
			m_activeSaietyAccessory.Value = false;
			m_activeImgSatiety.Value = false;
			return;
		}
		PetData petItem = AzurWorld.petMgr.GetPetItem(m_selectGuid);
		if (petItem == null)
		{
			m_activeSaietyAccessory.Value = false;
			m_activeImgSatiety.Value = false;
			return;
		}
		uint satietyVal = petItem.GetSatietyVal();
		int maxSatietyVal = petItem.GetMaxSatietyVal();
		m_activeSaietyAccessory.Value = false;
		float num = TDCommonPetSatietyTable.GetSatietyMax(1) * (float)maxSatietyVal;
		float num2 = TDCommonPetSatietyTable.GetSatietyMax(2) * (float)maxSatietyVal;
		m_activeImgSatiety.Value = (float)satietyVal <= num2;
		if ((float)satietyVal <= num)
		{
			m_imgSatiety.Value = "UI/Atlas/PageHomeBuilding/tex_homebuilding_dec_kibohungry_fx1.png";
		}
		else if ((float)satietyVal <= num2)
		{
			m_imgSatiety.Value = "UI/Atlas/PageHomeBuilding/tex_homebuilding_dec_kibohungry_fx2.png";
		}
	}

	private void RefreshWorkDesc()
	{
		string value = "";
		if (m_previewPetSelected)
		{
			value = TDWordsTable.GetValue("ui_homebuilding_setstate_01");
		}
		else
		{
			PetData petItem = AzurWorld.petMgr.GetPetItem(m_selectGuid);
			if (petItem != null && petItem.GetIsStationLock())
			{
				value = TDWordsTable.GetValue("ui_homebuilding_setstate_03");
			}
			else if (m_stationType == EStationType.Ranch)
			{
				if (!IsEmpty(m_selectGuid))
				{
					value = TDWordsTable.GetValue("ui_homebuilding_setstate_02");
				}
			}
			else if (!IsEmpty(m_buildGuid) && !IsEmpty(m_selectGuid))
			{
				value = TDWordsTable.GetValue("ui_homebuilding_setstate_02");
			}
		}
		ulong obj = IsPreviewPet();
		if (string.IsNullOrEmpty(value))
		{
			m_activeWorkDesc.Value = false;
			OnRefreshPreviewPetGuidFunc?.Invoke(obj);
		}
		else
		{
			m_activeWorkDesc.Value = true;
			m_txtWorkDesc.Value = value;
			OnRefreshPreviewPetGuidFunc?.Invoke(obj);
		}
	}

	private void RefreshPetTalent(ulong petGuid)
	{
		if (m_buildingType == 0)
		{
			MJLog.LogError("refreshPetTalent no _buildingType");
			return;
		}
		PetData petItem = AzurWorld.petMgr.GetPetItem(petGuid);
		if (petItem == null)
		{
			return;
		}
		List<laborInfo> laborInfoList = petItem.GetLaborInfoList();
		uint num = 0u;
		for (int i = 0; i < laborInfoList.Count; i++)
		{
			laborInfo laborInfo2 = laborInfoList.get_Item(i);
			if (IsLaborTypeMatch(laborInfo2.laborId))
			{
				num = laborInfo2.laborGrade;
			}
		}
		if (num == 0)
		{
			MJLog.LogError("refreshPetTalent no laborGrade");
			return;
		}
		TDHomeBuildingType data = TDBaseTable<TDHomeBuildingTypeTable, TDHomeBuildingType, int>.GetData(m_buildingType);
		int num2 = Mathf.FloorToInt((float)m_homeStore.HomeBuffModule.GetBuildingLaborBuffValue(m_buildingType, (int)num) / 10000f * 100f);
		string arg = $"{num2}%";
		m_txtTalentDesc.Value = StringTool.Format(data.labordesc.value, arg);
	}

	private void RefreshHomeLaborTag()
	{
		PetData petItem = AzurWorld.petMgr.GetPetItem(m_selectGuid);
		if (petItem == null)
		{
			m_listPetHomeLaborTag.Count = 0;
			return;
		}
		List<laborInfo> laborInfoList = petItem.GetLaborInfoList();
		m_matchedLaborInfos.Clear();
		for (int i = 0; i < laborInfoList.Count; i++)
		{
			laborInfo laborInfo2 = laborInfoList.get_Item(i);
			if (IsLaborTypeMatch(laborInfo2.laborId))
			{
				m_selectLaborGrade = laborInfo2.laborGrade;
				m_matchedLaborInfos.Add(new LaborTagData
				{
					LaborId = laborInfo2.laborId,
					LaborGrade = laborInfo2.laborGrade,
					TalentId = GetLaborTalentId(laborInfo2.laborId, petItem.talentIds)
				});
			}
		}
		m_listPetHomeLaborTag.Count = m_matchedLaborInfos.Count;
	}

	private void OnLaborTagAdded(GameObject go, int idx, bool _, CellTagPetHomeLabor cell)
	{
		if (idx >= 0 && idx < m_matchedLaborInfos.Count)
		{
			LaborTagData laborTagData = m_matchedLaborInfos.get_Item(idx);
			cell.RefreshUI(laborTagData.LaborId, laborTagData.LaborGrade, laborTagData.TalentId);
		}
	}

	private bool IsStationed(ulong petGuid)
	{
		return AzurWorld.petMgr.GetPetItem(petGuid)?.GetIsInHomeHub() ?? false;
	}

	private ulong GetPreviewPetGuid()
	{
		PetStore store = StoreManager.GetStore<PetStore>();
		ulong result = 0uL;
		uint num = 0u;
		int num2 = 0;
		bool flag = false;
		foreach (KeyValuePair<ulong, PetData> item in store.GetOwnPetDic())
		{
			PetData value = item.Value;
			if (TryGetPreviewCandidate(value, out var laborGrade) && (!flag || laborGrade > num || (laborGrade == num && value.lv > num2)))
			{
				flag = true;
				result = value.guid;
				num = laborGrade;
				num2 = value.lv;
			}
		}
		return result;
	}

	private bool TryGetPreviewCandidate(PetData v, out uint laborGrade)
	{
		laborGrade = 0u;
		if (!IsStationed(v.guid))
		{
			return false;
		}
		if (v.GetGamePlayStatus() != PetState.PetHub)
		{
			return false;
		}
		TDPetHomeTalent data = TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetData(v.configId);
		List<laborInfo> laborInfoList = v.GetLaborInfoList();
		if (data.rowOffset == 0 || laborInfoList.Count <= 0)
		{
			return false;
		}
		if (m_petSize == null || !m_petSize.Contains(data.sizeType))
		{
			return false;
		}
		if (m_needLaborType == null || m_needLaborType.Count == 0)
		{
			return false;
		}
		bool flag = false;
		for (int i = 0; i < laborInfoList.Count; i++)
		{
			laborInfo laborInfo2 = laborInfoList.get_Item(i);
			if (IsLaborTypeMatch(laborInfo2.laborId) && (!flag || laborInfo2.laborGrade > laborGrade))
			{
				flag = true;
				laborGrade = laborInfo2.laborGrade;
			}
		}
		return flag;
	}

	public ulong IsPreviewPet()
	{
		if (!m_previewPetSelected)
		{
			return 0uL;
		}
		return m_selectGuid;
	}

	private bool IsEmpty(ulong v)
	{
		return v == 0;
	}

	private bool IsLaborTypeMatch(uint laborId)
	{
		if (m_needLaborType == null || m_needLaborType.Count == 0)
		{
			return false;
		}
		foreach (int item in m_needLaborType)
		{
			if (item == laborId)
			{
				return true;
			}
		}
		return false;
	}

	private uint GetLaborTalentId(uint laborId, List<uint> talents)
	{
		if (talents == null || talents.Count == 0)
		{
			return 0u;
		}
		foreach (uint talent in talents)
		{
			if (laborId == TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetData((int)talent).laborTypeId)
			{
				return talent;
			}
		}
		return 0u;
	}

	private int GetFirstLaborType()
	{
		if (m_needLaborType != null && m_needLaborType.Count > 0)
		{
			return m_needLaborType.get_Item(0);
		}
		return 0;
	}

	private void SetNeedLaborTypeList(List<int> laborTypeList)
	{
		m_needLaborType.Clear();
		m_needLaborType.AddRange(laborTypeList);
	}

	private void SetNeedLaborTypeList(int laborId)
	{
		m_needLaborType.Clear();
		m_needLaborType.Add(laborId);
	}

	private void SetPetSizeList(List<int> petSizeList)
	{
		m_petSize.Clear();
		m_petSize.AddRange(petSizeList);
	}
}
