using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageProduct")]
public class PageProduct : Page, ICheckable, IEscSystem, IUISystem
{
	public class PageProductOptions : UIOptions
	{
		public class JumpTabParam
		{
			public int ParentId;

			public int FromBuildId;

			public int ParentPageGuid;

			public int ItemId;

			public int ItemType;
		}

		public uint BuildingGuid;

		public uint BuildingId;

		public int BuildingType;

		public bool IsFromHomeCenter;

		public int SelectTabId;

		public int SelProductId;

		public JumpTabParam JumpTab;

		public List<string> JumpParams;
	}

	protected const string GO_MASK = "go_mask";

	protected const string ALPHA_PREVIEW_PET_BUFF_TIME1 = "alpha_previewPetBuffTime1";

	protected const string ALPHA_PREVIEW_PET_BUFF_TIME2 = "alpha_previewPetBuffTime2";

	protected const string ALPHA_PREVIEW_PET_BUFF_TIME3 = "alpha_previewPetBuffTime3";

	protected const string GO_COMBINE_LINK_LIST = "go_combineLinkList";

	protected const string ON_CLICK_BG = "onClick_bg";

	protected const string ON_CLICK_MASK = "onClick_mask";

	protected const string ON_CLICK_PET_MANAGE_BTN = "onClick_petManageBtn";

	protected GameObjectBinderWrapBool m_goMask;

	protected LTextMeshProUGUIBinderWrapColor m_alphaPreviewPetBuffTime1;

	protected LTextMeshProUGUIBinderWrapColor m_alphaPreviewPetBuffTime2;

	protected LTextMeshProUGUIBinderWrapColor m_alphaPreviewPetBuffTime3;

	protected GameObjectBinderWrapBool m_goCombineLinkList;

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected LButtonBinderWrap<UnityAction> m_onClickMask;

	protected LButtonBinderWrap<UnityAction> m_onClickPetManageBtn;

	protected const string ANIM_PAGE_PRODUCT = "anim_pageProduct";

	protected const string RECT_TXT_QUANTITY = "rect_txtQuantity";

	protected const string IMG_PREVIEW_PET_ICON = "img_previewPetIcon";

	protected const string ANIM_MODULE_PRODUCT_BG_TEMPLATE = "anim_moduleProduct_BgTemplate";

	protected const string ANIM_COMMON_BG = "anim_CommonBG";

	protected const string MODULE_PRODUCT_NORMAL = "moduleProductNormal";

	protected const string MODULE_PRODUCT_INFO_NORMAL = "moduleProductInfoNormal";

	protected const string MODULE_STATION_INFO = "moduleStationInfo";

	protected const string MODULE_PRODUCT_QUEUE = "moduleProductQueue";

	protected const string MODULE_HOME_PROPERTY = "moduleHomeProperty";

	protected const string LIST_COMBINE_LINK = "list_combineLink";

	protected LBlendDefinition m_animPageProduct;

	protected RectTransform m_rectTxtQuantity;

	protected LFrameAnimSpriteImage m_imgPreviewPetIcon;

	protected Animation m_animModuleProductBgTemplate;

	protected Animation m_animCommonBg;

	protected RectTransform m_moduleProductNormal;

	protected RectTransform m_moduleProductInfoNormal;

	protected RectTransform m_moduleStationInfo;

	protected RectTransform m_moduleProductQueue;

	protected RectTransform m_moduleHomeProperty;

	protected LList m_listCombineLink;

	private static readonly string NavArea_ProductListNormal = "AreaProductListNormal";

	private static readonly string NavArea_ProductListCard = "AreaProductListCard";

	private static readonly string NavArea_ProductListEgg = "AreaProductListEgg";

	private static readonly string NavArea_ProductQueue = "AreaProductQueue";

	private static readonly string NavArea_ProductInfo = "AreaProductInfo";

	private static readonly string NavArea_WishList = "AreaWishList";

	private const string AnimProductIn = "anim_product_in";

	private const string AnimProductShow = "anim_product_show";

	private const string AnimProductCommonBg = "anim_product_common_bg";

