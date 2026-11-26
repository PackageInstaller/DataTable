using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleStationBuildingTop : UIModule
{
	protected const string TXT_BUILD_NAME = "txt_buildName";

	protected const string TXT_BUILD_LEVEL = "txt_buildLevel";

	protected const string TOGGLE_LV_MAX = "toggle_lvMax";

	protected const string ACTIVE_IMG_ONHOVER = "active_imgOnhover";

	protected const string ACTIVE_LEVEL_UP_BTN = "active_levelUpBtn";

	protected const string ACTIVE_LEVEL_DEC = "active_levelDec";

	protected const string ON_CLICK_UPGRADE_BTN = "onClick_upgradeBtn";

	protected const string ON_POINT_ENTER_UPGRADE_BTN = "onPointEnter_upgradeBtn";

	protected const string ON_POINT_EXIT_UPGRADE_BTN = "onPointExit_upgradeBtn";

	protected LTextMeshProUGUIBinderWrap<string> m_txtBuildName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBuildLevel;

	protected LToggleBinderWrapBool m_toggleLvMax;

	protected GameObjectBinderWrapBool m_activeImgOnhover;

	protected GameObjectBinderWrapBool m_activeLevelUpBtn;

	protected GameObjectBinderWrapBool m_activeLevelDec;

	protected LButtonBinderWrap<UnityAction> m_onClickUpgradeBtn;

	protected LButtonBinderWrap<UnityAction> m_onPointEnterUpgradeBtn;

	protected LButtonBinderWrap<UnityAction> m_onPointExitUpgradeBtn;

	protected const string RECT_ROOT = "rect_root";

	protected RectTransform m_rectRoot;

	private static readonly Vector2 PosOfPC = new Vector2(59.5f, 42.7f);

	private static readonly Vector2 PosOfOther = new Vector2(15.1f, -50f);

	private EStationBuildingType m_stationBuildingType;

	private int m_buildingGuid;

	private int m_blockId;

	private int m_collectionId;

	private int m_buildId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectRoot = bind.GetComponent<RectTransform>("rect_root");
		m_txtBuildName = new LTextMeshProUGUIBinderWrap<string>("txt_buildName", bind);
		m_txtBuildLevel = new LTextMeshProUGUIBinderWrap<string>("txt_buildLevel", bind);
		m_toggleLvMax = new LToggleBinderWrapBool("toggle_lvMax", bind);
		m_activeImgOnhover = new GameObjectBinderWrapBool("active_imgOnhover", bind);
		m_activeLevelUpBtn = new GameObjectBinderWrapBool("active_levelUpBtn", bind);
		m_activeLevelDec = new GameObjectBinderWrapBool("active_levelDec", bind);
		m_onClickUpgradeBtn = new LButtonBinderWrap<UnityAction>("onClick_upgradeBtn", bind);
		m_onPointEnterUpgradeBtn = new LButtonBinderWrap<UnityAction>("onPointEnter_upgradeBtn", bind);
		m_onPointExitUpgradeBtn = new LButtonBinderWrap<UnityAction>("onPointExit_upgradeBtn", bind);
	}

	public override void Created()
	{
		m_onClickUpgradeBtn.Add = OnClickUpgradeBtn;
		m_onPointEnterUpgradeBtn.Add = OnPointEnterUpgradeBtn;
		m_onPointExitUpgradeBtn.Add = OnPointExitUpgradeBtn;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		LuaShitManager.L_HomeStore.DoStoreListenCallFunc("syncWorldMapHomeItem", OnSyncWorldMapHomeItem);
	}

	public override void OnClose()
	{
		LuaShitManager.L_HomeStore.DoStoreUnListenCallFunc("syncWorldMapHomeItem", OnSyncWorldMapHomeItem);
		base.OnClose();
	}

	public override void Destroy()
	{
		m_onClickUpgradeBtn.Remove = OnClickUpgradeBtn;
		m_onPointEnterUpgradeBtn.Remove = OnPointEnterUpgradeBtn;
		m_onPointExitUpgradeBtn.Remove = OnPointExitUpgradeBtn;
		base.Destroy();
	}

	private void OnPointEnterUpgradeBtn()
	{
		m_activeImgOnhover.Value = true;
	}

	private void OnPointExitUpgradeBtn()
	{
		m_activeImgOnhover.Value = false;
	}

	private void OnClickUpgradeBtn()
	{
		if (m_stationBuildingType == EStationBuildingType.Ranch)
		{
			if (TDBaseTable<TDHomeRanchTable, TDHomeRanch, int>.GetData((int)((StoreManager.GetStore<HomeStore>().GetRanchData((uint)m_blockId)?.lv ?? 1) + 1)).rowOffset == 0)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_pageHomeRanch_02"));
			}
			else
			{
				DispatchCloseTargetInfo();
			}
		}
		else if (m_toggleLvMax.Value)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_home_manage_13"));
		}
		else
		{
			DispatchCloseTargetInfo();
		}
	}

	private void OnSyncWorldMapHomeItem()
	{
		RefreshAll();
	}

	private void RefreshAll()
	{
		switch (m_stationBuildingType)
		{
		case EStationBuildingType.Ranch:
			RefreshRanchBuildingInfo(m_blockId);
			break;
		case EStationBuildingType.Collection:
			RefreshCollectionBuildingInfo(m_collectionId);
			break;
		case EStationBuildingType.HomeCollection:
			RefreshHomeCollectionBuildingInfo(m_buildId);
			break;
		default:
			RefreshHomeBuildingInfo(m_buildingGuid);
			break;
		}
	}

	public void InitModule(EStationBuildingType stationBuildingType, int buildingGuid = 0, int blockId = 0, int collectionId = 0, int buildId = 0)
	{
		m_stationBuildingType = stationBuildingType;
		m_buildingGuid = buildingGuid;
		m_blockId = blockId;
		m_collectionId = collectionId;
		m_buildId = buildId;
		RefreshAll();
	}

	private void RefreshHomeBuildingInfo(int buildingGuid)
	{
		if (buildingGuid == 0)
		{
			return;
		}
		HomeStore store = StoreManager.GetStore<HomeStore>();
		HomeBuildData buildData = store.GetBuildData((uint)buildingGuid);
		if (buildData == null)
		{
			return;
		}
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildData.buildId);
		if (data.rowOffset != 0)
		{
			TDHomeBuildingGroup data2 = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(data.groupId);
			TDHomeBuildingProduction data3 = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData((int)buildData.buildId);
			if (data3.rowOffset != 0 && store.ProductModule.OnGetHomeBuildFunctionType((HomeBuildGroupType)data3.groupId) == HomeBuildFunctionType.EQUIP)
			{
				m_rectRoot.anchoredPosition = (AppConfigManager.IsPcPlatformForUI ? PosOfPC : PosOfOther);
			}
			m_txtBuildName.Value = data2.name.value;
			m_txtBuildLevel.Value = $"Lv.{data.level}";
		}
	}

	private void RefreshRanchBuildingInfo(int blockId)
	{
		TDHomeBlock data = TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetData(blockId);
		if (data.rowOffset != 0)
		{
			uint num = StoreManager.GetStore<HomeStore>().GetRanchData((uint)blockId)?.lv ?? 1;
			m_txtBuildName.Value = TDWordsTable.Get("ui_modulePetInfoNew", data.sequence);
			m_txtBuildLevel.Value = $"Lv.{num}";
		}
	}

	private void RefreshCollectionBuildingInfo(int collectionId)
	{
		if (collectionId == 0)
		{
			return;
		}
		int collectIdByGuid = StoreManager.GetStore<HomeStore>().WorldCollectModule.GetCollectIdByGuid(collectionId);
		if (collectIdByGuid != 0)
		{
			TDHomeBuildingCollection data = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(collectIdByGuid);
			if (data.rowOffset != 0)
			{
				m_txtBuildName.Value = data.name.value;
				m_toggleLvMax.Value = true;
				m_activeLevelDec.Value = true;
				m_activeLevelUpBtn.Value = false;
				m_txtBuildLevel.Value = $"Lv.{data.level}";
			}
		}
	}

	private void RefreshHomeCollectionBuildingInfo(int buildId)
	{
		if (buildId != 0)
		{
			TDHomeBuildingHomecollection data = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(buildId);
			if (data.rowOffset != 0)
			{
				m_txtBuildName.Value = data.name.value;
				m_toggleLvMax.Value = true;
				m_activeLevelDec.Value = true;
				m_activeLevelUpBtn.Value = false;
				m_txtBuildLevel.Value = "Lv.1";
			}
		}
	}

	private void DispatchCloseTargetInfo()
	{
		EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeProductCloseTargetInfo);
	}
}
