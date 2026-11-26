using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleProductInfoNormal : UIModule
{
	private enum ProductInfoDescType
	{
		Normal = 1,
		Accessory,
		Egg
	}

	private class SingleQuaProductData
	{
		public int buildingGuid;

		public int productId;

		public int selectNum = 1;

		public ulong previewPetGuid;
	}

	private class MultiQuaProductData
	{
		public int buildingGuid;

		public int foodGroupId;

		public int productId;

		public int selectNum = 1;

		public ulong previewPetGuid;

		public List<int> productIdList;
	}

	private class EggData
	{
		public uint eggGuid;

		public int eggConfigId;

		public int buildingGuid;

		public ulong previewPetGuid;
	}

	protected const string TXT_TIME = "txt_time";

	protected const string PREVIEW_TXT_TIME = "preview_txt_time";

	protected const string TXT_TIME_ACCESSORY = "txt_time_accessory";

	protected const string PREVIEW_TXT_TIME_ACCESSORY = "preview_txt_time_accessory";

	protected const string TXT_TIME_EGG = "txt_time_egg";

	protected const string PREVIEW_TXT_TIME_EGG = "preview_txt_time_egg";

	protected const string ACTIVE_MODULE_PRODUCT_INFO_DESC_NORMAL = "active_moduleProductInfoDesc_normal";

	protected const string ACTIVE_MODULE_PRODUCT_INFO_DESC_ACCESSORY = "active_moduleProductInfoDesc_accessory";

	protected const string ACTIVE_MODULE_PRODUCT_INFO_DESC_EGG = "active_moduleProductInfoDesc_egg";

	protected const string ACTIVE_IS_EMPTY = "active_isEmpty";

	protected const string ACTIVE_START_BTN_ACCESSORY = "active_startBtn_accessory";

	protected const string ACTIVE_START_BTN_NORMAL = "active_startBtn_normal";

	protected const string ACITVE_START_BTN_EGG = "acitve_startBtn_egg";

	protected const string ACITVE_START_BTN_GOTO = "acitve_startBtn_goto";

	protected const string ACTIVE_WISH = "active_wish";

	protected const string GO_BLOCK_CLICK = "go_blockClick";

	protected const string LST_COMBINE_LINK = "lst_combineLink";

	protected const string ACTIVE_FOCUS_RECT = "active_focusRect";

	protected const string ON_CLICK_NORMAL = "onClick_normal";

	protected const string ON_CLICK_GOTO = "onClick_goto";

	protected const string ON_CLICK_ACCESSORY = "onClick_accessory";

	protected const string ON_CLICK_HATCH = "onClick_hatch";

	protected const string ON_CLICK_WISHADD = "onClick_wishadd";

	protected const string ON_CLICK_WISHLIST = "onClick_wishlist";

	protected const string TXT_REMAINING_TIME_EGG = "txt_remaining_time_egg";

	protected const string PREVIEW_TXT_REMAINING_TIME_EGG = "preview_txt_remaining_time_egg";

	protected const string ACTIVE_CANCEL_BTN_EGG = "active_cancelBtn_egg";

	protected const string ON_CLICK_CANCLE_EGG = "onClick_cancle_egg";

	protected const string ACTIVE_CARD = "active_card";

	protected const string IMG_CARD = "img_card";

	protected const string TXT_CARD_NUM = "txt_card_num";

	protected const string GO_CARD_WARN = "go_card_warn";

	protected const string ACTIVE_COMPLETE_BTN_EGG = "active_completeBtn_egg";

	protected const string ON_CLICK_COMPLETE = "onClick_complete";

	protected const string ACTIVE_TRANS_CAN_NOT_START = "active_trans_canNotStart";

	protected const string TEXT_CAN_NOT_START = "text_canNotStart";

	protected const string ON_CLICK_EGG_CARD = "onClick_eggCard";

	protected const string ACTIVE_PREVIEW_TIME_TXT = "active_preview_time_txt";

	protected const string ACTIVE_PREVIEW_TIME_ACCESSORY_TXT = "active_preview_time_accessory_txt";

	protected const string ACTIVE_PREVIEW_TIME_EGG_TXT = "active_preview_time_egg_txt";

	protected const string TXT_EMPTY = "txt_empty";

	protected const string ACTIVE_PREVIEW_TIME_EGG_CANCEL_TXT = "active_preview_time_egg_cancel_txt";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LTextMeshProUGUIBinderWrap<string> m_previewTxtTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTimeAccessory;

	protected LTextMeshProUGUIBinderWrap<string> m_previewTxtTimeAccessory;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTimeEgg;

	protected LTextMeshProUGUIBinderWrap<string> m_previewTxtTimeEgg;

	protected GameObjectBinderWrapBool m_activeModuleProductInfoDescNormal;

	protected GameObjectBinderWrapBool m_activeModuleProductInfoDescAccessory;

	protected GameObjectBinderWrapBool m_activeModuleProductInfoDescEgg;

	protected LToggleBinderWrapBool m_activeIsEmpty;

	protected GameObjectBinderWrapBool m_activeStartBtnAccessory;

	protected GameObjectBinderWrapBool m_activeStartBtnNormal;

	protected GameObjectBinderWrapBool m_acitveStartBtnEgg;

	protected GameObjectBinderWrapBool m_acitveStartBtnGoto;

	protected GameObjectBinderWrapBool m_activeWish;

	protected GameObjectBinderWrapBool m_goBlockClick;

	protected LButtonBinderWrap<UnityAction> m_lstCombineLink;

	protected GameObjectBinderWrapBool m_activeFocusRect;

	protected LButtonBinderWrap<UnityAction> m_onClickNormal;

	protected LButtonBinderWrap<UnityAction> m_onClickGoto;

	protected LButtonBinderWrap<UnityAction> m_onClickAccessory;

	protected LButtonBinderWrap<UnityAction> m_onClickHatch;

	protected LButtonBinderWrap<UnityAction> m_onClickWishadd;

	protected LButtonBinderWrap<UnityAction> m_onClickWishlist;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRemainingTimeEgg;

	protected LTextMeshProUGUIBinderWrap<string> m_previewTxtRemainingTimeEgg;

	protected GameObjectBinderWrapBool m_activeCancelBtnEgg;

	protected LButtonBinderWrap<UnityAction> m_onClickCancleEgg;

	protected GameObjectBinderWrapBool m_activeCard;

	protected LImageBinderWrap<string> m_imgCard;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCardNum;

	protected GameObjectBinderWrapBool m_goCardWarn;

	protected GameObjectBinderWrapBool m_activeCompleteBtnEgg;

	protected LButtonBinderWrap<UnityAction> m_onClickComplete;

	protected GameObjectBinderWrapBool m_activeTransCanNotStart;

	protected LTextMeshProUGUIBinderWrap<string> m_textCanNotStart;

	protected LButtonBinderWrap<UnityAction> m_onClickEggCard;

	protected GameObjectBinderWrapBool m_activePreviewTimeTxt;

	protected GameObjectBinderWrapBool m_activePreviewTimeAccessoryTxt;

	protected GameObjectBinderWrapBool m_activePreviewTimeEggTxt;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEmpty;

	protected GameObjectBinderWrapBool m_activePreviewTimeEggCancelTxt;

	protected const string RECT_START_BTN_GOTO_TEXT = "rect_startBtnGotoText";

	protected const string RECT_START_BTN_EGG_TEXT = "rect_startBtnEggText";

	protected const string RECT_START_BTN_ACCESSORY_TEXT = "rect_startBtnAccessoryText";

	protected const string RECT_START_BTN_NORMAL_TEXT = "rect_startBtnNormalText";

	protected const string RECT_BTN_QUALITY = "rect_btnQuality";

	protected const string RECT_DESC_IMG = "rect_descImg";

	protected const string RECT_BTN_WISH_LIST = "rect_btnWishList";

	protected const string RECT_BTN_WISH_ADD = "rect_btnWishAdd";

	protected const string RECT_START_BTN = "rect_startBtn";

	protected const string ANIMATION = "animation";

	protected const string RECT_MODULE_PRODUCT_FORMULA = "rect_moduleProductFormula";

	protected const string RECT_MODULE_PRODUCT_INFO_DESC_ACCESSORY = "rect_moduleProductInfoDesc_accessory";

	protected const string RECT_MODULE_PRODUCT_INFO_DESC_EGG = "rect_moduleProductInfoDescEgg";

	protected const string RECT_MODULE_PRODUCT_INFO_DESC_NORMAL = "rect_moduleProductInfoDescNormal";

	protected RectTransform m_rectStartBtnGotoText;

	protected RectTransform m_rectStartBtnEggText;

	protected RectTransform m_rectStartBtnAccessoryText;

	protected RectTransform m_rectStartBtnNormalText;

	protected RectTransform m_rectBtnQuality;

	protected RectTransform m_rectDescImg;

	protected RectTransform m_rectBtnWishList;

	protected RectTransform m_rectBtnWishAdd;

	protected RectTransform m_rectStartBtn;

	protected Animation m_animation;

	protected RectTransform m_rectModuleProductFormula;

	protected RectTransform m_rectModuleProductInfoDescAccessory;

	protected RectTransform m_rectModuleProductInfoDescEgg;

	protected RectTransform m_rectModuleProductInfoDescNormal;

	private const string EggHatchTimerKey = "EggHatchTimerKey";

	private ProductInfoDescType m_productInfoDescType;

	private bool m_isMultiQualityProduct;

	private double m_lastClickStartTime;

	private bool m_isProduct;

	private int m_parentTab;

	private string m_blockClick;

	private SingleQuaProductData m_singleQuaData;

	private MultiQuaProductData m_multiQuaData;

	private EggData m_eggData;

	private int m_cardItemId;

	private ModuleProductInfoDescNormal m_descNormal;

	private ModuleProductInfoDescAccessory m_descAccessory;

	private ModuleProductInfoDescEgg m_descEgg;

	private ModuleProductFormulaNormalNew m_formulaModule;

	public Action<int> OnRefreshBuildCell;

	public Action OnProductStarted;

	public Action<uint> OnEggCardSwitched;

	private HomeStore store => StoreManager.GetStore<HomeStore>();

	private HomeStoreModule_Product m_productModule => StoreManager.GetStore<HomeStore>().ProductModule;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectStartBtnGotoText = bind.GetComponent<RectTransform>("rect_startBtnGotoText");
		m_rectStartBtnEggText = bind.GetComponent<RectTransform>("rect_startBtnEggText");
		m_rectStartBtnAccessoryText = bind.GetComponent<RectTransform>("rect_startBtnAccessoryText");
		m_rectStartBtnNormalText = bind.GetComponent<RectTransform>("rect_startBtnNormalText");
		m_rectBtnQuality = bind.GetComponent<RectTransform>("rect_btnQuality");
		m_rectDescImg = bind.GetComponent<RectTransform>("rect_descImg");
		m_rectBtnWishList = bind.GetComponent<RectTransform>("rect_btnWishList");
		m_rectBtnWishAdd = bind.GetComponent<RectTransform>("rect_btnWishAdd");
		m_rectStartBtn = bind.GetComponent<RectTransform>("rect_startBtn");
		m_animation = bind.GetComponent<Animation>("animation");
		m_rectModuleProductFormula = bind.GetComponent<RectTransform>("rect_moduleProductFormula");
		m_rectModuleProductInfoDescAccessory = bind.GetComponent<RectTransform>("rect_moduleProductInfoDesc_accessory");
		m_rectModuleProductInfoDescEgg = bind.GetComponent<RectTransform>("rect_moduleProductInfoDescEgg");
		m_rectModuleProductInfoDescNormal = bind.GetComponent<RectTransform>("rect_moduleProductInfoDescNormal");
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_previewTxtTime = new LTextMeshProUGUIBinderWrap<string>("preview_txt_time", bind);
		m_txtTimeAccessory = new LTextMeshProUGUIBinderWrap<string>("txt_time_accessory", bind);
		m_previewTxtTimeAccessory = new LTextMeshProUGUIBinderWrap<string>("preview_txt_time_accessory", bind);
		m_txtTimeEgg = new LTextMeshProUGUIBinderWrap<string>("txt_time_egg", bind);
		m_previewTxtTimeEgg = new LTextMeshProUGUIBinderWrap<string>("preview_txt_time_egg", bind);
		m_activeModuleProductInfoDescNormal = new GameObjectBinderWrapBool("active_moduleProductInfoDesc_normal", bind);
		m_activeModuleProductInfoDescAccessory = new GameObjectBinderWrapBool("active_moduleProductInfoDesc_accessory", bind);
		m_activeModuleProductInfoDescEgg = new GameObjectBinderWrapBool("active_moduleProductInfoDesc_egg", bind);
		m_activeIsEmpty = new LToggleBinderWrapBool("active_isEmpty", bind);
		m_activeStartBtnAccessory = new GameObjectBinderWrapBool("active_startBtn_accessory", bind);
		m_activeStartBtnNormal = new GameObjectBinderWrapBool("active_startBtn_normal", bind);
		m_acitveStartBtnEgg = new GameObjectBinderWrapBool("acitve_startBtn_egg", bind);
		m_acitveStartBtnGoto = new GameObjectBinderWrapBool("acitve_startBtn_goto", bind);
		m_activeWish = new GameObjectBinderWrapBool("active_wish", bind);
		m_goBlockClick = new GameObjectBinderWrapBool("go_blockClick", bind);
		m_lstCombineLink = new LButtonBinderWrap<UnityAction>("lst_combineLink", bind);
		m_activeFocusRect = new GameObjectBinderWrapBool("active_focusRect", bind);
		m_onClickNormal = new LButtonBinderWrap<UnityAction>("onClick_normal", bind);
		m_onClickGoto = new LButtonBinderWrap<UnityAction>("onClick_goto", bind);
		m_onClickAccessory = new LButtonBinderWrap<UnityAction>("onClick_accessory", bind);
		m_onClickHatch = new LButtonBinderWrap<UnityAction>("onClick_hatch", bind);
		m_onClickWishadd = new LButtonBinderWrap<UnityAction>("onClick_wishadd", bind);
		m_onClickWishlist = new LButtonBinderWrap<UnityAction>("onClick_wishlist", bind);
		m_txtRemainingTimeEgg = new LTextMeshProUGUIBinderWrap<string>("txt_remaining_time_egg", bind);
		m_previewTxtRemainingTimeEgg = new LTextMeshProUGUIBinderWrap<string>("preview_txt_remaining_time_egg", bind);
		m_activeCancelBtnEgg = new GameObjectBinderWrapBool("active_cancelBtn_egg", bind);
		m_onClickCancleEgg = new LButtonBinderWrap<UnityAction>("onClick_cancle_egg", bind);
		m_activeCard = new GameObjectBinderWrapBool("active_card", bind);
		m_imgCard = new LImageBinderWrap<string>("img_card", bind);
		m_txtCardNum = new LTextMeshProUGUIBinderWrap<string>("txt_card_num", bind);
		m_goCardWarn = new GameObjectBinderWrapBool("go_card_warn", bind);
		m_activeCompleteBtnEgg = new GameObjectBinderWrapBool("active_completeBtn_egg", bind);
		m_onClickComplete = new LButtonBinderWrap<UnityAction>("onClick_complete", bind);
		m_activeTransCanNotStart = new GameObjectBinderWrapBool("active_trans_canNotStart", bind);
		m_textCanNotStart = new LTextMeshProUGUIBinderWrap<string>("text_canNotStart", bind);
		m_onClickEggCard = new LButtonBinderWrap<UnityAction>("onClick_eggCard", bind);
		m_activePreviewTimeTxt = new GameObjectBinderWrapBool("active_preview_time_txt", bind);
		m_activePreviewTimeAccessoryTxt = new GameObjectBinderWrapBool("active_preview_time_accessory_txt", bind);
		m_activePreviewTimeEggTxt = new GameObjectBinderWrapBool("active_preview_time_egg_txt", bind);
		m_txtEmpty = new LTextMeshProUGUIBinderWrap<string>("txt_empty", bind);
		m_activePreviewTimeEggCancelTxt = new GameObjectBinderWrapBool("active_preview_time_egg_cancel_txt", bind);
	}

	public override void Created()
	{
		m_descNormal = AddModule<ModuleProductInfoDescNormal, GameObject>(this, m_rectModuleProductInfoDescNormal.gameObject);
		m_descAccessory = AddModule<ModuleProductInfoDescAccessory, GameObject>(this, m_rectModuleProductInfoDescAccessory.gameObject);
		m_descEgg = AddModule<ModuleProductInfoDescEgg, GameObject>(this, m_rectModuleProductInfoDescEgg.gameObject);
		m_formulaModule = AddModule<ModuleProductFormulaNormalNew, GameObject>(this, m_rectModuleProductFormula.gameObject);
		m_descNormal.OnRefreshCostInfoForFastProduct = OnDescNormalRefreshCostInfoForFastProduct;
		m_descNormal.OnRefreshCostInfoForBuildingProduct = OnDescNormalRefreshCostInfoForBuildingProduct;
		m_descNormal.OnRefreshMountSaddleBtnState = OnDescNormalRefreshMountSaddleBtnState;
		m_descNormal.OnShowFoodItemDesc = OnDescNormalShowFoodItemDesc;
		m_descNormal.GetMaxCanDoFunc = GetNormalProductMaxCanDo;
		m_descNormal.SetSelectNumAction = SetNormalProductSelectNum;
		m_descNormal.IsNormalDescTypeFunc = () => m_productInfoDescType == ProductInfoDescType.Normal;
		m_formulaModule.SetParentCallbacks(ChangeMultiQuaProductId, InitSelectNum);
		m_onClickNormal.Add = OnClickStart;
		m_onClickGoto.Add = TryGotoTechnology;
		m_onClickAccessory.Add = OnClickStart;
		m_onClickHatch.Add = OnClickStart;
		m_onClickWishadd.Add = OnClickAddWish;
		m_onClickWishlist.Add = () =>
		{
			UIManager.Open("pageWishlist");
		};
		m_onClickCancleEgg.Add = OnClickCancel;
		m_onClickComplete.Add = OnClickComplete;
		m_onClickEggCard.Add = OnClickCardSwitch;
		SetIsEmpty(isEmpty: true);
		m_singleQuaData = null;
		m_multiQuaData = null;
		m_eggData = null;
		bool systemIsOpen = StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(1504);
		m_activeWish.Value = systemIsOpen;
		m_activeStartBtnNormal.Value = true;
		m_activeTransCanNotStart.Value = false;
		m_goBlockClick.Value = false;
		m_txtEmpty.Value = TDWordsTable.GetValue("ui_product_resolution_empty_01");
	}

	public override void OnOpen()
	{
		LuaShitManager.L_HomeStore.DoStoreListenCallFunc<LuaTable>("refreshBuildPetWorkState", OnEventRefreshPet);
		LuaShitManager.L_ProductStore.DoStoreListenCallFunc("productFinish", RefreshMainView);
		EventAdapter<EPetStoreEvent>.instance.RegisterEvent(EPetStoreEvent.refreshPetEgg, OnEventRefreshPetEgg);
		EventAdapter<ESystemUnlockEvent>.GetInstance().Listen(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockChanged);
	}

	public override void OnClose()
	{
		ClearTimer();
		LuaShitManager.L_HomeStore.DoStoreUnListenCallFunc<LuaTable>("refreshBuildPetWorkState", OnEventRefreshPet);
		LuaShitManager.L_ProductStore.DoStoreUnListenCallFunc("productFinish", RefreshMainView);
		EventAdapter<EPetStoreEvent>.instance.UnregisterEvent(EPetStoreEvent.refreshPetEgg, OnEventRefreshPetEgg);
		EventAdapter<ESystemUnlockEvent>.GetInstance().Cancel(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockChanged);
	}

	private void OnSystemUnlockChanged(ESystemUnlockEvent evt, VarList args)
	{
		if (args != null && args.GetInt(0) == 1504)
		{
			m_activeWish.Value = m_eggData == null;
		}
	}

	public override void OnShow()
	{
		InitSelectNum();
	}

	public override void OnHide()
	{
		m_formulaModule.OnHide();
	}

	public void SetSingleQualityProduct(int buildingGuid, int productId, int buildType)
	{
		SetSingleQualityProduct(buildingGuid, productId, buildType, 0, null, 0, 0uL);
	}

	public void SetSingleQualityProduct(int buildingGuid, int productId, int buildType, int productInfoType, string blockClick, int fromBuildId, ulong previewPetGuid)
	{
		if (productId == 0)
		{
			return;
		}
		m_singleQuaData = m_singleQuaData ?? new SingleQuaProductData();
		m_singleQuaData.buildingGuid = buildingGuid;
		m_singleQuaData.productId = productId;
		m_singleQuaData.selectNum = 1;
		m_singleQuaData.previewPetGuid = previewPetGuid;
		m_isMultiQualityProduct = false;
		m_blockClick = blockClick;
		m_goBlockClick.Value = !string.IsNullOrEmpty(blockClick);
		m_multiQuaData = null;
		SetIsEmpty(isEmpty: false);
		m_productInfoDescType = ((productInfoType == 0) ? ProductInfoDescType.Normal : ((ProductInfoDescType)productInfoType));
		m_formulaModule.SetProduct(buildingGuid, productId, buildType, fromBuildId);
		if (m_productInfoDescType == ProductInfoDescType.Accessory)
		{
			List<RewardData> list = DataUtil.ParseRewardConfig(TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId).rewardId);
			if (list != null && list.Count > 0)
			{
				RewardData rewardData = list.get_Item(0);
				int accessoryId;
				if (rewardData.itemType == 33)
				{
					TDAccessoryCustomed data = TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetData(rewardData.itemId);
					accessoryId = ((data.id > 0) ? data.accessoryId : rewardData.itemId);
				}
				else
				{
					accessoryId = rewardData.itemId;
				}
				m_descAccessory.RefreshProductAccessoryView(accessoryId);
			}
			SetUsingButton(ProductInfoDescType.Accessory);
		}
		else
		{
			TDProducts data2 = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId);
			if (data2.id <= 0)
			{
				MJLog.LogError("productId:{0} 没配置", productId, ELogModule.Home);
				SetUsingButton(ProductInfoDescType.Normal);
			}
			else
			{
				string unlockCondition = TDProductsTable.GetUnlockCondition(data2);
				bool flag = true;
				if (!string.IsNullOrEmpty(unlockCondition))
				{
					flag = WorldAdapter.CheckConditionIsComplete(unlockCondition, isGroup: true);
				}
				if (flag)
				{
					SetUsingButton(ProductInfoDescType.Normal);
				}
				else
				{
					SetButtonGoto();
				}
			}
			SetProductInfoDesc(productId, m_singleQuaData.buildingGuid, m_singleQuaData.previewPetGuid);
		}
		SetActiveInfoDescPart();
		RefreshTime();
	}

	public void SetMultiQualityProduct(int buildingGuid, int foodGroupId, ulong previewPetGuid)
	{
		m_multiQuaData = m_multiQuaData ?? new MultiQuaProductData();
		m_multiQuaData.buildingGuid = buildingGuid;
		m_multiQuaData.foodGroupId = foodGroupId;
		m_multiQuaData.previewPetGuid = previewPetGuid;
		if (m_multiQuaData.selectNum == 0)
		{
			m_multiQuaData.selectNum = 1;
		}
		m_singleQuaData = null;
		m_productInfoDescType = ProductInfoDescType.Normal;
		m_isMultiQualityProduct = true;
		m_multiQuaData.productIdList = TDProductsMultiQualityTable.GetAllProductIds(foodGroupId);
		int defaultProductId = TDProductsMultiQualityTable.GetDefaultProductId(foodGroupId);
		bool flag = false;
		if (defaultProductId > 0)
		{
			TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(defaultProductId);
			if (data.id > 0)
			{
				string unlockCondition = TDProductsTable.GetUnlockCondition(data);
				if (!string.IsNullOrEmpty(unlockCondition))
				{
					flag = WorldAdapter.CheckConditionIsComplete(unlockCondition, isGroup: true);
				}
			}
		}
		if (flag)
		{
			SetUsingButton(ProductInfoDescType.Normal);
		}
		else
		{
			SetButtonGoto();
		}
		SetActiveInfoDescPart();
		SetIsEmpty(isEmpty: false);
		m_formulaModule.SetFoodGroup(foodGroupId);
	}

	private void ChangeMultiQuaProductId(int productId)
	{
		m_multiQuaData.productId = productId;
		m_descNormal.SetData(m_multiQuaData.productId, m_multiQuaData.buildingGuid, m_isProduct, m_multiQuaData.previewPetGuid, (m_parentTab != 0) ? new int?(m_parentTab) : ((int?)null));
	}

	public void SetEggInfo(uint eggGuid, int buildingGuid, ulong previewPetGuid)
	{
		m_eggData = m_eggData ?? new EggData();
		m_eggData.eggGuid = eggGuid;
		PetEggData eggData = StoreManager.GetStore<PetStore>().GetEggData(eggGuid);
		m_eggData.eggConfigId = (int)(eggData?.configId ?? 0);
		m_eggData.buildingGuid = buildingGuid;
		m_eggData.previewPetGuid = previewPetGuid;
		m_productInfoDescType = ProductInfoDescType.Egg;
		m_isMultiQualityProduct = false;
		m_cardItemId = 0;
		EggCardRefresh();
		RefreshEggHatchState();
		SetActiveInfoDescPart();
		SetIsEmpty(isEmpty: false);
		m_formulaModule.SetEggGuid((int)m_eggData.eggGuid);
		SetEggInfoDesc();
		m_activeWish.Value = false;
	}

	private void RefreshEggHatchState()
	{
		if (m_eggData != null)
		{
			SetUsingButton(ProductInfoDescType.Egg);
			PetEggData eggData = StoreManager.GetStore<PetStore>().GetEggData(m_eggData.eggGuid);
			if (eggData != null && eggData.hatchState != PetEggHatchState.PehsNormal)
			{
				StartEggHatchTimer();
			}
			else
			{
				StopTimer("EggHatchTimerKey");
			}
			RefreshEggTime();
		}
	}

	public void SetIsEmpty(bool isEmpty)
	{
		m_activeIsEmpty.Value = isEmpty;
	}

	private void SetUsingButton(ProductInfoDescType type)
	{
		m_acitveStartBtnGoto.Value = false;
		switch (type)
		{
		case ProductInfoDescType.Normal:
			m_activeStartBtnAccessory.Value = false;
			m_activeStartBtnNormal.Value = true;
			m_acitveStartBtnEgg.Value = false;
			m_activeCancelBtnEgg.Value = false;
			m_activeCard.Value = false;
			break;
		case ProductInfoDescType.Accessory:
			m_activeStartBtnAccessory.Value = true;
			m_activeStartBtnNormal.Value = false;
			m_acitveStartBtnEgg.Value = false;
			m_activeCancelBtnEgg.Value = false;
			m_activeCard.Value = false;
			break;
		case ProductInfoDescType.Egg:
			m_activeStartBtnAccessory.Value = false;
			m_activeStartBtnNormal.Value = false;
			if (m_eggData != null)
			{
				PetEggData eggData = StoreManager.GetStore<PetStore>().GetEggData(m_eggData.eggGuid);
				bool flag = eggData != null && eggData.hatchState != PetEggHatchState.PehsNormal;
				m_activeCard.Value = !flag;
				uint productGuidBySpecialGuid = m_productModule.GetProductGuidBySpecialGuid((uint)m_eggData.buildingGuid, m_eggData.eggGuid);
				bool flag2 = flag && m_productModule.GetProductState((uint)m_eggData.buildingGuid, productGuidBySpecialGuid) == HomeBuildProductState.FINISH;
				m_acitveStartBtnEgg.Value = !flag;
				m_activeCancelBtnEgg.Value = flag && !flag2;
				m_activeCompleteBtnEgg.Value = flag2;
			}
			break;
		}
	}

	private void SetButtonGoto()
	{
		m_activeStartBtnAccessory.Value = false;
		m_activeStartBtnNormal.Value = false;
		m_acitveStartBtnEgg.Value = false;
		m_activeCancelBtnEgg.Value = false;
		m_activeCard.Value = false;
		m_activeCompleteBtnEgg.Value = false;
		m_acitveStartBtnGoto.Value = true;
	}

	private void SetActiveInfoDescPart()
	{
		m_activeModuleProductInfoDescNormal.Value = m_productInfoDescType == ProductInfoDescType.Normal;
		m_activeModuleProductInfoDescAccessory.Value = m_productInfoDescType == ProductInfoDescType.Accessory;
		m_activeModuleProductInfoDescEgg.Value = m_productInfoDescType == ProductInfoDescType.Egg;
	}

	private void SetProductInfoDesc(int productId, int buildingGuid, ulong previewPetGuid)
	{
		RestBtnState();
		m_descNormal.SetData(productId, buildingGuid, m_isProduct, previewPetGuid, (m_parentTab != 0) ? new int?(m_parentTab) : ((int?)null));
	}

	private void SetEggInfoDesc()
	{
		m_descEgg.SetData(m_eggData.eggGuid, m_eggData.buildingGuid);
		m_descEgg.RefreshUI();
	}

	private void EggCardRefresh()
	{
		PetEggData eggData = StoreManager.GetStore<PetStore>().GetEggData(m_eggData.eggGuid);
		int num = (m_cardItemId = (int)((eggData.cardId == 0) ? StoreManager.GetStore<PetStore>().GetDefaultCatchCardId() : eggData.cardId));
		ItemManager.ItemConfigData commonItem = AzurWorld.ItemMgr.getCommonItem(num);
		if (commonItem != null)
		{
			m_imgCard.Value = commonItem.icon;
		}
		int itemNum = AzurWorld.ItemMgr.GetItemNum(3, num);
		m_txtCardNum.Value = ((itemNum == 0) ? "<color=#F16767>0</color>/1" : $"{itemNum}/1");
		m_goCardWarn.Value = itemNum <= 0;
	}

	private void RestBtnState()
	{
		m_activeStartBtnNormal.Value = true;
		m_activeTransCanNotStart.Value = false;
	}

	private void InitSelectNum()
	{
		if (m_productInfoDescType == ProductInfoDescType.Normal)
		{
			m_descNormal.InitSelectNum();
		}
	}

	public void RefreshView()
	{
		InitSelectNum();
	}

	private void OnDescNormalRefreshCostInfoForFastProduct(int allCostNormalTime)
	{
		m_txtTime.Value = TimeUtility.SecondToLangString(allCostNormalTime);
		m_activePreviewTimeTxt.Value = false;
	}

	private void OnDescNormalRefreshCostInfoForBuildingProduct(int onceNormalTime, int onceTime, bool isSame)
	{
		int num = ((onceTime != 0) ? Mathf.CeilToInt((float)(onceNormalTime - onceTime) * 100f / (float)onceNormalTime) : 0);
		if (isSame || num == 0)
		{
			m_txtTime.Value = TimeUtility.SecondToLangString(onceNormalTime);
			m_activePreviewTimeTxt.Value = false;
		}
		else
		{
			m_activePreviewTimeTxt.Value = true;
			m_previewTxtTime.Value = TimeUtility.SecondToLangString(onceTime);
			m_txtTime.Value = "<#acacac><s><size=20>" + TimeUtility.SecondToLangString(onceNormalTime) + "</size></s></color>";
		}
	}

	private void OnDescNormalRefreshMountSaddleBtnState(bool inProduction, bool isHas)
	{
		m_activeStartBtnNormal.Value = !inProduction && !isHas;
		m_activeTransCanNotStart.Value = inProduction | isHas;
		if (inProduction)
		{
			m_textCanNotStart.Value = TDWordsTable.GetValue("notice_home_product_willreachlimit");
		}
		else if (isHas)
		{
			m_textCanNotStart.Value = TDWordsTable.GetValue("tag_home_product_reachlimit");
		}
	}

	private void OnDescNormalShowFoodItemDesc(bool isShow)
	{
		if (m_rectDescImg != null)
		{
			Vector2 anchoredPosition = m_rectDescImg.anchoredPosition;
			m_rectDescImg.anchoredPosition = new Vector2(anchoredPosition.x, isShow ? (-204) : (-230));
		}
	}

	private void RefreshTime()
	{
		if (m_productInfoDescType == ProductInfoDescType.Accessory)
		{
			RefreshTimeAccessory();
		}
		else if (m_productInfoDescType == ProductInfoDescType.Egg)
		{
			RefreshEggTime();
		}
	}

	private void RefreshTimeAccessory()
	{
		if (m_singleQuaData == null)
		{
			return;
		}
		int intVal = TDGameTable.GetData("HOME_PROCESS_PRODUCT_TIME").intVal;
		float val = store.ProductModule.GetFastProduceOnceTime(m_singleQuaData.productId);
		val = Math.Max(val, intVal);
		if (m_singleQuaData.buildingGuid != 0)
		{
			m_activePreviewTimeTxt.Value = true;
			m_activePreviewTimeAccessoryTxt.Value = true;
			float num = store.ProductModule.GetProduceOnceTime((uint)m_singleQuaData.buildingGuid, m_singleQuaData.productId, m_isProduct);
			if (num != 0f)
			{
				Mathf.CeilToInt((val - num) * 100f / val);
			}
			string value = TimeUtility.SecondToLangString(num);
			m_previewTxtTime.Value = value;
			m_previewTxtTimeAccessory.Value = value;
			string value2 = "<#acacac><s><size=20>" + TimeUtility.SecondToLangString((float)Math.Floor(val)) + "</size></s></color>";
			m_txtTime.Value = value2;
			m_txtTimeAccessory.Value = value2;
		}
		else
		{
			string value3 = TimeUtility.SecondToLangString(val);
			string value4 = TimeUtility.SecondToLangString((float)Math.Floor(val));
			m_txtTime.Value = value3;
			m_txtTimeAccessory.Value = value4;
			m_activePreviewTimeTxt.Value = false;
			m_activePreviewTimeAccessoryTxt.Value = false;
		}
	}

	private void RefreshEggTime()
	{
		if (m_eggData == null)
		{
			m_activePreviewTimeEggTxt.Value = false;
			m_activePreviewTimeEggCancelTxt.Value = false;
			return;
		}
		PetStore petStore = StoreManager.GetStore<PetStore>();
		uint buildingGuid = (uint)m_eggData.buildingGuid;
		int eggIncubationTime = petStore.GetEggIncubationTime(m_eggData.eggConfigId, 0u, isProduct: false, 0uL);
		int eggIncubationTime2 = petStore.GetEggIncubationTime(m_eggData.eggConfigId, buildingGuid, m_isProduct, m_eggData.previewPetGuid);
		string text = TimeUtility.SecondToLangString(eggIncubationTime2);
		PetEggData eggData = StoreManager.GetStore<PetStore>().GetEggData(m_eggData.eggGuid);
		bool flag = eggData != null && eggData.hatchState != PetEggHatchState.PehsNormal;
		uint productGuidBySpecialGuid = m_productModule.GetProductGuidBySpecialGuid(buildingGuid, m_eggData.eggGuid);
		HomeBuildProductData productByGuid = m_productModule.GetProductByGuid(buildingGuid, productGuidBySpecialGuid);
		if (flag && productByGuid == null)
		{
			m_activePreviewTimeEggTxt.Value = false;
			m_activePreviewTimeEggCancelTxt.Value = false;
			m_txtTimeEgg.Value = string.Empty;
			m_txtRemainingTimeEgg.Value = string.Empty;
			return;
		}
		HomeBuildProductState productState = m_productModule.GetProductState(buildingGuid, productGuidBySpecialGuid);
		if (flag && productState != HomeBuildProductState.WAITNIG)
		{
			double num = Math.Floor(TimeUtility.NowServer);
			int num2 = (int)Math.Ceiling((double)productByGuid.totalFinishTime - num);
			if (num2 <= 0)
			{
				m_activeCancelBtnEgg.Value = false;
				m_activeCompleteBtnEgg.Value = true;
			}
			text = TimeUtility.SecondToLangString(num2);
		}
		bool flag2 = GetEggEffectivePetGuid() != 0L && eggIncubationTime2 != eggIncubationTime;
		string text2 = (flag2 ? ("<#acacac><s><size=20>" + TimeUtility.SecondToLangString(eggIncubationTime) + "</size></s></color>") : string.Empty);
		m_activePreviewTimeEggTxt.Value = flag2;
		if (flag2)
		{
			m_previewTxtTimeEgg.Value = text;
		}
		m_txtTimeEgg.Value = (flag2 ? text2 : text);
		m_activePreviewTimeEggCancelTxt.Value = flag2;
		if (flag2)
		{
			m_previewTxtRemainingTimeEgg.Value = text;
		}
		m_txtRemainingTimeEgg.Value = (flag2 ? text2 : text);
	}

	private ulong GetEggEffectivePetGuid()
	{
		if (m_eggData == null)
		{
			return 0uL;
		}
		ulong result = m_eggData.previewPetGuid;
		if (m_isProduct)
		{
			HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData((uint)m_eggData.buildingGuid);
			if (buildData != null && buildData.stationedPetGuidList.Count > 0 && buildData.stationedPetGuidList.get_Item(0) != 0L)
			{
				result = buildData.stationedPetGuidList.get_Item(0);
			}
		}
		return result;
	}

	private void OnClickStart()
	{
		if (!string.IsNullOrEmpty(m_blockClick))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(m_blockClick);
			return;
		}
		double nowServer = TimeUtility.NowServer;
		if (!(m_lastClickStartTime > 0.0) || !(nowServer - m_lastClickStartTime < 0.5))
		{
			m_lastClickStartTime = nowServer;
			switch (m_productInfoDescType)
			{
			case ProductInfoDescType.Normal:
			case ProductInfoDescType.Accessory:
				TryStartNormalProduct();
				break;
			case ProductInfoDescType.Egg:
				TryStartHatchEgg();
				break;
			}
			OnProductStarted?.Invoke();
		}
	}

	private void TryStartNormalProduct()
	{
		if (m_singleQuaData != null && m_singleQuaData.buildingGuid == 0)
		{
			if (CheckIfCanStartSingleQualityProduct())
			{
				uint[] selectMaterialTableIdList = m_formulaModule.GetSelectMaterialTableIdList();
				m_productModule.ReqSimpleProductStart((uint)m_singleQuaData.productId, (uint)m_singleQuaData.selectNum, selectMaterialTableIdList, null);
			}
		}
		else if (m_isMultiQualityProduct)
		{
			if (CheckIfCanStartMultiQualityProduct())
			{
				StartMultiQualityProduct();
			}
		}
		else
		{
			if (!CheckIfCanStartSingleQualityProduct())
			{
				return;
			}
			int productId = m_singleQuaData.productId;
			int buildingGuid = m_singleQuaData.buildingGuid;
			TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId);
			if (data.id > 0)
			{
				int buildGroupType = ((data.group != null && data.group.Count > 0) ? data.group.get_Item(0) : 0);
				if (store.ProductModule.OnGetHomeBuildFunctionType((HomeBuildGroupType)buildGroupType) == HomeBuildFunctionType.EQUIP)
				{
					int selectedGuid = m_formulaModule.GetSelectedGuid();
					store.ProductModule.ReqAccessoryProductStart((uint)buildingGuid, (uint)productId, (uint)selectedGuid, null);
					LuaShitManager.L_ProductStore.DoAction("req_CSProtoAccessoryProductStart", buildingGuid, productId, selectedGuid);
				}
				else
				{
					uint[] selectMaterialTableIdList2 = m_formulaModule.GetSelectMaterialTableIdList();
					m_productModule.ReqNormalProductStart((uint)buildingGuid, (uint)productId, (uint)m_singleQuaData.selectNum, selectMaterialTableIdList2, null);
				}
			}
		}
	}

	private void TryStartHatchEgg()
	{
		if (m_eggData == null)
		{
			return;
		}
		PetEggData eggData = StoreManager.GetStore<PetStore>().GetEggData(m_eggData.eggGuid);
		if (eggData == null || eggData.hatchState != PetEggHatchState.PehsNormal)
		{
			return;
		}
		uint eggGuid = m_eggData.eggGuid;
		int product = TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData(m_eggData.eggConfigId).product;
		if (!HomeUtil.CheckBuildCanProduct((uint)m_eggData.buildingGuid, product))
		{
			return;
		}
		if (AzurWorld.ItemMgr.GetItemNum(3, m_cardItemId) > 0)
		{
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_cardItemId);
			TDPetCatchitem data2 = TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(data.subId);
			string text = ((data.icon.Length != 0) ? data.icon[0] : TDWordsTable.Get("product_star_card_no_icon"));
			if (data2.highvalue == 0)
			{
				PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
				pageCommonTipParams.txtContent = string.Format(TDWordsTable.GetValue("ui_eggSelectCard_tip_text_2"), "<img name=" + text + " w=48 h=48/>", data.name);
				pageCommonTipParams.confirmCallback = () =>
				{
					LuaShitManager.L_PetStore.DoAction("req_hatchPetEgg", m_eggData.buildingGuid, m_eggData.eggGuid);
				};
				pageCommonTipParams.showNoMoreType = EShowNoMoreType.CurLogin;
				pageCommonTipParams.showNoMoreKey = "product_select_card";
				GameUtil.ShowCommonTip(pageCommonTipParams);
			}
			else if (eggData?.affixList != null && (eggData.affixList.Contains(8u) || eggData.affixList.Contains(12u)))
			{
				PageCommonTipParams pageCommonTipParams2 = ClassManager.Get<PageCommonTipParams>();
				pageCommonTipParams2.txtContent = TDWordsTable.GetValue("ui_petegg_card_select_tips_02");
				pageCommonTipParams2.txtConfirm = TDWordsTable.GetValue("ui_eggSelectCard_btn_notice_6");
				pageCommonTipParams2.confirmCallback = () =>
				{
					PageSelectCard.PageSelectCardOptions pageSelectCardOptions = new PageSelectCard.PageSelectCardOptions
					{
						EggGuid = (int)eggGuid,
						CardRefreshAction = () =>
						{
							OnEggCardSwitched?.Invoke(eggGuid);
						}
					};
					UIManager.Open("pageSelectCard", pageSelectCardOptions);
				};
				GameUtil.ShowCommonTip(pageCommonTipParams2);
			}
			else
			{
				PageCommonTipParams pageCommonTipParams3 = ClassManager.Get<PageCommonTipParams>();
				pageCommonTipParams3.txtContent = string.Format(TDWordsTable.GetValue("ui_eggSelectCard_tip_text_2"), "<img name=" + text + " w=48 h=48/>", data.name);
				pageCommonTipParams3.txtSubContent = string.Format(TDWordsTable.GetValue("ui_eggSelectCard_tip_text_3"), data.name);
				pageCommonTipParams3.confirmCallback = () =>
				{
					LuaShitManager.L_PetStore.DoAction("req_hatchPetEgg", m_eggData.buildingGuid, m_eggData.eggGuid);
				};
				GameUtil.ShowCommonTip(pageCommonTipParams3);
			}
			return;
		}
		PageCommonTipParams pageCommonTipParams4 = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams4.txtContent = TDWordsTable.GetValue("ui_eggSelectCard_tip_text_1");
		pageCommonTipParams4.txtConfirm = TDWordsTable.GetValue("ui_eggSelectCard_btn_notice_6");
		pageCommonTipParams4.confirmCallback = () =>
		{
			PageSelectCard.PageSelectCardOptions pageSelectCardOptions = new PageSelectCard.PageSelectCardOptions
			{
				EggGuid = (int)eggGuid,
				CardRefreshAction = () =>
				{
					OnEggCardSwitched?.Invoke(eggGuid);
				}
			};
			UIManager.Open("pageSelectCard", pageSelectCardOptions);
		};
		GameUtil.ShowCommonTip(pageCommonTipParams4);
	}

	private bool CheckIfCanStartSingleQualityProduct()
	{
		if (m_singleQuaData.buildingGuid == 0)
		{
			if (!store.ProductModule.OnIsHadIdleQueueWithFastProduct())
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_product_lack_produce_queue"));
				return false;
			}
			List<RewardData> list = DataUtil.ParseRewardConfig(TDBaseTable<TDProductsTable, TDProducts, int>.GetData(m_singleQuaData.productId).rewardId);
			if (list != null && list.Count > 0 && list.get_Item(0).itemType == 13)
			{
				int num = store.ProductModule.OnGetAllFastProductCount(m_singleQuaData.productId, inProduct: true);
				int num2 = store.ProductModule.OnGetMaxCountFastProduct(m_singleQuaData.productId);
				if (num2 > 0 && num >= num2)
				{
					AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_home_building_reach_limit"));
					return false;
				}
			}
			return m_formulaModule.CheckItemSatisfy();
		}
		if (HomeUtil.CheckBuildCanProduct((uint)m_singleQuaData.buildingGuid, m_singleQuaData.productId))
		{
			return m_formulaModule.CheckItemSatisfy();
		}
		return false;
	}

	private bool CheckIfCanStartMultiQualityProduct()
	{
		int defaultProductId = TDProductsMultiQualityTable.GetDefaultProductId(m_multiQuaData.foodGroupId);
		if (defaultProductId > 0)
		{
			TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(defaultProductId);
			if (data.id > 0 && data.isNeedPet)
			{
				HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData((uint)m_multiQuaData.buildingGuid);
				if (buildData == null || buildData.petGuid == 0L)
				{
					AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_pageHomeCook_01"));
					return false;
				}
			}
		}
		if (HomeUtil.CheckBuildCanProduct((uint)m_multiQuaData.buildingGuid, m_multiQuaData.productId))
		{
			return m_formulaModule.CheckItemSatisfy();
		}
		return false;
	}

	private void StartMultiQualityProduct()
	{
		Dictionary<int, int> selectFoodInfo = m_formulaModule.GetSelectFoodInfo(out var groupId);
		if (groupId == 0)
		{
			return;
		}
		int buildingGuid = m_multiQuaData.buildingGuid;
		int selectNum = m_multiQuaData.selectNum;
		List<List<int>> allNeedMaterial = TDProductsMultiQualityTable.GetAllNeedMaterial(groupId);
		int cookId = groupId;
		CSCookRequest cSCookRequest = new CSCookRequest();
		cSCookRequest.buildGuid = (uint)buildingGuid;
		cSCookRequest.cookId = (uint)cookId;
		cSCookRequest.cookCount = (uint)selectNum;
		if (allNeedMaterial != null)
		{
			for (int i = 0; i < allNeedMaterial.Count && i < 4; i++)
			{
				List<int> list = allNeedMaterial.get_Item(i);
				int groupId2 = list.get_Item(0);
				int itemNum = list.get_Item(1);
				int value = 0;
				selectFoodInfo?.TryGetValue(i + 1, out value);
				int itemId = TDFoodMaterialGroupTable.GetItemId(groupId2, value);
				SimpleItem simpleItem = new SimpleItem();
				simpleItem.itemId = (uint)itemId;
				simpleItem.itemNum = (uint)itemNum;
				cSCookRequest.cookMaterials.Add(simpleItem);
			}
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoCookRequest, cSCookRequest, null, isMask: false);
	}

	private void StartEggHatchTimer()
	{
		NewOrResetTimer("EggHatchTimerKey", (float _) =>
		{
			RefreshEggTime();
		}, 0.5f, -1);
		RefreshEggTime();
	}

	private void OnClickCancel()
	{
		if (m_productInfoDescType == ProductInfoDescType.Egg && m_eggData != null)
		{
			uint buildingGuid = (uint)m_eggData.buildingGuid;
			uint productGuid = m_productModule.GetProductGuidBySpecialGuid(buildingGuid, m_eggData.eggGuid);
			_ = m_eggData.eggGuid;
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_modulePetHatchEggInfoNew_02");
			pageCommonTipParams.confirmCallback = () =>
			{
				m_productModule.ReqCancelProduct(buildingGuid, productGuid, null);
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
	}

	private void OnClickComplete()
	{
		if (m_productInfoDescType == ProductInfoDescType.Egg && m_eggData != null)
		{
			LuaShitManager.L_PetStore.DoAction("onClickHatchOutPetEgg", m_eggData.buildingGuid, (int)m_eggData.eggGuid, t3: true);
		}
	}

	private void OnClickCardSwitch()
	{
		if (m_eggData != null)
		{
			uint eggGuid = m_eggData.eggGuid;
			PageSelectCard.PageSelectCardOptions pageSelectCardOptions = new PageSelectCard.PageSelectCardOptions
			{
				EggGuid = (int)eggGuid,
				CardRefreshAction = () =>
				{
					OnEggCardSwitched?.Invoke(eggGuid);
				}
			};
			UIManager.Open("pageSelectCard", pageSelectCardOptions);
		}
	}

	private void OnClickAddWish()
	{
		Dictionary<int, Dictionary<int, int>> cacheViewIndex2GroupDataIndex = store.ProductModule.GetCacheViewIndex2GroupDataIndex();
		if (m_singleQuaData != null && m_singleQuaData.productId > 0)
		{
			int productId = m_singleQuaData.productId;
			if (CheckCanAddWish(productId))
			{
				cacheViewIndex2GroupDataIndex.TryGetValue(productId, out var value);
				PageWishAddDetailOptions pageWishAddDetailOptions = ClassManager.Get<PageWishAddDetailOptions>();
				pageWishAddDetailOptions.productId = productId;
				pageWishAddDetailOptions.selects = value;
				pageWishAddDetailOptions.isMutiQua = false;
				UIManager.Open("pageWishAddDetail", pageWishAddDetailOptions);
			}
		}
		else if (m_multiQuaData != null && m_multiQuaData.productId > 0)
		{
			int productId2 = m_multiQuaData.productId;
			if (CheckCanAddWish(productId2))
			{
				List<List<int>> multiQuaProductNeedMaterial = GetMultiQuaProductNeedMaterial();
				cacheViewIndex2GroupDataIndex.TryGetValue(m_multiQuaData.foodGroupId, out var value2);
				PageWishAddDetailOptions pageWishAddDetailOptions2 = ClassManager.Get<PageWishAddDetailOptions>();
				pageWishAddDetailOptions2.productId = productId2;
				pageWishAddDetailOptions2.materials = multiQuaProductNeedMaterial;
				pageWishAddDetailOptions2.selects = value2;
				pageWishAddDetailOptions2.isMutiQua = true;
				UIManager.Open("pageWishAddDetail", pageWishAddDetailOptions2);
			}
		}
	}

	private bool CheckCanAddWish(int productId)
	{
		HomeStoreModule_Product productModule = StoreManager.GetStore<HomeStore>().ProductModule;
		productModule.GetLimitForBuildingItem(productId, out var count, out var limitCnt);
		if (limitCnt > 0 && count >= limitCnt)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_home_building_reach_limit"));
			return false;
		}
		productModule.GetIsExistMaxProductLimitById(productId, excludeQueue: true, out var isHadMax, out var canProductMaxNum);
		if (isHadMax && canProductMaxNum <= 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("home_wishlist_item_reachlimit"));
			return false;
		}
		int productCount = AzurWorld.HomeMgr.WishModule.GetProductCount(productId);
		if (limitCnt > 0 && count + productCount >= limitCnt)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("home_wishlist_item_reachlimit"));
			return false;
		}
		return true;
	}

	private List<List<int>> GetMultiQuaProductNeedMaterial()
	{
		Dictionary<int, int> selectFoodInfo = m_formulaModule.GetSelectFoodInfo(out var groupId);
		if (groupId == 0)
		{
			return null;
		}
		List<List<int>> allNeedMaterial = TDProductsMultiQualityTable.GetAllNeedMaterial(groupId);
		List<List<int>> list = new List<List<int>>();
		if (allNeedMaterial != null)
		{
			for (int i = 0; i < allNeedMaterial.Count && i < 4; i++)
			{
				List<int> list2 = allNeedMaterial.get_Item(i);
				int groupId2 = list2.get_Item(0);
				int item = list2.get_Item(1);
				int value = 0;
				selectFoodInfo?.TryGetValue(i + 1, out value);
				int itemId = TDFoodMaterialGroupTable.GetItemId(groupId2, value);
				list.Add(new List<int> { 3, itemId, item });
			}
		}
		return list;
	}

	private void TryGotoTechnology()
	{
		int num = 0;
		if (m_singleQuaData != null)
		{
			num = m_singleQuaData.productId;
		}
		else if (m_multiQuaData != null && m_multiQuaData.productIdList != null && m_multiQuaData.productIdList.Count > 0)
		{
			num = m_multiQuaData.productIdList.get_Item(0);
		}
		if (num != 0)
		{
			int conditionTechTreeId = store.ProductModule.GetConditionTechTreeId(num);
			LuaUIOptions luaUIOptions = ClassManager.Get<LuaUIOptions>();
			luaUIOptions.table = LuaManager.GetLuaEnv().NewTable();
			luaUIOptions.table.Set("selectTreeId", conditionTechTreeId);
			luaUIOptions.table.Set("productId", num);
			luaUIOptions.table.Set("isTopLayer", value: true);
			UIManager.Open("pageHomeScienceMain", luaUIOptions);
		}
	}

	public Animation GetAnimationComponent()
	{
		return m_animation;
	}

	public void PlayAnimationOfName(string animationName)
	{
		if (m_animation.isPlaying)
		{
			m_animation.Stop();
		}
		m_animation.Play(animationName);
	}

	public void SetRefreshBuildCellCallback(Action<int> callback)
	{
		OnRefreshBuildCell = callback;
	}

	public int GetNormalProductMaxCanDo()
	{
		return m_formulaModule.GetMaxCanDo();
	}

	public void SetNormalProductSelectNum(int selectNum)
	{
		m_formulaModule.SetSelectNum(selectNum);
		if (m_isMultiQualityProduct)
		{
			if (m_multiQuaData != null)
			{
				m_multiQuaData.selectNum = selectNum;
			}
		}
		else if (m_singleQuaData != null)
		{
			m_singleQuaData.selectNum = selectNum;
		}
	}

	public void SetAttributionProduct(bool isProduct)
	{
		m_isProduct = isProduct;
	}

	public void OnGetParentTab(int parentTab)
	{
		m_parentTab = parentTab;
	}

	public void RefreshPreviewPetGuid(int buildGuid, ulong previewPetGuid)
	{
		m_descNormal.RefreshPreviewPetGuid(buildGuid, previewPetGuid);
		if (m_eggData != null && m_eggData.buildingGuid == buildGuid)
		{
			m_eggData.previewPetGuid = previewPetGuid;
			RefreshTime();
			if (previewPetGuid != 0L)
			{
				RefreshEggHatchState();
			}
		}
	}

	public void UpdateKiboWorkInfo(LuaTable kiboExpInfos)
	{
		if (m_descAccessory != null && m_descAccessory.scriptObject != null)
		{
			m_descAccessory.scriptObject.DoAction("updateKiboWorkInfo", kiboExpInfos);
		}
	}

	private void RefreshMainView()
	{
		if (m_singleQuaData != null)
		{
			OnRefreshBuildCell?.Invoke(m_singleQuaData.productId);
		}
	}

	private void OnEventRefreshPetEgg(EPetStoreEvent eventType, VarList args)
	{
		if (m_productInfoDescType == ProductInfoDescType.Egg && m_eggData != null && m_eggData.previewPetGuid != 0L)
		{
			RefreshEggHatchState();
		}
	}

	private void OnEventRefreshPet(LuaTable homeBuilds)
	{
		if (homeBuilds == null || m_singleQuaData == null)
		{
			return;
		}
		if (m_singleQuaData.buildingGuid != 0)
		{
			for (int i = 1; i <= homeBuilds.Length; i++)
			{
				LuaTable luaTable = homeBuilds.Get<LuaTable>(i);
				if (luaTable != null)
				{
					int num = luaTable.Get<int>("guid");
					ulong num2 = luaTable.Get<ulong>("station_pet_guid");
					luaTable.Dispose();
					if (num == m_singleQuaData.buildingGuid && num2 != 0L)
					{
						OnRefreshBuildCell?.Invoke(m_singleQuaData.productId);
						return;
					}
				}
			}
		}
		RefreshTime();
		if (m_singleQuaData.buildingGuid == 0)
		{
			m_goBlockClick.Value = false;
			return;
		}
		RefreshTime();
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData((uint)m_singleQuaData.buildingGuid);
		if (buildData != null && buildData.petGuid != 0L)
		{
			return;
		}
		int productId = m_singleQuaData.productId;
		if (productId > 0)
		{
			TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId);
			int buildGroupType = ((data.group != null && data.group.Count > 0) ? data.group.get_Item(0) : 0);
			if (store.ProductModule.OnGetHomeBuildFunctionType((HomeBuildGroupType)buildGroupType) == HomeBuildFunctionType.EQUIP)
			{
				m_goBlockClick.Value = true;
				m_blockClick = TDWordsTable.GetValue("ui_product_need_pet");
			}
		}
	}

	public bool IsSelectNumActive()
	{
		if (m_productInfoDescType == ProductInfoDescType.Normal && m_descNormal != null)
		{
			return m_descNormal.IsSelectNumActive();
		}
		return false;
	}

	public void RefreshBottomShortCut()
	{
		if (!(inputActionBinding != null))
		{
			return;
		}
		string groupName = "GroupInfoEgg";
		if (m_productInfoDescType != ProductInfoDescType.Egg)
		{
			bool flag = IsSelectNumActive();
			if (((m_multiQuaData != null) ? HomeUtil.GetBuildingType((uint)m_multiQuaData.buildingGuid) : 0) != 10)
			{
				groupName = (flag ? "GroupInfo" : "GroupInfoNoSelectNum");
			}
			else
			{
				groupName = (flag ? "GroupInfoCook" : "GroupInfoCookNoSelectNum");
			}
		}
		bool bDispatchEvent = UIPageAreaStateMachine.instance.IsCurrentAreaByModule("moduleProductInfoNormal", "AreaProductInfo");
		inputActionBinding.SetBottomCutsGroupInitName(groupName, "AreaProductInfo", bDispatchEvent);
	}
}