	private const string AnimProductCommonInfoChange = "anim_product_commoninfo_change";

	private const string AnimProductCommonInfoChange1 = "anim_product_commoninfo_change1";

	private const string SoundSfxParchmentSwitch = "Play_SFX_System_UI_General_Parchment_Switch_L2";

	private static readonly Color PreviewTxtColor = new Color(251f / 255f, 1f, 184f / 255f, 1f);

	private static readonly List<string> HideNodeList = new List<string> { "[Node-Player]", "[World-PlayerPetNode]" };

	private const string Key_PreviewAlphaTimer = "Key_PreviewAlphaTimer";

	private const string Key_SelectInfoTimer = "Key_SelectInfoTimer";

	private const string Key_ShowSelectAreaTimer = "Key_ShowSelectAreaTimer";

	private const string Key_OnProductStartedTimer = "Key_OnProductStartedTimer";

	private ModuleProductNormal m_moduleProduct;

	private ModuleProductInfoNormal m_moduleProductInfo;

	private ModuleProductQueue m_moduleProductQueueNode;

	private ModuleHomeProperty m_homeProperty;

	private ModuleStationInfo m_moduleStation;

	private TableComponent<CellProductCombineLink> m_combineLinkTable;

	private uint m_buildingGuid;

	private int m_selectBuildingId;

	private bool m_isFromHomeCenter;

	private int m_buildingType;

	private bool m_isJourney;

	private bool m_isFirstInAndSelectId;

	private bool m_isCameraFocused;

	private int m_cachePlaySoundId;

	private int m_combineLinkSelectItemId;

	private ProductCombineLinkNode m_parentTab;

	private List<ProductCombineLinkNode> m_combineLinkList = new List<ProductCombineLinkNode>();

	private int m_previewAlphaTimerCounter;

	public uint GuideBuildingGuid => m_buildingGuid;

	private HomeStoreModule_Product ProductModule => StoreManager.GetStore<HomeStore>().ProductModule;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animPageProduct = bind.GetComponent<LBlendDefinition>("anim_pageProduct");
		m_rectTxtQuantity = bind.GetComponent<RectTransform>("rect_txtQuantity");
		m_imgPreviewPetIcon = bind.GetComponent<LFrameAnimSpriteImage>("img_previewPetIcon");
		m_animModuleProductBgTemplate = bind.GetComponent<Animation>("anim_moduleProduct_BgTemplate");
		m_animCommonBg = bind.GetComponent<Animation>("anim_CommonBG");
		m_moduleProductNormal = bind.GetComponent<RectTransform>("moduleProductNormal");
		m_moduleProductInfoNormal = bind.GetComponent<RectTransform>("moduleProductInfoNormal");
		m_moduleStationInfo = bind.GetComponent<RectTransform>("moduleStationInfo");
		m_moduleProductQueue = bind.GetComponent<RectTransform>("moduleProductQueue");
		m_moduleHomeProperty = bind.GetComponent<RectTransform>("moduleHomeProperty");
		m_listCombineLink = bind.GetComponent<LList>("list_combineLink");
		m_goMask = new GameObjectBinderWrapBool("go_mask", bind);
		m_alphaPreviewPetBuffTime1 = new LTextMeshProUGUIBinderWrapColor("alpha_previewPetBuffTime1", bind);
		m_alphaPreviewPetBuffTime2 = new LTextMeshProUGUIBinderWrapColor("alpha_previewPetBuffTime2", bind);
		m_alphaPreviewPetBuffTime3 = new LTextMeshProUGUIBinderWrapColor("alpha_previewPetBuffTime3", bind);
		m_goCombineLinkList = new GameObjectBinderWrapBool("go_combineLinkList", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClick_bg", bind);
		m_onClickMask = new LButtonBinderWrap<UnityAction>("onClick_mask", bind);
		m_onClickPetManageBtn = new LButtonBinderWrap<UnityAction>("onClick_petManageBtn", bind);
	}

