using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Common;
using Lens.Gameplay.Home;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageHomeCropPet")]
public class PageHomeCropPet : Page, IEscSystem, IUISystem
{
	protected const string ON_CLICK_BG = "onClick_bg";

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected const string MODULE_FRAME_TEXTURE = "moduleFrameTexture";

	protected const string MODULE_HOME_CROP_BOX_PET = "moduleHomeCropBoxPet";

	protected const string MODULE_HOME_CROP_BOX_PET_HARVEST = "moduleHomeCropBoxPet_harvest";

	protected const string MODULE_HOME_CROP_BOX_PET_WATER = "moduleHomeCropBoxPet_water";

	protected const string MODULE_HOME_PROPERTY = "moduleHomeProperty";

	protected const string MODULE_STATION_BUILDING_TOP = "moduleStationBuildingTop";

	protected const string MODULE_HOME_REWARD_PANEL = "moduleHomeRewardPanel";

	protected RectTransform m_moduleFrameTexture;

	protected RectTransform m_moduleHomeCropBoxPet;

	protected RectTransform m_moduleHomeCropBoxPetHarvest;

	protected RectTransform m_moduleHomeCropBoxPetWater;

	protected RectTransform m_moduleHomeProperty;

	protected RectTransform m_moduleStationBuildingTop;

	protected RectTransform m_moduleHomeRewardPanel;

	private ModuleFrameTextureCSharp m_moduleFrameTextureNode;

	private ModuleHomeCropBoxPet m_moduleHomeCropBoxPetNode;

	private ModuleHomeCropBoxPet m_moduleHomeCropBoxPetWaterNode;

	private ModuleHomeCropBoxPet m_moduleHomeCropBoxPetHarvestNode;

	private ModuleHomeProperty m_moduleHomePropertyNode;

	private ModuleStationBuildingTop m_moduleStationBuildingTopNode;

	private ModuleHomeCropRewardPanel m_moduleHomeRewardPanelNode;

	private int m_buildingGuid;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleFrameTexture = bind.GetComponent<RectTransform>("moduleFrameTexture");
		m_moduleHomeCropBoxPet = bind.GetComponent<RectTransform>("moduleHomeCropBoxPet");
		m_moduleHomeCropBoxPetHarvest = bind.GetComponent<RectTransform>("moduleHomeCropBoxPet_harvest");
		m_moduleHomeCropBoxPetWater = bind.GetComponent<RectTransform>("moduleHomeCropBoxPet_water");
		m_moduleHomeProperty = bind.GetComponent<RectTransform>("moduleHomeProperty");
		m_moduleStationBuildingTop = bind.GetComponent<RectTransform>("moduleStationBuildingTop");
		m_moduleHomeRewardPanel = bind.GetComponent<RectTransform>("moduleHomeRewardPanel");
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClick_bg", bind);
	}

	public override void Created()
	{
		m_moduleFrameTextureNode = AddModule<ModuleFrameTextureCSharp, GameObject>(this, m_moduleFrameTexture.gameObject);
		m_moduleHomeCropBoxPetNode = AddModuleMulti<ModuleHomeCropBoxPet, GameObject>(this, m_moduleHomeCropBoxPet.gameObject);
		m_moduleHomeCropBoxPetWaterNode = AddModuleMulti<ModuleHomeCropBoxPet, GameObject>(this, m_moduleHomeCropBoxPetWater.gameObject);
		m_moduleHomeCropBoxPetHarvestNode = AddModuleMulti<ModuleHomeCropBoxPet, GameObject>(this, m_moduleHomeCropBoxPetHarvest.gameObject);
		m_moduleHomeRewardPanelNode = AddModule<ModuleHomeCropRewardPanel, GameObject>(this, m_moduleHomeRewardPanel.gameObject);
		m_moduleHomePropertyNode = AddModule<ModuleHomeProperty, GameObject>(this, m_moduleHomeProperty.gameObject);
		m_moduleStationBuildingTopNode = AddModule<ModuleStationBuildingTop, GameObject>(this, m_moduleStationBuildingTop.gameObject);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_buildingGuid = (options as LuaUIOptions)?.Get<int>("buildingGuid") ?? 0;
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)StoreManager.GetStore<HomeStore>().GetBuildData((uint)m_buildingGuid).buildId);
		m_moduleFrameTextureNode.SetFrameId(data.frameTexture);
		m_moduleStationBuildingTopNode.InitModule(EStationBuildingType.Crop, m_buildingGuid);
		m_moduleHomeCropBoxPetNode.SetHomeCropPet(m_buildingGuid, EHomeLaborType.PLANT, EHomeLaborId.GENG_ZUO);
		m_moduleHomeCropBoxPetWaterNode.SetHomeCropPet(m_buildingGuid, EHomeLaborType.WATER, EHomeLaborId.JIAO_SHUI);
		m_moduleHomeCropBoxPetHarvestNode.SetHomeCropPet(m_buildingGuid, EHomeLaborType.HARVEST, EHomeLaborId.GENG_ZUO);
		m_moduleHomeRewardPanelNode.InitCropData(m_buildingGuid);
		RefreshAll();
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeBuildSync, OnEvent_HomeBuildSync);
	}

	public override void OnClose()
	{
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnEvent_HomeBuildSync);
		base.OnClose();
	}

	public void OnEsc()
	{
		OnClick_ClosePage();
	}

	private void OnClick_ClosePage()
	{
		UIManager.Close(name);
	}

	private void OnEvent_HomeBuildSync(EHomeStoreEvent homeStoreEvent, VarList varList)
	{
		RefreshAll();
	}

	private void RefreshAll()
	{
		m_moduleHomePropertyNode.SetCropBuild((uint)m_buildingGuid);
	}
}
