using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Gameplay.UI.Page.Common;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellFreeWorkProduction : UIModule
{
	protected const string IS_CHOOSE = "isChoose";

	protected const string COLLECTION_ICON = "collectionIcon";

	protected const string TOGGLE_WORKING_STATUS = "toggleWorkingStatus";

	protected const string TOGGLE_FULL_STATUS = "toggleFullStatus";

	protected const string WORK_PET_ACTIVE = "workPetActive";

	protected const string FOUND_TOGGLE = "foundToggle";

	protected const string LOCATION_NAME = "locationName";

	protected const string ON_CLICK_CHOOSE = "onClick_choose";

	protected const string STATUS_SHOW = "statusShow";

	protected const string TXT_STATUS = "txt_status";

	protected const string STATUS_ICON_SHOW = "statusIconShow";

	protected const string STATUS_ICON = "statusIcon";

	protected const string DECORATE_COLOR = "decorate_color";

	protected const string CREATE_ICON_SHOW = "createIconShow";

	protected const string BUILDING_COLOR = "buildingColor";

	protected const string INDEX_NUM = "indexNum";

	protected const string ITEM_ICON = "itemIcon";

	protected const string MODULE_BUILD_FRAME_TEXTURE = "module_buildFrameTexture";

	protected const string MODULE_PET_PIXEL_ICON = "module_petPixelIcon";

	protected const string BUILDING_FRAME_COLOR = "buildingFrameColor";

	protected const string OPACITY = "opacity";

	protected const string PET_LOCK = "petLock";

	protected const string ON_CLICK_PRODUCTION_BUBBLE = "onClick_ProductionBubble";

	protected const string ON_GAMEPAD_PRODUCTION_BUBBLE = "onGamepad_ProductionBubble";

	protected GameObjectBinderWrapBool m_isChoose;

	protected LImageBinderWrap<string> m_collectionIcon;

	protected LToggleBinderWrapBool m_toggleWorkingStatus;

	protected LToggleBinderWrapBool m_toggleFullStatus;

	protected GameObjectBinderWrapBool m_workPetActive;

	protected LToggleBinderWrapBool m_foundToggle;

	protected LTextMeshProUGUIBinderWrap<string> m_locationName;

	protected LButtonBinderWrap<UnityAction> m_onClickChoose;

	protected GameObjectBinderWrapBool m_statusShow;

	protected LTextMeshProUGUIBinderWrap<string> m_txtStatus;

	protected GameObjectBinderWrapBool m_statusIconShow;

	protected LImageBinderWrap<string> m_statusIcon;

	protected LTextMeshProUGUIBinderWrapColor m_decorateColor;

	protected GameObjectBinderWrapBool m_createIconShow;

	protected LImageBinderWrapColor m_buildingColor;

	protected LTextMeshProUGUIBinderWrap<string> m_indexNum;

	protected LImageBinderWrap<string> m_itemIcon;

	protected UIBindingBinderWrap<ModuleFrameTexture> m_moduleBuildFrameTexture;

	protected UIBindingBinderWrap<ModulePetFrameIcon> m_modulePetPixelIcon;

	protected LFrameAnimImageBinderWrapColor m_buildingFrameColor;

	protected CanvasGroupBinderWrapFloat m_opacity;

	protected GameObjectBinderWrapBool m_petLock;

	protected LButtonBinderWrap<UnityAction> m_onClickProductionBubble;

	protected const string GROUP_DRAG = "group_drag";

	protected const string CELL = "cell";

	protected CanvasGroup m_groupDrag;

	protected RectTransform m_cell;

	public CellFreeWorkProductionData m_UIData;

	public int m_Index;

	private bool bHasRegisterForCurrencyChange;

	public override void BindComponent()
	{
		base.BindComponent();
		m_groupDrag = bind.GetComponent<CanvasGroup>("group_drag");
		m_cell = bind.GetComponent<RectTransform>("cell");
		m_isChoose = new GameObjectBinderWrapBool("isChoose", bind);
		m_collectionIcon = new LImageBinderWrap<string>("collectionIcon", bind);
		m_toggleWorkingStatus = new LToggleBinderWrapBool("toggleWorkingStatus", bind);
		m_toggleFullStatus = new LToggleBinderWrapBool("toggleFullStatus", bind);
		m_workPetActive = new GameObjectBinderWrapBool("workPetActive", bind);
		m_foundToggle = new LToggleBinderWrapBool("foundToggle", bind);
		m_locationName = new LTextMeshProUGUIBinderWrap<string>("locationName", bind);
		m_onClickChoose = new LButtonBinderWrap<UnityAction>("onClick_choose", bind);
		m_statusShow = new GameObjectBinderWrapBool("statusShow", bind);
		m_txtStatus = new LTextMeshProUGUIBinderWrap<string>("txt_status", bind);
		m_statusIconShow = new GameObjectBinderWrapBool("statusIconShow", bind);
		m_statusIcon = new LImageBinderWrap<string>("statusIcon", bind);
		m_decorateColor = new LTextMeshProUGUIBinderWrapColor("decorate_color", bind);
		m_createIconShow = new GameObjectBinderWrapBool("createIconShow", bind);
		m_buildingColor = new LImageBinderWrapColor("buildingColor", bind);
		m_indexNum = new LTextMeshProUGUIBinderWrap<string>("indexNum", bind);
		m_itemIcon = new LImageBinderWrap<string>("itemIcon", bind);
		m_moduleBuildFrameTexture = new UIBindingBinderWrap<ModuleFrameTexture>("module_buildFrameTexture", bind, this);
		m_modulePetPixelIcon = new UIBindingBinderWrap<ModulePetFrameIcon>("module_petPixelIcon", bind, this);
		m_buildingFrameColor = new LFrameAnimImageBinderWrapColor("buildingFrameColor", bind);
		m_opacity = new CanvasGroupBinderWrapFloat("opacity", bind);
		m_petLock = new GameObjectBinderWrapBool("petLock", bind);
		m_onClickProductionBubble = new LButtonBinderWrap<UnityAction>("onClick_ProductionBubble", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleBuildFrameTexture.Dispose();
		m_modulePetPixelIcon.Dispose();
	}

	public override void Created()
	{
		m_onClickChoose.Add = OnClickChoose;
		m_onClickProductionBubble.Add = OnClickProductionBubble;
		LButton obj = m_onClickChoose.bindData.obj as LButton;
		obj.onSelected.AddListener(OnSelectGamepad);
		obj.onDeselected.AddListener(OnDeselectGamepad);
	}

	public override void Destroy()
	{
		CheckUnRegisterEvents();
		base.Destroy();
		LButton obj = m_onClickChoose.bindData.obj as LButton;
		obj.onSelected.RemoveListener(OnSelectGamepad);
		obj.onDeselected.RemoveListener(OnDeselectGamepad);
	}

	private void OnClickProductionBubble()
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		HomeBuildData buildData = store.GetBuildData(m_UIData.BuildingGuid);
		if (buildData != null && buildData.GetBuildType() == WorldMapBuildType.WmbtHomeCollect)
		{
			store.HomeCollectModule.ReqCollectTarget(m_UIData.BuildingGuid, null);
		}
		else
		{
			StoreManager.GetStore<HomeStore>().ProductModule.ReqCollectProduct(m_UIData.BuildingGuid);
		}
	}

	private void OnClickChoose()
	{
		string text = string.Empty;
		TDHomeBuildingProduction data = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData((int)m_UIData.BuildingId, showErrorTips: false);
		if (data != null && HomeConst.BuildingProductionGroup2PageName.ContainsKey(data.groupId))
		{
			text = HomeConst.BuildingProductionGroup2PageName.get_Item(data.groupId);
		}
		else if (HomeConst.BuildType2Page.ContainsKey(m_UIData.BuildType))
		{
			text = HomeConst.BuildType2Page.get_Item(m_UIData.BuildType);
		}
		if (!string.IsNullOrEmpty(text))
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.Set("buildingGuid", m_UIData.BuildingGuid);
			luaOptions.Set("buildingType", m_UIData.BuildType);
			luaOptions.Set("isFromHomeCenter", val: true);
			UIManager.Open(text, luaOptions);
		}
	}

	public override void OnClose()
	{
		CheckUnRegisterEvents();
	}

	public void CheckRegisterEvents()
	{
		if (bHasRegisterForCurrencyChange)
		{
			return;
		}
		HomeStore store = StoreManager.GetStore<HomeStore>();
		HomeBuildData homeBuildData = ((m_UIData.BuildingGuid != 0) ? store.GetBuildData(m_UIData.BuildingGuid) : null);
		if (homeBuildData != null)
		{
			WorldMapBuildType buildType = homeBuildData.GetBuildType();
			uint guid = homeBuildData.guid;
			if (buildType == WorldMapBuildType.WmbtHomeCollect && store.HomeCollectModule.IsElementAltar(guid))
			{
				AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
				bHasRegisterForCurrencyChange = true;
			}
		}
	}

	public void CheckUnRegisterEvents()
	{
		if (bHasRegisterForCurrencyChange)
		{
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
			bHasRegisterForCurrencyChange = false;
		}
	}

	public void RefreshData(HomeHubWorkingBuildingInfo info, int index)
	{
		StoreManager.GetStore<HomeStore>().GetBuildData(info.guid);
		m_UIData.ViewIndex = info.index;
		m_UIData.BuildingGuid = info.guid;
		m_Index = index;
		CheckRegisterEvents();
		RefreshInnerData();
	}

	private void RefreshInnerData()
	{
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(m_UIData.BuildingGuid);
		m_UIData.BuildingId = buildData.GetBuildingConfigId();
		m_UIData.BuildType = (int)buildData.GetBuildType();
		m_UIData.StationedPetGuidList = buildData.GetStationedPetGuidList();
		inputActionBinding.inputIconEnabled = buildData.GetBuildType() != WorldMapBuildType.WmbtHatch;
		RefreshProductionData();
		RefreshBuildingStateDescData();
	}

	private void RefreshProductionData()
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		HomeBuildData buildData = store.GetBuildData(m_UIData.BuildingGuid);
		m_UIData.CanReceiveReward = buildData.CanReward();
		m_UIData.CanReceiveAllProductionQueueReward = !CheckHasUnCompleteProduction();
		if (m_UIData.CanReceiveReward)
		{
			switch (buildData.GetBuildType())
			{
			case WorldMapBuildType.WmbtHatch:
			{
				HomeBuildProductData homeBuildProductData = buildData.products.get_Item(0);
				TDPetEgg data = TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData((int)StoreManager.GetStore<PetStore>().GetEggData(homeBuildProductData.specialGuid).configId);
				m_UIData.DefaultProductionIconPath = ((data.eggImg.Length != 0) ? data.eggImg[0] : "UI/Atlas/Item/tex_icon_petegg_default.png");
				return;
			}
			case WorldMapBuildType.WmbtHomeCollect:
			{
				List<CollectRewardItem> collectCommonItemRewardList = store.HomeCollectModule.GetCollectCommonItemRewardList(m_UIData.BuildingGuid, excludeExp: true);
				if (collectCommonItemRewardList.Count > 0)
				{
					CollectRewardItem collectRewardItem = collectCommonItemRewardList.get_Item(0);
					ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(collectRewardItem.itemType, collectRewardItem.itemId);
					m_UIData.DefaultProductionIconPath = itemConfig.icon;
				}
				else
				{
					m_UIData.DefaultProductionIconPath = "";
				}
				return;
			}
			}
			if (HomeUtil.IsAccessoryProductBuild(m_UIData.BuildingGuid))
			{
				HomeBuildProductData homeBuildProductData2 = buildData.products.get_Item(0);
				uint designatedItemId = homeBuildProductData2.designatedItemId;
				if (designatedItemId != 0)
				{
					int itemType = 15;
					if (TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetData((int)designatedItemId) != null)
					{
						itemType = 33;
					}
					ItemManager.ItemConfigData itemConfig2 = AzurWorld.ItemMgr.getItemConfig(itemType, (int)designatedItemId);
					m_UIData.DefaultProductionIconPath = itemConfig2.icon ?? "";
				}
				else
				{
					TDAccessoryProduct data2 = TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetData((int)homeBuildProductData2.productId);
					if (data2 != null)
					{
						m_UIData.DefaultProductionIconPath = data2.GetDungeonMaterialIcon();
					}
					else
					{
						m_UIData.DefaultProductionIconPath = "UI/Atlas/EquipmentItem/tex_icon_equipment_item_single07.png";
					}
				}
			}
			else
			{
				List<RewardData> list = DataUtil.ParseRewardConfig(TDBaseTable<TDProductsTable, TDProducts, int>.GetData((int)buildData.products.get_Item(0).productId).rewardId);
				if (list != null && list.Count > 0)
				{
					ItemManager.ItemConfigData itemConfig3 = AzurWorld.ItemMgr.getItemConfig(list.get_Item(0).itemType, list.get_Item(0).itemId);
					m_UIData.DefaultProductionIconPath = itemConfig3.icon;
				}
			}
		}
		else
		{
			m_UIData.DefaultProductionIconPath = "";
		}
	}

	private void RefreshBuildingStateDescData()
	{
		if (m_UIData.StationedPetGuidList.Count > 0)
		{
			ulong key = m_UIData.StationedPetGuidList.get_Item(0);
			if (StoreManager.GetStore<PetStore>().petDic.TryGetValue(key, out var value) && value.workPause)
			{
				Dictionary<HomeConst.HomeCenterProductionBuildingStatus, string> homeCenterProductionBuildingStatusText = HomeConst.HomeCenterProductionBuildingStatusText;
				m_UIData.Status = HomeConst.HomeCenterProductionBuildingStatus.Pause;
				m_UIData.BuildingStateDesc = TDWordsTable.GetValue(homeCenterProductionBuildingStatusText.get_Item(m_UIData.Status));
				return;
			}
		}
		m_UIData.BuildingStateDesc = GetBuildingStateDescByProductInfo();
	}

	private string GetBuildingStateDescByProductInfo()
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		HomeBuildData buildData = store.GetBuildData(m_UIData.BuildingGuid);
		if (buildData != null && buildData.GetBuildType() == WorldMapBuildType.WmbtHomeCollect)
		{
			if (buildData.petGuid != 0L)
			{
				if (store.HomeCollectModule.IsBuildCollectFull(buildData.guid))
				{
					m_UIData.Status = HomeConst.HomeCenterProductionBuildingStatus.CanReceiveAllQueueReward;
					return TDWordsTable.GetValue("ui_homemanage_tag_tobeclaimed");
				}
				m_UIData.Status = HomeConst.HomeCenterProductionBuildingStatus.Working;
				return TDWordsTable.GetValue("notice_cellHomeCenterCollection_01");
			}
			m_UIData.Status = HomeConst.HomeCenterProductionBuildingStatus.Free;
			return TDWordsTable.GetValue("ui_cellFastProductQueue_02");
		}
		if (buildData == null || buildData.products == null || buildData.products.Count <= 0)
		{
			m_UIData.Status = HomeConst.HomeCenterProductionBuildingStatus.Free;
			return TDWordsTable.GetValue("ui_cellFastProductQueue_02");
		}
		if (CheckHasUnCompleteProduction())
		{
			m_UIData.Status = HomeConst.HomeCenterProductionBuildingStatus.Working;
			return TDWordsTable.GetValue("notice_cellHomeCenterCollection_01");
		}
		m_UIData.Status = HomeConst.HomeCenterProductionBuildingStatus.CanReceiveAllQueueReward;
		return TDWordsTable.GetValue("ui_homemanage_tag_tobeclaimed");
	}

	private bool CheckHasUnCompleteProduction()
	{
		foreach (HomeBuildProductData product in StoreManager.GetStore<HomeStore>().GetBuildData(m_UIData.BuildingGuid).products)
		{
			if (product.totalCount != 0)
			{
				return true;
			}
		}
		return false;
	}

	public void RefreshView()
	{
		Dictionary<HomeConst.HomeCenterProductionBuildingStatus, string> homeCenterProductionBuildingStatusColor = HomeConst.HomeCenterProductionBuildingStatusColor;
		Dictionary<HomeConst.HomeCenterProductionBuildingStatus, string> homeCenterProductionBuildingStatusIcon = HomeConst.HomeCenterProductionBuildingStatusIcon;
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)m_UIData.BuildingId);
		m_locationName.Value = data.name.value;
		m_collectionIcon.Value = data.buildingPixelIcon.SafeGetData(0);
		m_statusShow.Value = true;
		m_foundToggle.Value = true;
		m_createIconShow.Value = false;
		m_indexNum.Value = StringTool.Format("NO.{0}", m_UIData.ViewIndex + 1);
		HomeConst.HomeCenterProductionBuildingStatus homeCenterProductionBuildingStatus = m_UIData.Status;
		m_buildingColor.Value = Color.white;
		m_buildingFrameColor.Value = Color.white;
		m_txtStatus.Value = GameUtil.FillColor(m_UIData.BuildingStateDesc, homeCenterProductionBuildingStatusColor.get_Item(homeCenterProductionBuildingStatus));
		m_statusIconShow.Value = !string.IsNullOrEmpty(homeCenterProductionBuildingStatusIcon.get_Item(homeCenterProductionBuildingStatus));
		m_statusIcon.Value = homeCenterProductionBuildingStatusIcon.get_Item(homeCenterProductionBuildingStatus);
		ColorUtility.TryParseHtmlString(homeCenterProductionBuildingStatusColor.get_Item(homeCenterProductionBuildingStatus), out var color);
		m_decorateColor.Value = color;
		ref GameObjectBinderWrapBool workPetActive = ref m_workPetActive;
		List<ulong> stationedPetGuidList = m_UIData.StationedPetGuidList;
		workPetActive.Value = stationedPetGuidList != null && stationedPetGuidList.Count > 0;
		ulong num = 0uL;
		if (m_workPetActive.Value)
		{
			num = m_UIData.StationedPetGuidList.get_Item(0);
			m_petLock.Value = StoreManager.GetStore<PetStore>().petDic.get_Item(num).GetIsStationLock();
		}
		m_modulePetPixelIcon.Value.SetGuid(num, autoPlay: true);
		int num2 = 0;
		if (homeCenterProductionBuildingStatus == HomeConst.HomeCenterProductionBuildingStatus.Working)
		{
			num2 = data.frameTexture;
		}
		if (num2 > 0)
		{
			m_moduleBuildFrameTexture.Value.SetFrameId(num2);
			m_buildingColor.Value = new Color(1f, 1f, 1f, 0f);
		}
		else
		{
			m_moduleBuildFrameTexture.Value.SetFrameId(0);
			m_buildingColor.Value = Color.white;
		}
		RefreshProductionUI();
		NewOrResetTimer($"RefreshProduction-{m_UIData.BuildingGuid}", (float _) =>
		{
			RefreshProduction();
		}, 5f, -1);
	}

	public void RefreshProduction()
	{
		RefreshProductionData();
		RefreshProductionUI();
	}

	public void RefreshProductionUI()
	{
		m_itemIcon.Value = m_UIData.DefaultProductionIconPath;
		m_toggleWorkingStatus.Value = m_UIData.CanReceiveReward;
		m_toggleFullStatus.Value = m_UIData.CanReceiveAllProductionQueueReward;
	}

	private void OnPlayerAttributesChanged(EPlayerEvent id, VarList args)
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		HomeBuildData homeBuildData = ((m_UIData.BuildingGuid != 0) ? store.GetBuildData(m_UIData.BuildingGuid) : null);
		if (homeBuildData != null)
		{
			WorldMapBuildType buildType = homeBuildData.GetBuildType();
			uint guid = homeBuildData.guid;
			if (buildType == WorldMapBuildType.WmbtHomeCollect && store.HomeCollectModule.IsElementAltar(guid))
			{
				RefreshProduction();
			}
		}
	}

	public RectTransform GetCellTransform()
	{
		return m_cell;
	}

	public void InactiveDragBtn()
	{
		m_groupDrag.blocksRaycasts = false;
	}

	public void ActiveDragBtn()
	{
		m_groupDrag.blocksRaycasts = true;
	}

	private void OnSelectGamepad()
	{
		inputActionBinding.enabled = true;
		inputActionBinding.inputIconEnabled = m_UIData.BuildType != 12;
	}

	private void OnDeselectGamepad()
	{
		inputActionBinding.enabled = false;
	}
}