	public override void Created()
	{
		m_onClickBg.Add = OnClick_Bg;
		m_onClickMask.Add = OnClick_Mask;
		m_onClickPetManageBtn.Add = OnClick_PetManageBtn;
		m_moduleProduct = AddModule<ModuleProductNormal, GameObject>(this, m_moduleProductNormal.gameObject);
		m_moduleProductInfo = AddModule<ModuleProductInfoNormal, GameObject>(this, m_moduleProductInfoNormal.gameObject);
		m_moduleProductQueueNode = AddModule<ModuleProductQueue, GameObject>(this, m_moduleProductQueue.gameObject);
		m_homeProperty = AddModule<ModuleHomeProperty, GameObject>(this, m_moduleHomeProperty.gameObject);
		m_moduleStation = AddModule<ModuleStationInfo, GameObject>(this, m_moduleStationInfo.gameObject);
		m_combineLinkTable = AddComponent<TableComponent<CellProductCombineLink>>();
		m_listCombineLink.onAddHandler = OnList_AddCombineLink;
		m_moduleProduct.OnSelectIdCallback = OnModuleSelectId;
		m_moduleProductInfo.OnProductStarted = OnModuleProductStarted;
		m_moduleProductInfo.OnEggCardSwitched = OnEvent_EggCardSwitched;
		m_moduleProductQueueNode.SetQueueEmptyCallback(OnEvent_ProductQueueEmpty);
		m_moduleStation.OnRefreshPreviewPetGuidFunc = OnEvent_RefreshPreviewPetGuid;
	}

	public override void OnClose()
	{
		if (AzurWorld.HomeMgr.BuildModule.GetHomeBuild(m_buildingGuid) != null)
		{
			LuaShitManager.L_HomeManager.DoAction("sendEvent", "triggerBuilding");
		}
		CameraExitFocusOnMainUITrans();
		UnregisterEvents();
		ClearTimer();
		m_cachePlaySoundId = 0;
		m_parentTab = null;
		m_buildingType = 0;
		m_combineLinkList.Clear();
		base.OnClose();
	}

