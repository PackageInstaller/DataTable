using System;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Quality;

namespace Lens.Gameplay.UI;

[CSPage("PageCommonFashionBuy")]
public class PageCommonFashionBuy : Page, ITopBarRefreshable, IEscSystem, IUISystem, IModuleEventSystem<EEvent, int>
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_DESC = "txt_desc";

	protected const string ONCLICK_HIDE = "onclick_hide";

	protected const string ACTIVE_FULL_UI = "active_fullUI";

	protected const string ONCLICK_SHOW_UI = "onclick_showUI";

	protected const string ACTIVE_SHOW_UI = "active_showUI";

	protected const string ONCLICK_MORE = "onclick_more";

	protected const string ONCLICK_2_D_PIC = "onclick_2DPic";

	protected const string ACTIVE_UNLOCK = "active_unlock";

	protected const string PRICE_PANEL = "pricePanel";

	protected const string TXT_TYPE_TAG = "txt_typeTag";

	protected const string TXT_NAME_TAG = "txt_nameTag";

	protected const string ONCLICK_FLASH = "onclick_flash";

	protected const string ACTIVE_FLASH_LIGHT = "active_flashLight";

	protected const string ONCLICK_MODEL_CHANGE = "onclick_modelChange";

	protected const string ONCLICK_GENDER_CHANGE = "onclick_genderChange";

	protected const string IMG_TAG_ICON = "img_tag_icon";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LButtonBinderWrap<UnityAction> m_onclickHide;

	protected GameObjectBinderWrapBool m_activeFullUi;

	protected LButtonBinderWrap<UnityAction> m_onclickShowUi;

	protected GameObjectBinderWrapBool m_activeShowUi;

	protected LButtonBinderWrap<UnityAction> m_onclickMore;

	protected LButtonBinderWrap<UnityAction> m_onclick2Dpic;

	protected GameObjectBinderWrapBool m_activeUnlock;

	protected UIBindingBinderWrap<CellDoublePriceBuy> m_pricePanel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTypeTag;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameTag;

	protected LButtonBinderWrap<UnityAction> m_onclickFlash;

	protected GameObjectBinderWrapBool m_activeFlashLight;

	protected LButtonBinderWrap<UnityAction> m_onclickModelChange;

	protected LButtonBinderWrap<UnityAction> m_onclickGenderChange;

	protected LImageBinderWrap<string> m_imgTagIcon;

	protected const string CTRL_FASHION_TYPE = "ctrl_fashionType";

	protected const string REWARDS_SCROLL = "rewardsScroll";

	protected const string ASSET_INFO = "asset_info";

	protected const string HERO_MAIN = "HeroMain";

	protected LUIStateController m_ctrlFashionType;

	protected LTableView m_rewardsScroll;

	protected AssetsContainer m_assetInfo;

	protected LPrefabContainer m_heroMain;

	private int m_skinItemId = -1;

	private bool m_active2Dpic;

	private HeroClothingUIScene hero_uiScene;

	private TDHeroClothing m_clothingCfg;

	private int m_petSkinItemId = -1;

	private ModelPetFashionModel pet_uiScene;

	private bool m_isFlash;

	private AudioSourceWrap m_petFlashSound;

	private int m_clothingItemId = -1;

	private ModelPlayerFashionModel player_uiScene;

	private TDClothingItem m_clothingItemCfg;

	private bool m_isSwitchingGender;

	private TimerComponent m_playerTimer;

	private const float GenderSwitchClickCd = 0.3f;

	private int m_vehicleItemId = -1;

	private ModelVehicleModel vehicle_uiScene;

	private TDVehicle m_vehicleCfg;

	public TableComponent<CellIconBag> m_cellIconBag;

	private int m_goodsId = -1;

	private TDMallPayGoods m_goodsCfg;

	private int m_fashionType = -1;

	private CellDoublePriceBuy pricePanel;

	public Action m_closeCallback;

	private float m_savedRenderScale = -1f;

	private int m_savedSuperResIndex = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_ctrlFashionType = bind.GetComponent<LUIStateController>("ctrl_fashionType");
		m_rewardsScroll = bind.GetComponent<LTableView>("rewardsScroll");
		m_assetInfo = bind.GetComponent<AssetsContainer>("asset_info");
		m_heroMain = bind.GetComponent<LPrefabContainer>("HeroMain");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_onclickHide = new LButtonBinderWrap<UnityAction>("onclick_hide", bind);
		m_activeFullUi = new GameObjectBinderWrapBool("active_fullUI", bind);
		m_onclickShowUi = new LButtonBinderWrap<UnityAction>("onclick_showUI", bind);
		m_activeShowUi = new GameObjectBinderWrapBool("active_showUI", bind);
		m_onclickMore = new LButtonBinderWrap<UnityAction>("onclick_more", bind);
		m_onclick2Dpic = new LButtonBinderWrap<UnityAction>("onclick_2DPic", bind);
		m_activeUnlock = new GameObjectBinderWrapBool("active_unlock", bind);
		m_pricePanel = new UIBindingBinderWrap<CellDoublePriceBuy>("pricePanel", bind, this);
		m_txtTypeTag = new LTextMeshProUGUIBinderWrap<string>("txt_typeTag", bind);
		m_txtNameTag = new LTextMeshProUGUIBinderWrap<string>("txt_nameTag", bind);
		m_onclickFlash = new LButtonBinderWrap<UnityAction>("onclick_flash", bind);
		m_activeFlashLight = new GameObjectBinderWrapBool("active_flashLight", bind);
		m_onclickModelChange = new LButtonBinderWrap<UnityAction>("onclick_modelChange", bind);
		m_onclickGenderChange = new LButtonBinderWrap<UnityAction>("onclick_genderChange", bind);
		m_imgTagIcon = new LImageBinderWrap<string>("img_tag_icon", bind);
		vehicle_uiScene = AddModule<ModelVehicleModel>(this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_pricePanel.Dispose();
	}

	public void InitHeroFashionInfo()
	{
		m_txtName.Value = m_goodsCfg.goodsName.value;
		m_clothingCfg = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(m_skinItemId);
		m_txtDesc.Value = m_clothingCfg.desc.value;
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(m_clothingCfg.hero);
		m_txtNameTag.Value = data.name.value;
		m_activeUnlock.Value = !LuaShitManager.L_HeroStore.DoFunc<int, bool>("getHasHero", m_clothingCfg.hero);
		m_imgTagIcon.Value = "Assets/Arts/UI/IconNotDynamicAtlas/MainUIIcon/tex_mainui_icon_herolist01.png";
	}

	private void InitHeroScene()
	{
		hero_uiScene.InitScene(m_goodsCfg.clothingSceneId, m_skinItemId, (HeroClothingInfos)m_assetInfo.Get(0), FinishLoadingCallBack);
	}

	public void OnClickMore()
	{
		CommonUIOptions<int> commonUIOptions = ClassManager.Get<CommonUIOptions<int>>();
		commonUIOptions.value = m_goodsId;
		UIManager.Open<PageFashionRewardDetail>(commonUIOptions);
	}

	public void OnClick2DPic()
	{
		m_active2Dpic = !m_active2Dpic;
		hero_uiScene.ShowModel(!m_active2Dpic);
		AudioManager.Play("Play_SFX_System_UI_HeroGradePic_Open");
		UIManager.Open<PageCommonClothPainting>(new PageCommonClothPaintingParams
		{
			clothingId = m_skinItemId,
			closeCallback = ClosePainting
		});
	}

	public void ClosePainting()
	{
		hero_uiScene.ShowModel(bShow: true);
	}

	public void InitPetFashionInfo()
	{
		m_txtName.Value = m_goodsCfg.goodsName.value;
		TDPetSkin data = TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(m_petSkinItemId, showErrorTips: false);
		int kiboId = data.kiboId;
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(kiboId);
		bool flag = AzurWorld.petMgr.GetGainPetGroup(kiboId) || AzurWorld.petMgr.GetGainPet(kiboId);
		m_txtDesc.Value = data.desc.value;
		m_activeUnlock.Value = !flag;
		m_txtNameTag.Value = data2.name.value;
		m_activeFlashLight.Value = false;
		m_imgTagIcon.Value = "Assets/Arts/UI/IconNotDynamicAtlas/MainUIIcon/tex_mainui_icon_pet01.png";
	}

	private void InitPetScene()
	{
		TDPetSkin data = TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(m_petSkinItemId, showErrorTips: false);
		pet_uiScene.InitScene(data, (HeroClothingInfos)m_assetInfo.Get(1), FinishLoadingCallBack, (m_goodsCfg.clothingSceneId == 0) ? 1 : m_goodsCfg.clothingSceneId);
	}

	public void OnClickFlash()
	{
		m_isFlash = !m_isFlash;
		m_activeFlashLight.Value = m_isFlash;
		ChangeFlashSoundEff(m_isFlash);
		RefreshPet3DModel();
	}

	public void RefreshPet3DModel()
	{
		pet_uiScene.ChangePetModel(m_petSkinItemId, 0, m_isFlash);
	}

	public void ChangeFlashSoundEff(bool isShow)
	{
		if (isShow)
		{
			m_petFlashSound = AudioManager.Play("Play_SFX_CREAT_Common_FX_Shining_System");
		}
		else if (m_petFlashSound.IsValid())
		{
			AudioManager.FreeSource(m_petFlashSound);
		}
	}

	public void InitPlayerFashionInfo()
	{
		m_clothingItemCfg = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(m_clothingItemId);
		m_txtTypeTag.Value = m_clothingItemCfg.typeDesc.value;
		RefreshClothingText();
	}

	private void RefreshClothingText()
	{
		m_txtName.Value = (IsPlayerMale() ? m_clothingItemCfg.nameM.value : m_clothingItemCfg.nameF.value);
		m_txtDesc.Value = (IsPlayerMale() ? m_clothingItemCfg.funcDescM.value : m_clothingItemCfg.funcDescF.value);
	}

	private bool IsPlayerMale()
	{
		return (player_uiScene?.CurrentSex ?? ((int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex)) == 1;
	}

	private void InitPlayerScene()
	{
		int sex = (int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex;
		HeroClothingInfos heroClothingInfos = ((m_assetInfo != null) ? (m_assetInfo.Get(0) as HeroClothingInfos) : null);
		if (heroClothingInfos == null)
		{
			MJLog.LogError("PagePlayerFashionBuy: HeroClothingInfos 未配置", ELogModule.UIMgr);
		}
		else
		{
			player_uiScene?.InitPreview(m_clothingItemId, sex, heroClothingInfos, m_goodsCfg.clothingSceneId, m_heroMain, FinishLoadingCallBack);
		}
	}

	public void OnClickGenderChange()
	{
		if (!m_isSwitchingGender && player_uiScene != null && m_clothingItemId >= 0)
		{
			m_isSwitchingGender = true;
			player_uiScene.SwitchGender();
			RefreshClothingText();
			m_playerTimer?.RemoveTimer("switch_gender_unlock");
			m_playerTimer?.AddTimerOnce("switch_gender_unlock", (float dt) =>
			{
				m_isSwitchingGender = false;
			}, 0.3f);
		}
	}

	public void OnClickModelChange()
	{
		if (!m_isSwitchingGender && (player_uiScene == null || !player_uiScene.IsSwitchingGender))
		{
			player_uiScene?.ToggleAvatarDataSource();
			player_uiScene?.ResetModelRotation();
		}
	}

	public void InitVehicleInfo()
	{
		m_txtName.Value = m_goodsCfg.goodsName.value;
		m_vehicleCfg = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(m_vehicleItemId);
		m_txtDesc.Value = m_vehicleCfg.desc.value;
		m_txtNameTag.Value = m_vehicleCfg.shopdesc.value;
		bool flag = AzurWorld.mountMgr.CheckContainsVehicleByCfgId(m_vehicleItemId);
		m_activeUnlock.Value = !flag;
		m_imgTagIcon.Value = m_vehicleCfg.vehicleShopIcon[0];
	}

	private void InitVehicleScene()
	{
		m_vehicleCfg = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(m_vehicleItemId, showErrorTips: false);
		vehicle_uiScene.InitScene(m_vehicleCfg, (HeroClothingInfos)m_assetInfo.Get(1), FinishLoadingCallBack, (m_goodsCfg.clothingSceneId == 0) ? 1 : m_goodsCfg.clothingSceneId);
	}

	public override void Created()
	{
		m_cellIconBag = AddComponent<TableComponent<CellIconBag>>();
		m_playerTimer = AddComponent<TimerComponent>();
		LTableView rewardsScroll = m_rewardsScroll;
		rewardsScroll.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(rewardsScroll.cellOnUseDelegate, new CellOnUseDelegate(OnAddRewardCell));
		m_onclickHide.Add = OnClickHide;
		m_onclickShowUi.Add = OnClickShowUi;
		m_onclickMore.Add = OnClickMore;
		m_onclick2Dpic.Add = OnClick2DPic;
		m_onclickGenderChange.Add = OnClickGenderChange;
		m_onclickModelChange.Add = OnClickModelChange;
		m_onclickFlash.Add = OnClickFlash;
		pricePanel = m_pricePanel.Value;
		if (m_ctrlFashionType != null)
		{
			m_ctrlFashionType.Bind(bind);
		}
	}

	public override void OnPreOpen()
	{
		ApplyMallRenderScale();
		base.OnPreOpen();
		if (options is CommonUIOptions<int, Action> commonUIOptions)
		{
			m_goodsId = commonUIOptions.value1;
			m_closeCallback = commonUIOptions.value2;
		}
		m_goodsCfg = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId);
		InitRewardInfo();
		switch (m_fashionType)
		{
		case 0:
			hero_uiScene = AddModule<HeroClothingUIScene>(this);
			InitHeroFashionInfo();
			InitHeroScene();
			break;
		case 1:
			pet_uiScene = AddModule<ModelPetFashionModel>(this);
			InitPetFashionInfo();
			InitPetScene();
			break;
		case 2:
			player_uiScene = AddModule<ModelPlayerFashionModel>(this);
			InitPlayerScene();
			InitPlayerFashionInfo();
			break;
		case 3:
			InitVehicleInfo();
			InitVehicleScene();
			break;
		}
		InitPriceCell();
		InitRewardData();
		UISceneManager.SetUISceneEntryType(EUISceneType.ShopBuyScene);
		ClearRedDotStatus();
		AzurWorld.JumpMgr.LockJumpByCommon(name);
	}

	private void ClearRedDotStatus()
	{
		if (!(m_goodsCfg == null))
		{
			ShopStore store = StoreManager.GetStore<ShopStore>();
			int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(m_goodsId);
			if (store.IsMallGoodsReddotEligible(shopIdByGoodsId, m_goodsId) && m_goodsCfg.redDots > 0 && store.GetReddotStatus(m_goodsId))
			{
				store.TryCleanReddotByClick(m_goodsId);
			}
		}
	}

	public void InitRewardInfo()
	{
		foreach (RewardData rewardData in RewardUtil.GetRewardDataList(m_goodsCfg.item))
		{
			if (rewardData.itemType == 39)
			{
				m_skinItemId = rewardData.itemId;
				m_fashionType = 0;
			}
			if (rewardData.itemType == 37)
			{
				m_petSkinItemId = rewardData.itemId;
				m_fashionType = 1;
			}
			if (rewardData.itemType == 34)
			{
				m_clothingItemId = rewardData.itemId;
				m_fashionType = 2;
			}
			if (rewardData.itemType == 41)
			{
				m_vehicleItemId = rewardData.itemId;
				m_fashionType = 3;
			}
		}
		if (m_fashionType == -1)
		{
			UIManager.Close(name);
		}
		m_ctrlFashionType.ChangeStatus(m_fashionType);
	}

	public void InitPriceCell()
	{
		pricePanel.SetData(m_goodsId);
	}

	public override void OnShow()
	{
		ApplyMallRenderScale();
		base.OnShow();
		UISceneManager.SetUISceneEntryType(EUISceneType.ShopBuyScene);
		StoreManager.GetStore<ShopStore>().SetSpecialShop(isEnter: true);
	}

	public override void OnHide()
	{
		RestoreMallRenderScale();
		StoreManager.GetStore<ShopStore>().SetSpecialShop(isEnter: false);
		base.OnHide();
	}

	public override void OnClose()
	{
		RestoreMallRenderScale();
		m_playerTimer?.RemoveTimer("switch_gender_unlock");
		m_isSwitchingGender = false;
		if (m_petFlashSound.IsValid())
		{
			AudioManager.FreeSource(m_petFlashSound);
		}
		base.OnClose();
		m_closeCallback?.Invoke();
		AzurWorld.JumpMgr.UnlockJumpByCommon(name);
	}

	public override void OnTopChange()
	{
		bool flag = UIManager.GetTopPage(EUIGroup.Stack) == this;
		switch (m_fashionType)
		{
		case 0:
			if (flag)
			{
				hero_uiScene.EnableGamepad();
			}
			else
			{
				hero_uiScene.DisableGamepad();
			}
			break;
		case 1:
			if (flag)
			{
				pet_uiScene.EnableGamepad();
			}
			else
			{
				pet_uiScene.DisableGamepad();
			}
			break;
		case 2:
			if (flag)
			{
				player_uiScene.EnableGamepad();
			}
			else
			{
				player_uiScene.DisableGamepad();
			}
			break;
		case 3:
			if (flag)
			{
				vehicle_uiScene.EnableGamepad();
			}
			else
			{
				vehicle_uiScene.DisableGamepad();
			}
			break;
		}
	}

	public void OnEsc()
	{
		if (m_activeShowUi.Value)
		{
			OnClickShowUi();
		}
		else
		{
			UIManager.Close(name);
		}
	}

	public void FinishLoadingCallBack()
	{
		switch (m_fashionType)
		{
		case 0:
			hero_uiScene.SetupMallParams();
			break;
		case 2:
			player_uiScene.SetupMallParams();
			break;
		}
		UIManager.CloseCutin();
	}

	public void OnAddRewardCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellIconBag cellIconBag = m_cellIconBag.Spawn(cell.gameObject, id);
		string[] array = m_goodsCfg.item.Split('|')[id].Split('#');
		int type = int.Parse(array[0]);
		int id2 = int.Parse(array[1]);
		int num = int.Parse(array[2]);
		cellIconBag.SetGeneralContent(type, id2, num);
	}

	public void InitRewardData()
	{
		string[] array = m_goodsCfg.item.Split('|');
		m_rewardsScroll.totalCount = array.Length;
		m_rewardsScroll.ReloadData();
	}

	public void OnClickHide()
	{
		m_activeFullUi.Value = false;
		m_activeShowUi.Value = true;
		AzurWorld.IntegrateMgr.TopBarModule.setTopBarVisible(isShow: false);
		UIPageAreaStateMachine.instance.PushArea("PageCommonFashionBuy", "AreaHide");
	}

	public void OnClickShowUi()
	{
		m_activeFullUi.Value = true;
		m_activeShowUi.Value = false;
		AzurWorld.IntegrateMgr.TopBarModule.setTopBarVisible(isShow: true);
		UIPageAreaStateMachine.instance.Pop();
	}

	private void ApplyMallRenderScale()
	{
		if (m_savedRenderScale >= 0f)
		{
			return;
		}
		float renderScale = UniversalRenderPipeline.renderScale;
		if (!Mathf.Approximately(renderScale, 1f))
		{
			m_savedRenderScale = renderScale;
			QualityAgent<AzurCommonSettings> azur = AzurQualityIDs.Azur;
			m_savedSuperResIndex = azur?.Data.SuperResolutionRatio.Index ?? (-1);
			if (azur != null)
			{
				azur.Data.RenderScale.SetValue(1f);
			}
			else
			{
				UniversalRenderPipeline.renderScale = 1f;
			}
		}
	}

	private void RestoreMallRenderScale()
	{
		if (m_savedRenderScale < 0f)
		{
			return;
		}
		float savedRenderScale = m_savedRenderScale;
		int savedSuperResIndex = m_savedSuperResIndex;
		m_savedRenderScale = -1f;
		m_savedSuperResIndex = -1;
		QualityAgent<AzurCommonSettings> azur = AzurQualityIDs.Azur;
		if (azur != null)
		{
			azur.Data.RenderScale.SetValue(savedRenderScale);
			if (savedSuperResIndex >= 0)
			{
				azur.Data.SuperResolutionRatio.SetIndexWithoutNotify(savedSuperResIndex);
			}
		}
		else
		{
			UniversalRenderPipeline.renderScale = savedRenderScale;
		}
	}

	public void OnRefreshTopBar()
	{
		int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(m_goodsId);
		if (shopIdByGoodsId != 0)
		{
			TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(shopIdByGoodsId);
			AzurWorld.IntegrateMgr.TopBarModule?.setTopBarBackName(data.shopName.value);
		}
	}

	public void OnModuleEvent(UIEntity sender, EEvent eve, int args)
	{
		switch (eve)
		{
		case EEvent.GoodsUpdate:
			if (args == m_goodsCfg.goodsId)
			{
				UIManager.CloseAllAbovePage("PageShopUI");
			}
			break;
		case EEvent.DiscountGoodsToOriginalGoods:
			if (args == m_goodsCfg.goodsId)
			{
				UIManager.CloseAllAbovePage("PageShopUI");
			}
			break;
		}
	}
}