	public bool Check(UIOptions op)
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_cannot_opn_inbattle_pageProduct"));
			return false;
		}
		uint guid = 0u;
		bool flag = false;
		if (op is LuaUIOptions luaUIOptions)
		{
			guid = (uint)luaUIOptions.Get<int>("buildingGuid");
			flag = luaUIOptions.Get<bool>("isFromHomeCenter");
		}
		else if (op is PageProductOptions pageProductOptions)
		{
			guid = pageProductOptions.BuildingGuid;
			flag = pageProductOptions.IsFromHomeCenter;
		}
		if (!flag)
		{
			BaseHomeBuild homeBuild = AzurWorld.HomeMgr.GetHomeBuild(guid);
			if (homeBuild == null || homeBuild.buildEntityHandle == null || homeBuild.buildEntityHandle.entity == null)
			{
				return false;
			}
		}
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(8))
		{
			return false;
		}
		return true;
	}

	public override void OnPreOpen()
	{
		m_isJourney = false;
		ProductCombineLinkNode jumpTab = null;
		if (options is LuaUIOptions luaUIOptions)
		{
			m_buildingGuid = (uint)luaUIOptions.Get<int>("buildingGuid");
			m_selectBuildingId = luaUIOptions.Get<int>("buildingId");
			m_isFromHomeCenter = luaUIOptions.Get<bool>("isFromHomeCenter");
			LuaTable luaTable = luaUIOptions.table?.Get<LuaTable>("jumpParams");
			if (luaTable != null)
			{
				if (luaTable.Length >= 2 && luaTable.SafeGet<int, string>(2) == "journey")
				{
					m_isJourney = true;
				}
				luaTable.Dispose();
			}
			LuaTable luaTable2 = luaUIOptions.table?.Get<LuaTable>("jumpTab");
			if (luaTable2 != null)
			{
				jumpTab = new ProductCombineLinkNode
				{
					ItemID = luaTable2.SafeGet<int>("itemId"),
					ItemType = luaTable2.SafeGet<int>("itemType"),
					FromBuildingID = luaTable2.SafeGet<int>("fromBuildId"),
					ParentID = luaTable2.SafeGet<int>("parentId"),
					ParentPageGUID = luaTable2.SafeGet<int>("parentPageGuid")
				};
				luaTable2.Dispose();
			}
		}
		else if (options is PageProductOptions pageProductOptions)
		{
			m_buildingGuid = pageProductOptions.BuildingGuid;
			m_selectBuildingId = (int)pageProductOptions.BuildingId;
			m_isFromHomeCenter = pageProductOptions.IsFromHomeCenter;
			if (pageProductOptions.JumpParams != null && pageProductOptions.JumpParams.Count >= 2 && pageProductOptions.JumpParams.get_Item(1) == "journey")
			{
				m_isJourney = true;
			}
			if (pageProductOptions.JumpTab != null)
			{
				PageProductOptions.JumpTabParam jumpTab2 = pageProductOptions.JumpTab;
				jumpTab = new ProductCombineLinkNode
				{
					ItemID = jumpTab2.ItemId,
					ItemType = jumpTab2.ItemType,
					FromBuildingID = jumpTab2.FromBuildId,
					ParentID = jumpTab2.ParentId,
					ParentPageGUID = jumpTab2.ParentPageGuid
				};
			}
		}
		ApplyJumpTab(jumpTab);
		CameraFocusOnMainUITrans();
		RefreshProperty();
		m_isFirstInAndSelectId = true;
		string clipName = "anim_product_in";
		List<ProductCombineLinkNode> list = HomeUtil.ToList_HomeProductCombineLink();
		if (list != null && list.Count > 2)
		{
			clipName = "anim_product_show";
		}
		m_animPageProduct.m_curOpenStyle.clipName = clipName;
		m_moduleProduct.RefreshSmeltingActive(m_buildingGuid);
	}

	private void ApplyJumpTab(ProductCombineLinkNode jumpTab)
	{
		m_parentTab = null;
		m_combineLinkSelectItemId = 0;
		if (jumpTab == null)
		{
			return;
		}
		m_parentTab = jumpTab;
		if (m_isJourney)
		{
			ClearProductCombineLink();
			int itemID = m_parentTab.ItemID;
			TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(itemID);
			if (data != null && data.id > 0)
			{
				List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardId);
				if (list != null && list.Count > 0)
				{
					m_parentTab.ItemID = list.get_Item(0).itemId;
					m_parentTab.ItemType = list.get_Item(0).itemType;
					m_parentTab.ParentID = itemID;
				}
			}
		}
		m_combineLinkSelectItemId = m_parentTab.ItemID;
		if (m_parentTab.ParentID != 0)
		{
			PushHomeProductCombineLink();
		}
		else
		{
			ClearProductCombineLink();
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_animModuleProductBgTemplate.Play("anim_product_common_bg");
		RegisterEvents();
	}

	public override void OnShow()
	{
		CameraFocusOnMainUITrans();
		RefreshData();
		InitCombineLinkListView();
		FreshCombineLinkListView();
		NewOrResetTimer("Key_ShowSelectAreaTimer", (float _) =>
		{
			if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && !(pageAreaState.pageName != name))
			{
				string productListAreaName = GetProductListAreaName();
				int selectedGamepadSubIndex = m_moduleProduct.GetSelectedGamepadSubIndex();
				if (!UIPageAreaStateMachine.instance.IsCurrentArea(name, productListAreaName))
				{
					UIPageAreaStateMachine.instance.RequireSwitchArea(name, productListAreaName, isReplace: true, -1, selectedGamepadSubIndex);
				}
				m_moduleProduct.FocusSelectedItemForGamepad();
			}
		}, 0.066f);
		PlayOpenAudio();
	}

	public override void OnHide()
	{
		m_moduleProduct.CancelPendingGamepadFocus();
		CameraExitFocusOnMainUITrans();
	}

	public void OnEsc()
	{
		HandleCloseLogic();
	}

	private void HandleCloseLogic()
	{
		if (m_parentTab != null && m_parentTab.FromBuildingID != 0)
		{
			List<ProductCombineLinkNode> list = HomeUtil.ToList_HomeProductCombineLink();
			if (list != null && list.Count > 1)
			{
				ProductCombineLinkNode data = list.get_Item(list.Count - 2);
				OnClick_CombineLink(data);
				return;
			}
		}
		UIManager.Close(name);
	}

	private void OnClick_Bg()
	{
		m_moduleProduct.SelectTarget(0);
	}

	private void OnClick_Mask()
	{
		if (m_goMask.Value)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_quickJump_cannotSelect_Others"));
		}
	}

	private void OnClick_PetManageBtn()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(170))
		{
			int filterLabor = m_moduleStation.NeedLaborType();
			UIManager.Open("pageHomeLaborManage", new HomePetMgrOption
			{
				FilterLabor = filterLabor
			});
		}
	}

	private void CameraFocusOnMainUITrans()
	{
		if (!m_isFromHomeCenter && !m_isCameraFocused)
		{
			HomeUtil.FocusBuildWithCustomHideList(m_buildingGuid, 2, HideNodeList, "pageProduct");
			m_isCameraFocused = true;
		}
	}

	private void CameraExitFocusOnMainUITrans()
	{
		if (!m_isFromHomeCenter && m_isCameraFocused)
		{
			HomeUtil.ExitFocusBuildAndRevertCustomHideNodeList(HideNodeList, "pageProduct");
			m_isCameraFocused = false;
		}
	}

	private void RegisterEvents()
	{
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeExchangeInfoRefresh, OnExchangeInfoRefresh);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeProductCloseTargetInfo, OnEvent_CloseTargetInfo);
		LuaShitManager.L_ProductStore.DoStoreListenCallFunc("productStore_refreshHomeProduct", OnEvent_RefreshHomeProduct);
		EventAdapter<EPetStoreEvent>.instance.RegisterEvent(EPetStoreEvent.refreshBuildingPet, OnEvent_RefreshBuildingPet);
		StoreManager.GetStore<HomeStore>().RegisterEvent(EHomeStoreEvent.HomeHubSync, OnEvent_HomeHubSync);
		EventAdapter<ETechnologyEvent>.instance.RegisterEvent(ETechnologyEvent.SyncTechInfo, OnEvent_TechnologyRefresh);
	}

	private void UnregisterEvents()
	{
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeExchangeInfoRefresh, OnExchangeInfoRefresh);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeProductCloseTargetInfo, OnEvent_CloseTargetInfo);
		LuaShitManager.L_ProductStore.DoStoreUnListenCallFunc("productStore_refreshHomeProduct", OnEvent_RefreshHomeProduct);
		EventAdapter<EPetStoreEvent>.instance.UnregisterEvent(EPetStoreEvent.refreshBuildingPet, OnEvent_RefreshBuildingPet);
		StoreManager.GetStore<HomeStore>().UnregisterEvent(EHomeStoreEvent.HomeHubSync, OnEvent_HomeHubSync);
		EventAdapter<ETechnologyEvent>.instance.UnregisterEvent(ETechnologyEvent.SyncTechInfo, OnEvent_TechnologyRefresh);
	}

	private void OnEvent_CloseTargetInfo(EHomeStoreEvent eventType, VarList varList)
	{
		m_moduleProduct.SelectTarget(0);
	}

	private void OnEvent_RefreshBuildingPet(EPetStoreEvent eventType, VarList varList)
	{
		m_moduleProductInfo.RefreshView();
	}

	private void OnEvent_RefreshHomeProduct()
	{
		RefreshProperty();
	}

	private void OnEvent_HomeHubSync(EHomeStoreEvent eventType, VarList varList)
	{
		RefreshData(preserveSelection: true);
	}

	private void OnEvent_TechnologyRefresh(ETechnologyEvent id, VarList args)
	{
		RefreshData(preserveSelection: true);
	}

	private void OnEvent_EggCardSwitched(uint eggGuid)
	{
		m_moduleProduct.OnSelectEgg(eggGuid, ModuleProductNormal.ESourceOfPlayModuleProductAnimation.None);
	}

	private void OnEvent_ProductQueueEmpty()
	{
		if (UIPageAreaStateMachine.instance.IsCurrentArea(name, NavArea_ProductQueue))
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, GetProductListAreaName(), isReplace: false, -1, -1, isPop: true, ignoreSwitchCheck: true, popTargetArea: false);
		}
	}

	private void OnEvent_RefreshPreviewPetGuid(ulong previewPetGuid)
	{
		m_moduleProductInfo.RefreshPreviewPetGuid((int)m_buildingGuid, previewPetGuid);
	}

	private void OnExchangeInfoRefresh(EHomeStoreEvent id, VarList data)
	{
		RefreshData(preserveSelection: true);
	}

	private void OnPreviewAlphaTimer(float deltaTime)
	{
		m_previewAlphaTimerCounter += 2;
		float num = (float)(m_previewAlphaTimerCounter % 60) / 30f;
		if (num > 1f)
		{
			num = 2f - num;
		}
		if (GetPreviewPetGuid() != 0L)
		{
			Color value = new Color(PreviewTxtColor.r, PreviewTxtColor.g, PreviewTxtColor.b, num);
			m_alphaPreviewPetBuffTime1.Value = value;
			m_alphaPreviewPetBuffTime2.Value = value;
			m_alphaPreviewPetBuffTime3.Value = value;
			m_moduleStation.SetPreviewPetIconColor(new Color(1f, 1f, 1f, num));
		}
		else
		{
			m_alphaPreviewPetBuffTime1.Value = PreviewTxtColor;
			m_alphaPreviewPetBuffTime2.Value = PreviewTxtColor;
			m_alphaPreviewPetBuffTime3.Value = PreviewTxtColor;
			m_moduleStation.SetPreviewPetIconColor(Color.white);
		}
	}

	private void RefreshData(bool preserveSelection = false)
	{
		int num = 0;
		if (m_parentTab != null)
		{
			num = m_parentTab.ItemID;
		}
		else if (m_combineLinkSelectItemId != 0)
		{
			num = m_combineLinkSelectItemId;
		}
		m_moduleStation.InitBuilding(m_buildingGuid, previewPet: true);
		m_moduleStation.SetAttributionProduct(isProduct: true);
		m_moduleProductInfo.SetAttributionProduct(isProduct: true);
		m_moduleProductQueueNode.InitModule(m_buildingGuid);
		m_moduleProduct.InitModule(m_buildingGuid, num, num != 0, m_isJourney, preserveSelection);
		m_previewAlphaTimerCounter = 0;
		NewOrResetTimer("Key_PreviewAlphaTimer", OnPreviewAlphaTimer, 0.1f, -1);
	}

	private void RefreshProperty()
	{
		m_homeProperty.SetProduct(m_buildingGuid);
	}

	private ulong GetPreviewPetGuid()
	{
		return m_moduleStation.IsPreviewPet();
	}

	private void OnModuleSelectId(int id, bool isMultiQuality, ModuleProductNormal.ESourceOfPlayModuleProductAnimation sourceAnimationType)
	{
		if (m_cachePlaySoundId != id)
		{
			m_cachePlaySoundId = id;
			GameAudioManager.PlaySound("Play_SFX_System_UI_General_Parchment_Switch_L2");
		}
		StopTimer("Key_SelectInfoTimer");
		if (m_isFirstInAndSelectId || sourceAnimationType == ModuleProductNormal.ESourceOfPlayModuleProductAnimation.None)
		{
			SetModuleProductInfo(id, isMultiQuality);
		}
		else
		{
			switch (sourceAnimationType)
			{
			case ModuleProductNormal.ESourceOfPlayModuleProductAnimation.OnClickTab:
				m_moduleProductInfo.PlayAnimationOfName("anim_product_commoninfo_change");
				NewOrResetTimer("Key_SelectInfoTimer", (float _) =>
				{
					SetModuleProductInfo(id, isMultiQuality);
					m_moduleProduct.ResetGamepadNavigation();
				}, 0.13f);
				break;
			case ModuleProductNormal.ESourceOfPlayModuleProductAnimation.OnClickItem:
				m_moduleProductInfo.PlayAnimationOfName("anim_product_commoninfo_change1");
				NewOrResetTimer("Key_SelectInfoTimer", (float _) =>
				{
					SetModuleProductInfo(id, isMultiQuality);
				}, 0.066f);
				break;
			}
		}
		m_isFirstInAndSelectId = false;
		OnSelect_CombineLink(id, isMultiQuality);
	}

	private void RefreshProductListBottomShortCut(bool hasProduct)
	{
		UIInputActionBinding uIInputActionBinding = m_moduleProduct.inputActionBinding;
		if (!(uIInputActionBinding == null))
		{
			string groupName = ((hasProduct && m_moduleProductInfo.IsSelectNumActive()) ? "GroupProductList_MaxMin" : "GroupProductList");
			UIPageAreaStateMachine instance = UIPageAreaStateMachine.instance;
			uIInputActionBinding.SetBottomCutsGroupInitName(groupName, NavArea_ProductListNormal, instance.IsCurrentAreaByModule("moduleProductNormal", NavArea_ProductListNormal));
			uIInputActionBinding.SetBottomCutsGroupInitName(groupName, NavArea_ProductListCard, instance.IsCurrentAreaByModule("moduleProductNormal", NavArea_ProductListCard));
		}
	}

	private void SetModuleProductInfo(int id, bool isMultiQuality)
	{
		if (id == 0)
		{
			m_moduleProductInfo.SetIsEmpty(isEmpty: true);
			RefreshProductListBottomShortCut(hasProduct: false);
			return;
		}
		if (m_parentTab != null)
		{
			m_moduleProductInfo.OnGetParentTab(m_parentTab.ParentID);
		}
		m_buildingType = ((m_buildingType != 0) ? m_buildingType : HomeUtil.GetBuildingType(m_buildingGuid));
		if (m_buildingType == 12)
		{
			m_moduleProductInfo.SetEggInfo((uint)id, (int)m_buildingGuid, GetPreviewPetGuid());
		}
		else if (isMultiQuality)
		{
			m_moduleProductInfo.SetMultiQualityProduct((int)m_buildingGuid, id, GetPreviewPetGuid());
		}
		else
		{
			m_moduleProductInfo.SetSingleQualityProduct((int)m_buildingGuid, id, m_buildingType, 0, "", m_selectBuildingId, GetPreviewPetGuid());
		}
		m_moduleProductInfo.RefreshBottomShortCut();
		RefreshProductListBottomShortCut(hasProduct: true);
	}

	private void InitCombineLinkListView()
	{
		m_combineLinkList.Clear();
		List<ProductCombineLinkNode> list = HomeUtil.ToList_HomeProductCombineLink();
		if (list != null && list.Count > 0)
		{
			m_combineLinkList.AddRange(list);
		}
	}

	private void FreshCombineLinkListView()
	{
		if (m_combineLinkList == null || m_combineLinkList.Count <= 1)
		{
			m_goCombineLinkList.Value = false;
			if (m_goMask.Value)
			{
				m_goMask.Value = false;
			}
		}
		else
		{
			m_goCombineLinkList.Value = true;
			m_goMask.Value = true;
			m_listCombineLink.totalCount = m_combineLinkList.Count;
			m_listCombineLink.ReloadData();
		}
	}

	private void OnList_AddCombineLink(GameObject go, int index, bool isAnim)
	{
		CellProductCombineLink cellProductCombineLink = m_combineLinkTable.Spawn(go, index);
		if (m_combineLinkList != null && index < m_combineLinkList.Count)
		{
			bool isLast = index == m_combineLinkList.Count - 1;
			cellProductCombineLink.SetData(m_combineLinkList.get_Item(index), isLast, m_combineLinkSelectItemId);
			cellProductCombineLink.OnClickCombineLink = OnClick_CombineLink;
		}
	}

	private void OnClick_CombineLink(ProductCombineLinkNode data)
	{
		ProductModule.RemoveCombineLinkToNode(data, includeSelf: false);
		List<ProductCombineLinkNode> list = HomeUtil.ToList_HomeProductCombineLink();
		if (list != null && list.Count > 1)
		{
			m_parentTab = data;
		}
		else
		{
			m_parentTab = null;
		}
		m_buildingGuid = (uint)data.ParentPageGUID;
		m_combineLinkSelectItemId = data.ItemID;
		RefreshData();
		InitCombineLinkListView();
		FreshCombineLinkListView();
		m_animPageProduct.PlayShow(null);
	}

	private void OnSelect_CombineLink(int id, bool isMultiQuality)
	{
		if (((m_buildingType != 0) ? m_buildingType : HomeUtil.GetBuildingType(m_buildingGuid)) == 12)
		{
			m_combineLinkList.Clear();
			m_combineLinkSelectItemId = 0;
			m_goCombineLinkList.Value = false;
			m_goMask.Value = false;
			ClearProductCombineLink();
		}
		if ((m_parentTab != null && m_parentTab.ParentID != 0) || id == 0)
		{
			return;
		}
		int key = id;
		if (isMultiQuality)
		{
			key = TDProductsMultiQualityTable.GetDefaultProductId(id);
		}
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(key);
		if (!(data == null) && data.id > 0)
		{
			List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardId);
			if (list != null && list.Count != 0)
			{
				RewardData rewardData = list.get_Item(0);
				ClearProductCombineLink();
				ProductModule.PushCombineLink(new ProductCombineLinkNode
				{
					ItemID = rewardData.itemId,
					ItemType = rewardData.itemType,
					ParentID = id,
					ParentPageGUID = (int)m_buildingGuid,
					FromBuildingID = m_selectBuildingId
				});
			}
		}
	}

	private void PushHomeProductCombineLink()
	{
		if (m_parentTab != null)
		{
			ProductModule.PushCombineLink(new ProductCombineLinkNode
			{
				ItemID = m_parentTab.ItemID,
				ItemType = m_parentTab.ItemType,
				ParentID = m_parentTab.ParentID,
				ParentPageGUID = (int)m_buildingGuid,
				FromBuildingID = ((m_selectBuildingId != 0) ? m_selectBuildingId : 0)
			});
		}
	}

	private void ClearProductCombineLink()
	{
		ProductModule.ClearCombineLink();
	}

	public override bool CheckCanFindTargetCellItem(int guideSerializeId, int guideParam)
	{
		return true;
	}

	public override GameObject FindTargetCellItem(int guideSerializeId, int guideParam)
	{
		if (guideSerializeId == 9)
		{
			Transform transform = m_moduleProduct.FindTargetCellItem(guideSerializeId, guideParam);
			if (!(transform != null))
			{
				return null;
			}
			return transform.gameObject;
		}
		return null;
	}

	private void OnModuleProductStarted()
	{
		NewOrResetTimer("Key_OnProductStartedTimer", (float _) =>
		{
			string productListAreaName = GetProductListAreaName();
			if (!UIPageAreaStateMachine.instance.IsCurrentArea(name, productListAreaName))
			{
				UIPageAreaStateMachine.instance.RequireSwitchArea(name, productListAreaName, isReplace: true);
			}
		}, 0.01f);
	}

	private string GetProductListAreaName()
	{
		if (((m_buildingType != 0) ? m_buildingType : HomeUtil.GetBuildingType(m_buildingGuid)) == 12)
		{
			return NavArea_ProductListEgg;
		}
		if (m_moduleProduct.ListType == 2)
		{
			return NavArea_ProductListCard;
		}
		return NavArea_ProductListNormal;
	}

	private void PlayOpenAudio()
	{
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(m_buildingGuid);
		if (buildData == null)
		{
			HomeUtil.LogError($"生产界面打开音效异常, 无有效建筑数据, buildGuid:{m_buildingGuid}");
			return;
		}
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildData.buildId);
		if (data == null)
		{
			HomeUtil.LogError($"生产界面打开音效异常, buildId:{buildData.buildId} 无建筑配置");
			return;
		}
		string openingSE = data.openingSE;
		HomeUtil.LogDebug("生产界面播放打开音效:" + openingSE);
		AudioManager.Play(openingSE);
	}
}
