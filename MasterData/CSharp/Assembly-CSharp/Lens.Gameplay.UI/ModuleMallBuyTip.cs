using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Common;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMallBuyTip : UIModule
{
	private struct CellData
	{
		public int goodsId;

		public int slotId;

		public int curShopId;

		public bool soldOutMask;

		public bool lockActive;

		public int stockNum;

		public double deadTime;

		public double resetTime;

		public bool isPurchase;

		public bool isNoneMallGoods;

		public List<int> resBarItemTplIdList;

		public bool payByCash;
	}

	private struct GoodsData
	{
		public string item;

		public LangString desc;

		public int specialPrice;

		public List<LangString> unlockDesc;

		public LangString goodsName;

		public LangString limitTxt;

		public List<string> specialTips;

		public List<List<int>> costId;

		public string icon;

		public int rarity;

		public int refreshType;

		public int giftType;
	}

	public enum MallBuyTipGamepadConfigType
	{
		Item,
		Gift,
		GiftNav
	}

	protected const string ACTIVE_ITEM = "active_item";

	protected const string ACTIVE_ITEM_BTN_BUY = "active_itemBtnBuy";

	protected const string MODULE_ITEM_BTN_BUY = "module_itemBtnBuy";

	protected const string TXT_GOODS_DES = "txt_goodsDes";

	protected const string ACTIVE_GIFT = "active_gift";

	protected const string SCROLL_LIST_GOODS = "scrollList_goods";

	protected const string ACTIVE_LOCKED_BTN = "active_lockedBtn";

	protected const string TXT_UNLOCK_TIPS = "txt_unlockTips";

	protected const string ACTIVE_SOLD_OUT_BTN = "active_soldOutBtn";

	protected const string ACTIVE_LEFT_TIME = "active_leftTime";

	protected const string TXT_LEFT_TIME = "txt_leftTime";

	protected const string TXT_ITEM_NUM = "txt_itemNum";

	protected const string IMG_ITEM_ICON = "img_itemIcon";

	protected const string SPECIAL_TIPS_ACTIVE = "specialTipsActive";

	protected const string TXT_SPECIAL_TIPS = "txt_specialTips";

	protected const string ACTIVE_LIMIT_NODE = "active_limitNode";

	protected const string TXT_LIMIT_TIPS = "txt_limitTips";

	protected const string TXT_FIRST_NAME = "txt_firstName";

	protected const string ON_CLICK_ITEM = "onClickItem";

	protected const string ACTIVE_QUALITY_EFT_5 = "active_qualityEft_5";

	protected const string ACTIVE_QUALITY_EFT_4 = "active_qualityEft_4";

	protected const string ACTIVE_QUALITY_EFT_3 = "active_qualityEft_3";

	protected const string ACTIVE_QUALITY_EFT_2 = "active_qualityEft_2";

	protected const string ACTIVE_QUALITY_EFT_1 = "active_qualityEft_1";

	protected const string ACTIVE_ICON = "active_icon";

	protected const string ACTIVE_RECT_PET = "active_rect_Pet";

	protected const string ON_CLICK_PET_ICON = "onClickPetIcon";

	protected const string ACTIVE_RECT_HERO = "active_rect_hero";

	protected const string IMG_TEX_ICON_HERO_L = "img_texIconHeroL";

	protected const string ON_CLICK_BG = "onClickBg";

	protected const string ON_CLICK_HERO_ICON = "onClickHeroIcon";

	protected const string MODULE_SELECT_NUM_MODULE = "module_selectNumModule";

	protected const string MODULE_SELECT_NUM_MOBILE_MODULE = "module_selectNumMobileModule";

	protected const string SHOP_TAG = "shopTag";

	protected const string ACTIVE_SHOP_TAG = "active_shopTag";

	protected const string TXT_INTRODUCTION = "txt_Introduction";

	protected const string ACTIVE_TXT_NUM = "active_txtNum";

	protected const string ACTIVE_DESC_CENTER_LINE = "active_descCenterLine";

	protected const string ACTIVE_BUTTON_SHOP_SOLD_OUT = "active_buttonShopSoldOut";

	protected const string ACTIVE_BUTTON_SHOP_SOLD_OUT_DISCOUNT = "active_buttonShopSoldOutDiscount";

	protected const string ACTIVE_BUTTON_SHOP_SOLD = "active_buttonShopSold";

	protected const string ACTIVE_BUTTON_SHOP_SOLD_RECEIVE = "active_buttonShopSoldReceive";

	protected const string MODULE_ITEM_BTN_LOCK = "module_itemBtnLock";

	protected const string ACTIVE_MODULE_SELECT_NUM = "active_moduleSelectNum";

	protected const string ACTIVE_MODULE_SELECT_NUM_MOBILE = "active_moduleSelectNumMobile";

	protected const string BTN_CLOSE = "btn_close";

	protected const string ENABLE_ITEM_CLICK = "enable_itemClick";

	protected const string MODULE_NUM_SLIDER = "module_numSlier";

	protected const string ACTIVE_MODULE_NUM_SLIDER = "active_moduleNumSlider";

	protected GameObjectBinderWrapBool m_activeItem;

	protected GameObjectBinderWrapBool m_activeItemBtnBuy;

	protected UIBindingBinderWrap<ModuleButtonMall> m_moduleItemBtnBuy;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGoodsDes;

	protected GameObjectBinderWrapBool m_activeGift;

	protected LGridViewBinderModuleWrap<CellIconBag> m_scrollListGoods;

	protected GameObjectBinderWrapBool m_activeLockedBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnlockTips;

	protected GameObjectBinderWrapBool m_activeSoldOutBtn;

	protected GameObjectBinderWrapBool m_activeLeftTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLeftTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtItemNum;

	protected LImageBinderWrap<string> m_imgItemIcon;

	protected GameObjectBinderWrapBool m_specialTipsActive;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSpecialTips;

	protected GameObjectBinderWrapBool m_activeLimitNode;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLimitTips;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFirstName;

	protected LButtonBinderWrap<UnityAction> m_onClickItem;

	protected GameObjectBinderWrapBool m_activeQualityEft5;

	protected GameObjectBinderWrapBool m_activeQualityEft4;

	protected GameObjectBinderWrapBool m_activeQualityEft3;

	protected GameObjectBinderWrapBool m_activeQualityEft2;

	protected GameObjectBinderWrapBool m_activeQualityEft1;

	protected GameObjectBinderWrapBool m_activeIcon;

	protected GameObjectBinderWrapBool m_activeRectPet;

	protected LButtonBinderWrap<UnityAction> m_onClickPetIcon;

	protected GameObjectBinderWrapBool m_activeRectHero;

	protected LImageBinderWrap<string> m_imgTexIconHeroL;

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected LButtonBinderWrap<UnityAction> m_onClickHeroIcon;

	protected UIBindingBinderWrap<ShopTagItem> m_shopTag;

	protected GameObjectBinderWrapBool m_activeShopTag;

	protected LTextMeshProUGUIBinderWrap<string> m_txtIntroduction;

	protected GameObjectBinderWrapBool m_activeTxtNum;

	protected GameObjectBinderWrapBool m_activeDescCenterLine;

	protected GameObjectBinderWrapBool m_activeButtonShopSoldOut;

	protected GameObjectBinderWrapBool m_activeButtonShopSoldOutDiscount;

	protected GameObjectBinderWrapBool m_activeButtonShopSold;

	protected GameObjectBinderWrapBool m_activeButtonShopSoldReceive;

	protected UIBindingBinderWrap<ModuleButtonMall> m_moduleItemLockBuy;

	protected GameObjectBinderWrapBool m_activeModuleSelectNum;

	protected GameObjectBinderWrapBool m_activeMobileModuleSelectNum;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LButtonBinderWrapBool m_enableItemClick;

	protected GameObjectBinderWrapBool m_activeModuleNumSlider;

	protected const string CTRL_SOLD_OUT = "ctrl_soldOut";

	protected const string MALL_ANIM = "mallAnim";

	protected const string CTRL_STATUS = "ctrl_status";

	protected const string CTRL_TIME_IMG = "ctrl_timeImg";

	protected const string ACTIVE_GAMEPADTIP = "active_gamepadTip";

	protected LStatusCtrl m_ctrlSoldOut;

	protected Animation m_mallAnim;

	protected LStatusCtrl m_ctrlStatus;

	protected LStatusCtrl m_ctrlTimeImg;

	protected RectTransform m_gamepadTip;

	private readonly List<RewardData> m_giftRewards = new List<RewardData>();

	private bool m_isPc;

	private CellData m_itemData;

	private GoodsData m_transGoodsCfg;

	private bool m_isPurchase;

	private TDMallPayGoods m_purchaseConfig;

	private TDMallGoods m_goodsConfig;

	private int m_itemType;

	private int m_itemId;

	private int m_currencyType;

	private int m_currencyId;

	private bool m_costIdValid;

	private int m_curBuyNum = 1;

	private int m_countdownTimerId = -1;

	private double m_nearTime = -1.0;

	private double m_lastClickTime;

	private bool m_isNumSlider;

	private ModuleSelectNum m_moduleSelectNumModule;

	private ModuleSelectNum m_moduleSelectNumMobileModule;

	private ModuleSelectNumSlider m_moduleSelectNumSlider;

	private ModuleBtn m_moduleGiftBtnBuy;

	private ShopTagItem shopTagModule;

	private ModuleButtonMall mallBtnModule;

	private ModuleButtonMall mallLockBtnModule;

	public Action m_closeCallBack;

	private readonly int CUSTOM_TERM_REFRESH_TIME = 6;

	private MallBuyTipGamepadConfigType m_activeGamepadConfig;

	private int m_unlockCountdownTimerId = -1;

	private TDGoods m_noneMallgoodsConfig;

	protected const string ACTIVE_PET_INFO = "active_petInfo";

	protected const string MODULE_PET_SIMPLE_TAGS = "modulePetNewSimpleTags";

	protected const string MODULE_PET_PIXEL_ICON = "modulePetPixelIcon";

	protected const string TXT_PET_HEIGHT = "txt_petHeight";

	protected const string TXT_PET_RACE = "txt_petRace";

	protected const string TXT_PET_STAGE = "txt_petStage";

	protected const string TXT_PET_DESC = "txt_petDesc";

	protected const string ACTIVE_PET_CROWN = "active_petCrown";

	protected const string IMG_PET_CROWN = "img_petCrown";

	protected const string ACTIVE_BIG_PET_CROWN = "active_bigPetCrown";

	protected const string IMG_BIG_PET_CROWN = "img_bigPetCrown";

	protected GameObjectBinderWrapBool m_activePetInfo;

	protected UIBindingBinderWrap<ModulePetNewSimpleTags> m_modulePetSimpleTags;

	protected UIBindingBinderWrap<ModulePetPixelIcon> m_modulePetPixelIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetHeight;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetRace;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetStage;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetDesc;

	protected GameObjectBinderWrapBool m_activePetCrown;

	protected LImageBinderWrap<string> m_imgPetCrown;

	protected GameObjectBinderWrapBool m_activeBigPetCrown;

	protected LImageBinderWrap<string> m_imgBigPetCrown;

	private ShopStore mShopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_ctrlSoldOut = bind.GetComponent<LStatusCtrl>("ctrl_soldOut");
		m_mallAnim = bind.GetComponent<Animation>("mallAnim");
		m_ctrlStatus = bind.GetComponent<LStatusCtrl>("ctrl_status");
		m_ctrlTimeImg = bind.GetComponent<LStatusCtrl>("ctrl_timeImg");
		m_gamepadTip = bind.GetComponent<RectTransform>("active_gamepadTip");
		m_activeItem = new GameObjectBinderWrapBool("active_item", bind);
		m_activeItemBtnBuy = new GameObjectBinderWrapBool("active_itemBtnBuy", bind);
		m_moduleItemBtnBuy = new UIBindingBinderWrap<ModuleButtonMall>("module_itemBtnBuy", bind, this);
		m_txtGoodsDes = new LTextMeshProUGUIBinderWrap<string>("txt_goodsDes", bind);
		m_activeGift = new GameObjectBinderWrapBool("active_gift", bind);
		m_scrollListGoods = new LGridViewBinderModuleWrap<CellIconBag>("scrollList_goods", bind, this);
		m_activeLockedBtn = new GameObjectBinderWrapBool("active_lockedBtn", bind);
		m_txtUnlockTips = new LTextMeshProUGUIBinderWrap<string>("txt_unlockTips", bind);
		m_activeSoldOutBtn = new GameObjectBinderWrapBool("active_soldOutBtn", bind);
		m_activeLeftTime = new GameObjectBinderWrapBool("active_leftTime", bind);
		m_txtLeftTime = new LTextMeshProUGUIBinderWrap<string>("txt_leftTime", bind);
		m_txtItemNum = new LTextMeshProUGUIBinderWrap<string>("txt_itemNum", bind);
		m_imgItemIcon = new LImageBinderWrap<string>("img_itemIcon", bind);
		m_specialTipsActive = new GameObjectBinderWrapBool("specialTipsActive", bind);
		m_txtSpecialTips = new LTextMeshProUGUIBinderWrap<string>("txt_specialTips", bind);
		m_activeLimitNode = new GameObjectBinderWrapBool("active_limitNode", bind);
		m_txtLimitTips = new LTextMeshProUGUIBinderWrap<string>("txt_limitTips", bind);
		m_txtFirstName = new LTextMeshProUGUIBinderWrap<string>("txt_firstName", bind);
		m_onClickItem = new LButtonBinderWrap<UnityAction>("onClickItem", bind);
		m_activeQualityEft5 = new GameObjectBinderWrapBool("active_qualityEft_5", bind);
		m_activeQualityEft4 = new GameObjectBinderWrapBool("active_qualityEft_4", bind);
		m_activeQualityEft3 = new GameObjectBinderWrapBool("active_qualityEft_3", bind);
		m_activeQualityEft2 = new GameObjectBinderWrapBool("active_qualityEft_2", bind);
		m_activeQualityEft1 = new GameObjectBinderWrapBool("active_qualityEft_1", bind);
		m_activeIcon = new GameObjectBinderWrapBool("active_icon", bind);
		m_activeRectPet = new GameObjectBinderWrapBool("active_rect_Pet", bind);
		m_onClickPetIcon = new LButtonBinderWrap<UnityAction>("onClickPetIcon", bind);
		m_activeRectHero = new GameObjectBinderWrapBool("active_rect_hero", bind);
		m_imgTexIconHeroL = new LImageBinderWrap<string>("img_texIconHeroL", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClickBg", bind);
		m_onClickHeroIcon = new LButtonBinderWrap<UnityAction>("onClickHeroIcon", bind);
		m_shopTag = new UIBindingBinderWrap<ShopTagItem>("shopTag", bind, this);
		m_activeShopTag = new GameObjectBinderWrapBool("active_shopTag", bind);
		m_txtIntroduction = new LTextMeshProUGUIBinderWrap<string>("txt_Introduction", bind);
		m_activeTxtNum = new GameObjectBinderWrapBool("active_txtNum", bind);
		m_activeDescCenterLine = new GameObjectBinderWrapBool("active_descCenterLine", bind);
		m_activeButtonShopSoldOut = new GameObjectBinderWrapBool("active_buttonShopSoldOut", bind);
		m_activeButtonShopSoldOutDiscount = new GameObjectBinderWrapBool("active_buttonShopSoldOutDiscount", bind);
		m_activeButtonShopSold = new GameObjectBinderWrapBool("active_buttonShopSold", bind);
		m_activeButtonShopSoldReceive = new GameObjectBinderWrapBool("active_buttonShopSoldReceive", bind);
		m_moduleItemLockBuy = new UIBindingBinderWrap<ModuleButtonMall>("module_itemBtnLock", bind, this);
		m_activeModuleSelectNum = new GameObjectBinderWrapBool("active_moduleSelectNum", bind);
		m_activeMobileModuleSelectNum = new GameObjectBinderWrapBool("active_moduleSelectNumMobile", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_enableItemClick = new LButtonBinderWrapBool("enable_itemClick", bind);
		m_moduleSelectNumSlider = AddModule<ModuleSelectNumSlider, GameObject>(this, bind.Get<UIBinding>("module_numSlier")?.gameObject);
		m_activeModuleNumSlider = new GameObjectBinderWrapBool("active_moduleNumSlider", bind);
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			m_moduleSelectNumMobileModule = AddModule<ModuleSelectNum, GameObject>(this, bind.Get<UIBinding>("module_selectNumMobileModule")?.gameObject);
		}
		else
		{
			m_moduleSelectNumModule = AddModule<ModuleSelectNum, GameObject>(this, bind.Get<UIBinding>("module_selectNumModule")?.gameObject);
		}
		BindPetInfoComponent();
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc("refreshAttr", OnEnvetRefreshCurrency);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.ScGetGoodsList, OnScGetGoodsList);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleItemBtnBuy.Dispose();
		m_scrollListGoods.Dispose();
		m_moduleItemLockBuy.Dispose();
		m_shopTag.Dispose();
		m_modulePetSimpleTags.Dispose();
		if (m_ctrlSoldOut != null)
		{
			m_ctrlSoldOut.Bind(bind);
		}
		if (m_ctrlStatus != null)
		{
			m_ctrlStatus.Bind(bind);
		}
		if (m_ctrlTimeImg != null)
		{
			m_ctrlTimeImg.Bind(bind);
		}
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc("refreshAttr", OnEnvetRefreshCurrency);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.ScGetGoodsList, OnScGetGoodsList);
	}

	private void OnEnvetRefreshCurrency()
	{
		if (m_itemData.isNoneMallGoods)
		{
			bool shopItemLockActive = mShopStore.GetShopItemLockActive(m_itemData.curShopId, m_itemData.goodsId);
			m_itemData.lockActive = shopItemLockActive;
			UpdateCommonInfo();
		}
		ItemRefreshBuyButton();
		RefreshSelectNumModule();
	}

	private void OnScGetGoodsList(EShopEvent id, VarList args)
	{
		if (args != null && m_itemData.curShopId > 0 && args.GetInt(0) == m_itemData.curShopId && m_ctrlTimeImg.CurSelected == 1)
		{
			m_itemData.deadTime = mShopStore.GetGoodsEndtime(m_itemData.goodsId);
			m_itemData.resetTime = mShopStore.GetGoodsResetTime(m_itemData.goodsId);
			m_itemData.stockNum = mShopStore.GetGoodsStockNum(m_itemData.curShopId, m_itemData.goodsId);
			m_itemData.soldOutMask = m_itemData.stockNum <= 0;
			InitCommonInfo();
		}
	}

	public MallBuyTipGamepadConfigType GetCurrentGamepadConfig()
	{
		return m_activeGamepadConfig;
	}

	public override void Created()
	{
		m_isPc = !Application.isMobilePlatform;
		m_onClickBg.Add = OnClickClose;
		m_btnClose.Add = OnClickClose;
		m_onClickItem.Add = OnClickItem;
		m_onClickPetIcon.Add = OnClickItem;
		m_onClickHeroIcon.Add = OnClickItem;
		shopTagModule = m_shopTag.Value;
		mallBtnModule = m_moduleItemBtnBuy.Value;
		mallLockBtnModule = m_moduleItemLockBuy.Value;
		m_scrollListGoods.SetOnAddAction(OnRefreshGiftCell);
	}

	public void SetOptionData(ShopBuyTipOptions shopOpts, Action onCloseCallBack = null)
	{
		if (shopOpts != null)
		{
			m_itemData.goodsId = shopOpts.goodsId;
			m_itemData.slotId = shopOpts.slotId;
			m_itemData.curShopId = shopOpts.curShopId;
			m_itemData.soldOutMask = shopOpts.soldOutMask;
			m_itemData.lockActive = shopOpts.lockActive;
			m_itemData.stockNum = shopOpts.stockNum;
			m_itemData.deadTime = shopOpts.deadTime;
			m_itemData.resetTime = shopOpts.resetTime;
			m_itemData.isPurchase = shopOpts.isPurchase;
			m_itemData.isNoneMallGoods = shopOpts.isNoneMallGoods;
			m_itemData.resBarItemTplIdList = shopOpts.resBarItemTplIdList;
			m_itemData.payByCash = shopOpts.payByCash;
			m_isNumSlider = shopOpts.isNumSlider;
		}
		m_closeCallBack = onCloseCallBack;
		if (m_itemData.isNoneMallGoods)
		{
			InitNoneMallFromData();
		}
		else
		{
			InitFromData();
		}
		if (m_activeGift.Value || !CheckSelectNumCompShow())
		{
			m_activeGamepadConfig = MallBuyTipGamepadConfigType.Gift;
		}
		else
		{
			m_activeGamepadConfig = MallBuyTipGamepadConfigType.Item;
		}
	}

	public bool CheckSelectNumCompShow()
	{
		if (!m_activeModuleSelectNum.Value && !m_activeMobileModuleSelectNum.Value)
		{
			return m_activeModuleNumSlider.Value;
		}
		return true;
	}

	private void OnRefreshGiftCell(GameObject obj, int index, bool flag, CellIconBag cell)
	{
		RewardUtil.GetRewardName(m_giftRewards.get_Item(index));
		cell.SetGeneralContent(m_giftRewards.get_Item(index).itemType, m_giftRewards.get_Item(index).itemId, m_giftRewards.get_Item(index).itemNum);
	}

	public void OnClickClose()
	{
		m_closeCallBack?.Invoke();
	}

	private void OnClickItem()
	{
		if (m_transGoodsCfg.giftType != 2)
		{
			if (m_itemType == 1)
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("heroIdList", BuildLuaArray(m_itemId));
				luaOptions.table.Set("pageType", 2);
				UIManager.Open("pageHero", luaOptions);
			}
			else if (m_itemType == 9)
			{
				LuaUIOptions luaOptions2 = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions2.table.Set("heroGuid", m_itemId);
				luaOptions2.table.Set("soulEssenceGuid", m_itemId);
				luaOptions2.table.Set("pageType", 4);
				UIManager.Open("pageSoulEssencePreview", luaOptions2);
			}
			else
			{
				LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", m_itemType, m_itemId);
			}
		}
	}

	private static LuaTable BuildLuaArray(int value)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set(1, value);
		return luaTable;
	}

	private void InitFromData()
	{
		m_isPurchase = m_itemData.isPurchase;
		if (m_isPurchase)
		{
			m_purchaseConfig = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_itemData.goodsId);
			m_transGoodsCfg.item = m_purchaseConfig.item;
			m_transGoodsCfg.desc = m_purchaseConfig.desc;
			m_transGoodsCfg.specialPrice = m_purchaseConfig.specialPrice;
			m_transGoodsCfg.unlockDesc = m_purchaseConfig.unlockDesc;
			m_transGoodsCfg.goodsName = m_purchaseConfig.goodsName;
			m_transGoodsCfg.limitTxt = m_purchaseConfig.limitTxt;
			m_transGoodsCfg.specialTips = m_purchaseConfig.specialTips;
			m_transGoodsCfg.costId = null;
			m_transGoodsCfg.icon = ((m_purchaseConfig.icon.Length != 0) ? m_purchaseConfig.icon[0] : null);
			m_transGoodsCfg.rarity = m_purchaseConfig.rarity;
			m_transGoodsCfg.refreshType = m_purchaseConfig.refreshType;
			m_transGoodsCfg.giftType = m_purchaseConfig.giftType;
		}
		else
		{
			m_goodsConfig = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(m_itemData.goodsId);
			m_transGoodsCfg.item = m_goodsConfig.item;
			m_transGoodsCfg.desc = m_goodsConfig.desc;
			m_transGoodsCfg.specialPrice = m_goodsConfig.specialPrice;
			m_transGoodsCfg.unlockDesc = m_goodsConfig.unlockDesc;
			m_transGoodsCfg.goodsName = m_goodsConfig.goodsName;
			m_transGoodsCfg.limitTxt = m_goodsConfig.limitTxt;
			m_transGoodsCfg.specialTips = m_goodsConfig.specialTips;
			m_transGoodsCfg.costId = m_goodsConfig.costId;
			m_transGoodsCfg.icon = ((m_goodsConfig.icon.Length != 0) ? m_goodsConfig.icon[0] : null);
			m_transGoodsCfg.rarity = m_goodsConfig.rarity;
			m_transGoodsCfg.refreshType = m_goodsConfig.refreshType;
			m_transGoodsCfg.giftType = m_goodsConfig.giftType;
		}
		List<RewardData> list = new List<RewardData>();
		list = DataUtil.ParseRewardConfig(m_transGoodsCfg.item);
		(m_itemType, m_itemId) = RewardUtil.GetFirstPairFromRewardStr(m_transGoodsCfg.item);
		if (m_isPurchase)
		{
			m_currencyType = 10;
			m_currencyId = 99001;
			m_costIdValid = false;
		}
		else
		{
			List<List<int>> costId = m_transGoodsCfg.costId;
			m_costIdValid = costId != null && costId.Count > 0;
			m_currencyType = ((m_transGoodsCfg.costId != null && m_costIdValid) ? m_transGoodsCfg.costId.get_Item(0).get_Item(0) : 0);
			m_currencyId = ((m_transGoodsCfg.costId != null && m_costIdValid) ? m_transGoodsCfg.costId.get_Item(0).get_Item(1) : 0);
		}
		if (m_transGoodsCfg.giftType == 2)
		{
			InitGiftInfo(list);
		}
		else
		{
			InitItemInfo(list);
		}
		InitCommonInfo();
	}

	private void InitGiftInfo(List<RewardData> goodsInfo)
	{
		m_enableItemClick.Value = false;
		m_gamepadTip.gameObject.SetActive(value: false);
		m_activeGift.Value = true;
		m_activeItem.Value = false;
		m_activeTxtNum.Value = false;
		m_activePetInfo.Value = false;
		m_giftRewards.Clear();
		m_giftRewards.AddRange(goodsInfo);
		m_scrollListGoods.Count = m_giftRewards.Count;
		SetGiftIcon();
		ItemRefreshBuyButton();
	}

	private void SetGiftIcon()
	{
		m_activeIcon.Value = true;
		m_activeRectPet.Value = false;
		m_activeRectHero.Value = false;
		m_imgItemIcon.Value = m_transGoodsCfg.icon;
	}

	private void ItemRefreshBuyButton()
	{
		decimal mallOrNoneMallPrice = GetMallOrNoneMallPrice();
		decimal num = (decimal)m_curBuyNum * mallOrNoneMallPrice;
		string empty = string.Empty;
		if (m_itemData.isNoneMallGoods)
		{
			empty = mShopStore.GetNoneMallLinePriceByGoodsId(m_itemData.goodsId, m_curBuyNum);
		}
		else
		{
			empty = ((m_transGoodsCfg.specialPrice > 0) ? mShopStore.GetLinePriceByGoodsId(m_itemData.goodsId) : "");
		}
		string text = "";
		string text2 = "";
		if (m_isPurchase)
		{
			text2 = TDWordsTable.GetValue("ui_pageMallBuyTip_gift_btntext");
			text = ((!(num > 0m) && !Application.isEditor) ? TDWordsTable.GetValue("ui_mallshop_not_sdk_btntext") : mShopStore.GetGoodsDisplayPrice(m_itemData.goodsId));
		}
		else if (num > 0m)
		{
			text = ((int)num).ToString();
			text2 = ((!CheckHomeShop()) ? TDWordsTable.GetValue("ui_pageMallBuyTip_exchange_btntext") : TDWordsTable.GetValue("ui_pageMallBuyTip_gift_btntext"));
		}
		else
		{
			text = "";
			text2 = TDWordsTable.GetValue("ui_pageMallBuyTip_freeRedeem_btntext");
		}
		ModuleButtonMallParams btnParams = new ModuleButtonMallParams
		{
			itemType = m_currencyType,
			itemId = m_currencyId,
			isPurchase = m_isPurchase,
			txtNum = text,
			txtLineNum = empty,
			txtRightTxt = text2
		};
		if (m_itemData.isNoneMallGoods)
		{
			mallBtnModule.SetData(OnNoneMallBtnBuyCallBack, btnParams);
		}
		else
		{
			mallBtnModule.SetData(OnBtnBuyCallBack, btnParams);
		}
		ModuleButtonMallParams btnParams2 = new ModuleButtonMallParams
		{
			itemType = m_currencyType,
			itemId = m_currencyId,
			isPurchase = m_isPurchase,
			txtNum = text,
			txtLineNum = empty,
			txtRightTxt = TDWordsTable.GetValue("menu_common_lock")
		};
		mallLockBtnModule.SetData(() =>
		{
		}, btnParams2);
	}

	private bool CheckHomeShop()
	{
		if (!m_itemData.isNoneMallGoods)
		{
			return false;
		}
		if (m_itemData.curShopId <= 0)
		{
			return false;
		}
		TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(m_itemData.curShopId, showErrorTips: false);
		if (data != null && data.groupId > 0)
		{
			return TDBaseTable<TDShopGroupTable, TDShopGroup, int>.GetData(data.groupId).shopType == mShopStore.GetHomeShopType();
		}
		return false;
	}

	private void InitItemInfo(List<RewardData> goodsInfo)
	{
		m_enableItemClick.Value = true;
		m_gamepadTip.gameObject.SetActive(value: true);
		m_activeGift.Value = false;
		m_activeItem.Value = true;
		if (string.IsNullOrEmpty(m_transGoodsCfg.desc.value) || m_transGoodsCfg.desc.value == "")
		{
			m_txtGoodsDes.Value = RewardUtil.GetRewardDesc(goodsInfo.get_Item(0)).value;
			m_txtIntroduction.Value = RewardUtil.GetRewardSpecialDesc(goodsInfo.get_Item(0)).value;
			m_activeDescCenterLine.Value = m_txtIntroduction.Value != "";
		}
		else
		{
			m_txtGoodsDes.Value = m_transGoodsCfg.desc.value;
			m_txtIntroduction.Value = "";
			m_activeDescCenterLine.Value = false;
		}
		int num = LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", m_itemType, m_itemId);
		m_txtItemNum.Value = num.ToString();
		m_activeTxtNum.Value = true;
		SetTargetItemIconByItemType();
		if (m_itemType == 5 || m_itemType == 30)
		{
			InitPetInfo();
			m_txtGoodsDes.Value = "";
			m_activeDescCenterLine.Value = false;
		}
		else
		{
			m_activePetInfo.Value = false;
		}
		m_curBuyNum = 1;
		RefreshSelectNumModule();
		ItemRefreshBuyButton();
	}

	public void RefreshSelectNumModule()
	{
		Action<int> valueChangeCallback = (int num) =>
		{
			m_curBuyNum = num;
			ItemRefreshBuyButton();
		};
		if (m_isPurchase || m_itemData.lockActive)
		{
			return;
		}
		if (!m_isNumSlider)
		{
			if (!AppConfigManager.IsMobilePlatformForUI)
			{
				m_activeModuleSelectNum.Value = true;
				m_activeMobileModuleSelectNum.Value = false;
				m_moduleSelectNumModule?.initModule(valueChangeCallback, null, GetMaxNum());
			}
			else
			{
				m_activeModuleSelectNum.Value = false;
				m_activeMobileModuleSelectNum.Value = true;
				m_moduleSelectNumMobileModule?.initModule(valueChangeCallback, null, GetMaxNum());
			}
		}
		else
		{
			m_moduleSelectNumSlider?.initModule(valueChangeCallback, GetMaxNum());
		}
	}

	private void SetTargetItemIconByItemType()
	{
		m_activeIcon.Value = false;
		m_activeRectPet.Value = false;
		m_activeRectHero.Value = false;
		if (m_transGoodsCfg.icon != null)
		{
			m_activeIcon.Value = true;
			m_imgItemIcon.Value = m_transGoodsCfg.icon;
			return;
		}
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_itemId);
		if (m_itemType == 10)
		{
			m_activeIcon.Value = true;
			TDCurrency data2 = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(m_itemId);
			m_imgItemIcon.Value = data2.icon[0];
			return;
		}
		if (m_itemType == 1)
		{
			m_activeRectHero.Value = true;
			string avatarTexturePath = GameUtil.GetAvatarTexturePath(m_itemId, 0);
			m_imgTexIconHeroL.Value = avatarTexturePath;
			return;
		}
		if (m_itemType == 9)
		{
			m_activeIcon.Value = true;
			TDSoulessence tpl = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(m_itemId);
			string avatarTexture = TDSoulessenceTable.GetAvatarTexture(ref tpl, 0);
			m_imgItemIcon.Value = avatarTexture;
			return;
		}
		if (m_itemType == 15)
		{
			m_activeIcon.Value = true;
			TDAccessory data3 = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(m_itemId);
			m_imgItemIcon.Value = ((data3.texture.Length != 0) ? data3.texture[0] : string.Empty);
			return;
		}
		if (m_itemType == 33)
		{
			m_activeIcon.Value = true;
			TDAccessory data4 = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetData(m_itemId).accessoryId);
			m_imgItemIcon.Value = ((data4.texture.Length != 0) ? data4.texture[0] : string.Empty);
			return;
		}
		if (m_itemType == 5)
		{
			m_activeRectPet.Value = true;
			return;
		}
		if (m_itemType == 30)
		{
			m_activeRectPet.Value = true;
			return;
		}
		m_activeIcon.Value = true;
		if (data.icon != null && data.icon.Length != 0)
		{
			string value = data.icon[0];
			m_imgItemIcon.Value = value;
			return;
		}
		RewardData data5 = new RewardData
		{
			itemId = m_itemId,
			itemType = m_itemType
		};
		m_imgItemIcon.Value = RewardUtil.GetRewardIcon(data5);
	}

	private void InitCommonInfo()
	{
		UpdateCommonInfo();
		InitCountDownInfo();
		ChangeEffectLevel();
	}

	private void UpdateCommonInfo()
	{
		List<string> specialTips = m_transGoodsCfg.specialTips;
		if (!m_activeGift.Value && !m_isPurchase && !m_itemData.lockActive && !m_itemData.soldOutMask)
		{
			m_activeModuleSelectNum.Value = !m_isNumSlider && !AppConfigManager.IsMobilePlatformForUI;
			m_activeMobileModuleSelectNum.Value = !m_isNumSlider && AppConfigManager.IsMobilePlatformForUI;
			m_activeModuleNumSlider.Value = m_isNumSlider;
		}
		else
		{
			m_activeModuleSelectNum.Value = false;
			m_activeMobileModuleSelectNum.Value = false;
			m_activeModuleNumSlider.Value = false;
			m_activeGamepadConfig = MallBuyTipGamepadConfigType.Gift;
		}
		ChangeBtnInfo();
		if (m_itemData.lockActive)
		{
			m_txtUnlockTips.Value = GetLockStatusText();
		}
		m_txtFirstName.Value = m_transGoodsCfg.goodsName.value;
		m_activeShopTag.Value = specialTips.Count > 0;
		if (specialTips.Count > 0)
		{
			shopTagModule.SetTagType(specialTips.get_Item(0), (specialTips.Count > 1) ? specialTips.get_Item(1) : null);
		}
		int num = (m_itemData.isNoneMallGoods ? m_noneMallgoodsConfig.goodsNum : mShopStore.GetGoodsFullStock(m_itemData.goodsId));
		string text = mShopStore.CheckFirstMonthSpLimit(m_itemData.curShopId, m_itemData.goodsId);
		if (text != string.Empty)
		{
			m_activeLimitNode.Value = true;
			m_txtLimitTips.Value = string.Format(text, m_itemData.stockNum, num);
		}
		else if (m_transGoodsCfg.refreshType == CUSTOM_TERM_REFRESH_TIME && m_itemData.resetTime > 0.0 && m_itemData.resetTime <= m_itemData.deadTime)
		{
			m_activeLimitNode.Value = true;
			TDWords data = TDWordsTable.GetData("ui_mallshop_buytimes");
			m_txtLimitTips.Value = string.Format(data.words.value, m_itemData.stockNum, num);
		}
		else if (!string.IsNullOrEmpty(m_transGoodsCfg.limitTxt.value))
		{
			string value = string.Format(m_transGoodsCfg.limitTxt.value, m_itemData.stockNum, num);
			m_activeLimitNode.Value = true;
			m_txtLimitTips.Value = value;
		}
		else
		{
			m_activeLimitNode.Value = false;
		}
	}

	private string GetLockStatusText()
	{
		if (m_itemData.isNoneMallGoods)
		{
			return GetNoMallLockStatusText();
		}
		return ((m_transGoodsCfg.unlockDesc.Count > 0) ? m_transGoodsCfg.unlockDesc.get_Item(0) : new LangString()).value;
	}

	public void ChangeBtnInfo()
	{
		int index = 2;
		if (m_itemData.soldOutMask)
		{
			index = 1;
		}
		else if (m_itemData.lockActive)
		{
			index = 0;
		}
		m_ctrlStatus.ChangeStatus(index);
		m_ctrlSoldOut.ChangeStatus(0);
		decimal mallOrNoneMallPrice = GetMallOrNoneMallPrice();
		if (mShopStore.CheckHeroMaxStar(m_itemType, m_itemId).isMax)
		{
			m_ctrlStatus.ChangeStatus(1);
			m_ctrlSoldOut.ChangeStatus(1);
		}
		if (mallOrNoneMallPrice == 0m)
		{
			m_ctrlSoldOut.ChangeStatus(2);
		}
	}

	public void ChangeEffectLevel()
	{
		int num = m_transGoodsCfg.rarity;
		if (m_itemType == 5 || m_itemType == 30)
		{
			num = 4;
		}
		m_activeQualityEft1.Value = num == 0;
		m_activeQualityEft2.Value = num == 1;
		m_activeQualityEft3.Value = num == 2;
		m_activeQualityEft4.Value = num == 3;
		m_activeQualityEft5.Value = num == 4;
	}

	private string GetNoMallLockStatusText()
	{
		TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(m_itemData.goodsId);
		TDShop data2 = TDBaseTable<TDShopTable, TDShop, int>.GetData(m_itemData.curShopId);
		bool flag = false;
		string result = string.Empty;
		ulong num = 0uL;
		int maxUnlockTime = GetMaxUnlockTime(data.timelimit, data2.timelimit);
		bool flag2 = WorldAdapter.CheckConditionIsComplete(data2.unlockCondition, isGroup: true);
		if (!flag2)
		{
			return GetRealUnlockDesc(data2, data);
		}
		if (AzurWorld.CommonTimeManager.TryGetStartTime(data2.timelimit, out var startTime) && (double)startTime > TimeUtility.NowServer)
		{
			return GetTimeUnlockTimeText(startTime);
		}
		ulong startTime3;
		if (!string.IsNullOrEmpty(data.commonCondition))
		{
			flag = WorldAdapter.CheckConditionIsComplete(data.commonCondition, isGroup: true);
			ulong startTime2;
			if (!flag)
			{
				result = GetRealUnlockDesc(data2, data);
			}
			else if (AzurWorld.CommonTimeManager.TryGetStartTime(maxUnlockTime, out startTime2) && (double)startTime2 > TimeUtility.NowServer)
			{
				num = startTime2;
				result = GetTimeUnlockTimeText(num);
			}
		}
		else if (!flag2)
		{
			result = GetRealUnlockDesc(data2, data);
		}
		else if (AzurWorld.CommonTimeManager.TryGetStartTime(maxUnlockTime, out startTime3) && (double)startTime3 > TimeUtility.NowServer)
		{
			num = startTime3;
			result = GetTimeUnlockTimeText(num);
		}
		if (flag && !flag2)
		{
			result = GetRealUnlockDesc(data2, data);
		}
		return result;
	}

	private string GetTimeUnlockTimeText(double endTime)
	{
		return StringTool.Format(TDWordsTable.GetValue("shop_ptgoods_unlock_timelimit"), TimeUtility.LeftCountdownShow(endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD));
	}

	private int GetMaxUnlockTime(int limitTime1, int limitTime2)
	{
		AzurWorld.CommonTimeManager.TryGetStartTime(limitTime1, out var startTime);
		AzurWorld.CommonTimeManager.TryGetStartTime(limitTime2, out var startTime2);
		if (startTime <= startTime2)
		{
			return limitTime2;
		}
		return limitTime1;
	}

	private string GetRealUnlockDesc(TDShop tdShop, TDGoods tdGoods)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(tdShop.unlockCondition))
		{
			if (!WorldAdapter.CheckConditionIsComplete(tdShop.unlockCondition, isGroup: true))
			{
				if (tdShop.unlockConditionDesc != null)
				{
					result = tdShop.unlockConditionDesc.value;
				}
			}
			else if (CheckUnlockDescValid(tdGoods.unlockDesc))
			{
				result = tdGoods.unlockDesc.get_Item(0).value;
			}
		}
		else if (CheckUnlockDescValid(tdGoods.unlockDesc))
		{
			result = tdGoods.unlockDesc.get_Item(0).value;
		}
		return result;
	}

	private bool CheckUnlockDescValid(List<LangString> unlockDesc)
	{
		if (unlockDesc != null && unlockDesc.Count > 0 && unlockDesc.get_Item(0).value != unlockDesc.get_Item(0).langKey.ToString())
		{
			return unlockDesc.get_Item(0).value != "-1";
		}
		return false;
	}

	private void InitCountDownInfo()
	{
		int index;
		if (m_itemData.deadTime <= 0.0)
		{
			m_nearTime = m_itemData.resetTime;
			index = 1;
		}
		else if (m_itemData.resetTime <= 0.0)
		{
			m_nearTime = m_itemData.deadTime;
			index = 0;
		}
		else
		{
			m_nearTime = math.min(m_itemData.deadTime, m_itemData.resetTime);
			index = ((m_itemData.deadTime > m_itemData.resetTime) ? 1 : 0);
		}
		m_ctrlTimeImg.ChangeStatus(index);
		if (m_nearTime > 0.0)
		{
			SetCountdownDisplay(show: true, GetCountdownText(m_nearTime));
			m_countdownTimerId = TimerMgr.instance.Repeat(OnCountdownTick, 1f);
			OnCountdownTick(0f);
		}
		else
		{
			m_activeLeftTime.Value = false;
		}
	}

	private void OnCountdownTick(float _)
	{
		double nowServer = TimeUtility.NowServer;
		if (m_nearTime <= nowServer)
		{
			StopCountdown();
			SetCountdownDisplay(show: false, string.Empty);
			if (m_ctrlTimeImg.CurSelected == 0)
			{
				OnClickClose();
			}
		}
		else
		{
			SetCountdownDisplay(show: true, GetCountdownText(m_nearTime));
		}
	}

	private static string GetCountdownText(double deadTime)
	{
		return TimeUtility.LeftCountdownShow(deadTime, TimeUtility.LeftCountdownShowType.MALL_WORD);
	}

	protected void SetCountdownDisplay(bool show, string text)
	{
		m_activeLeftTime.Value = show;
		m_txtLeftTime.Value = text ?? string.Empty;
	}

	public void StopCountdown()
	{
		if (m_countdownTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_countdownTimerId);
			m_countdownTimerId = -1;
		}
	}

	private int GetMaxNum()
	{
		if (m_isPurchase)
		{
			return 1;
		}
		int num = Math.Max(1, m_itemData.stockNum);
		decimal mallOrNoneMallPrice = GetMallOrNoneMallPrice();
		if (mallOrNoneMallPrice <= 0m)
		{
			return num;
		}
		int num2 = Mathf.FloorToInt((float)LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", m_currencyType, m_currencyId) / (float)mallOrNoneMallPrice);
		if (num2 < 1)
		{
			num2 = 1;
		}
		return Mathf.Min(num, num2);
	}

	private decimal GetMallOrNoneMallPrice()
	{
		if (m_itemData.isNoneMallGoods)
		{
			return GetNoneMallPrice();
		}
		return GetPrice();
	}

	private decimal GetPrice()
	{
		return mShopStore.GetGoodsRealPrice(m_itemData.goodsId);
	}

	private void OnBtnBuyCallBack()
	{
		double nowServer = TimeUtility.NowServer;
		if (nowServer < m_lastClickTime)
		{
			return;
		}
		m_lastClickTime = nowServer + 3.0;
		if (!mShopStore.CheckGoodsBuyStatusAndTip(m_itemData.curShopId, m_itemData.goodsId) || !mShopStore.IsShopStillOnline(m_itemData.curShopId))
		{
			return;
		}
		if (m_isPurchase && m_itemData.payByCash)
		{
			mShopStore.RechargeClickStaticPoint(m_itemData.goodsId);
			mShopStore.BuyPurchaseGoods(m_itemData.curShopId, m_itemData.goodsId, 1, () =>
			{
				OnClickClose();
			});
			return;
		}
		decimal consumeNum = (decimal)m_curBuyNum * GetPrice();
		if (m_currencyType == 10 && (m_currencyId == 1 || m_currencyId == 901 || m_currencyId == 902))
		{
			if (!ChargeUtil.CheckPaidDiamondNoDebt() || ((m_currencyId == 901 || m_currencyId == 902) && !mShopStore.IsEnoughTiedDiamond((int)consumeNum, () =>
			{
				OnClickClose();
			})))
			{
				return;
			}
		}
		else if (!mShopStore.CheckGoodsBuyCurrencyStatusAndTip((int)consumeNum, m_currencyType, m_currencyId))
		{
			return;
		}
		Action nonePayBuyFunc = () =>
		{
			mShopStore.ShopBuyGoodsRequest(m_itemData.curShopId, m_itemData.goodsId, m_curBuyNum, () =>
			{
				OnClickClose();
			});
		};
		Action action = () =>
		{
			if (m_isPurchase)
			{
				mShopStore.ReqPayPurchaseGoodsByDiamond(m_itemData.curShopId, m_itemData.goodsId, 1, () =>
				{
					OnClickClose();
				});
			}
			else if (m_currencyType == 10 && m_currencyId == 1)
			{
				ChargeUtil.CommonDiamondExchangeCheck((int)consumeNum, (bool isFreeDiamondOnly) =>
				{
					if (isFreeDiamondOnly)
					{
						nonePayBuyFunc();
					}
					else
					{
						mShopStore.ChangePayToFreeDiamond((int)consumeNum, () =>
						{
							nonePayBuyFunc();
						});
					}
				});
			}
			else
			{
				nonePayBuyFunc();
			}
		};
		var (flag, arg) = mShopStore.CheckHeroMaxStar(m_itemType, m_itemId);
		if (flag)
		{
			GameUtil.ShowCommonTip(new PageCommonTipParams
			{
				txtContent = string.Format(TDWordsTable.GetValue("notice_pageSpecialShopBuyTip_01"), arg),
				confirmCallback = action
			});
		}
		else
		{
			action();
		}
	}

	public override void Destroy()
	{
		base.Destroy();
		StopCountdown();
	}

	private void InitNoneMallFromData()
	{
		m_isPurchase = false;
		m_noneMallgoodsConfig = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(m_itemData.goodsId);
		m_transGoodsCfg.item = m_noneMallgoodsConfig.item;
		m_transGoodsCfg.desc = m_noneMallgoodsConfig.desc;
		m_transGoodsCfg.specialPrice = m_noneMallgoodsConfig.specialPrice;
		m_transGoodsCfg.unlockDesc = m_noneMallgoodsConfig.unlockDesc ?? new List<LangString>();
		m_transGoodsCfg.goodsName = m_noneMallgoodsConfig.goodsName;
		m_transGoodsCfg.limitTxt = m_noneMallgoodsConfig.limitTxt;
		m_transGoodsCfg.specialTips = m_noneMallgoodsConfig.specialTips;
		m_transGoodsCfg.costId = m_noneMallgoodsConfig.costId;
		m_transGoodsCfg.icon = ((m_noneMallgoodsConfig.icon.Length != 0) ? m_noneMallgoodsConfig.icon[0] : null);
		m_transGoodsCfg.rarity = m_noneMallgoodsConfig.rarity;
		m_transGoodsCfg.refreshType = m_noneMallgoodsConfig.refreshType;
		List<RewardData> list = new List<RewardData>();
		list = DataUtil.ParseRewardConfig(m_transGoodsCfg.item);
		(int, int) firstPairFromRewardStr = RewardUtil.GetFirstPairFromRewardStr(m_transGoodsCfg.item);
		m_itemType = firstPairFromRewardStr.Item1;
		m_itemId = firstPairFromRewardStr.Item2;
		List<List<int>> costId = m_transGoodsCfg.costId;
		m_costIdValid = costId != null && costId.Count > 0;
		m_currencyType = ((m_transGoodsCfg.costId != null && m_costIdValid) ? m_transGoodsCfg.costId.get_Item(0).get_Item(0) : 0);
		m_currencyId = ((m_transGoodsCfg.costId != null && m_costIdValid) ? m_transGoodsCfg.costId.get_Item(0).get_Item(1) : 0);
		if (list != null && list.Count > 1)
		{
			InitGiftInfo(list);
			m_transGoodsCfg.giftType = 2;
		}
		else
		{
			InitItemInfo(list);
			m_transGoodsCfg.giftType = 1;
		}
		InitCommonInfo();
	}

	private int GetNoneMallPrice()
	{
		List<List<int>> costId = m_transGoodsCfg.costId;
		if (costId == null || costId.Count <= 0)
		{
			return 0;
		}
		return m_transGoodsCfg.costId.get_Item(0).get_Item(2);
	}

	private void OnNoneMallBtnBuyCallBack()
	{
		double nowServer = TimeUtility.NowServer;
		if (nowServer < m_lastClickTime)
		{
			return;
		}
		m_lastClickTime = nowServer + 3.0;
		ShopStore shopStore = StoreManager.GetStore<ShopStore>();
		if (!shopStore.CheckShopItemBuyStatusAndTip(m_itemData.curShopId, m_itemData.goodsId) || !shopStore.IsShopStillOnline(m_itemData.curShopId))
		{
			return;
		}
		int consumeNum = m_curBuyNum * GetNoneMallPrice();
		if (m_currencyType == 10 && (m_currencyId == 1 || m_currencyId == 901 || m_currencyId == 902))
		{
			if (!ChargeUtil.CheckPaidDiamondNoDebt() || ((m_currencyId == 901 || m_currencyId == 902) && !shopStore.IsEnoughTiedDiamond(consumeNum)))
			{
				return;
			}
		}
		else if (!shopStore.CheckGoodsBuyCurrencyStatusAndTip(consumeNum, m_currencyType, m_currencyId))
		{
			return;
		}
		Action buyFunc = () =>
		{
			int shopEndTime = (int)shopStore.GetShopEndTime(m_itemData.curShopId);
			shopStore.ReqBuyNoneMallShopItem(m_itemData.curShopId, m_itemData.goodsId, m_itemData.slotId, m_curBuyNum, shopEndTime, () =>
			{
				OnClickClose();
			});
		};
		var (flag, arg) = shopStore.CheckHeroMaxStar(m_itemType, m_itemId);
		if (flag)
		{
			GameUtil.ShowCommonTip(new PageCommonTipParams
			{
				txtContent = string.Format(TDWordsTable.GetValue("notice_pageSpecialShopBuyTip_01"), arg),
				confirmCallback = buyFunc
			});
		}
		else if (m_currencyType == 10 && m_currencyId == 1)
		{
			ChargeUtil.CommonDiamondExchangeCheck(consumeNum, (bool isFreeDiamondOnly) =>
			{
				if (isFreeDiamondOnly)
				{
					buyFunc();
				}
				else
				{
					shopStore.ChangePayToFreeDiamond(consumeNum, () =>
					{
						buyFunc();
					});
				}
			});
		}
		else
		{
			buyFunc();
		}
	}

	protected void BindPetInfoComponent()
	{
		m_activePetInfo = new GameObjectBinderWrapBool("active_petInfo", bind);
		m_modulePetSimpleTags = new UIBindingBinderWrap<ModulePetNewSimpleTags>("modulePetNewSimpleTags", bind, this);
		m_modulePetPixelIcon = new UIBindingBinderWrap<ModulePetPixelIcon>("modulePetPixelIcon", bind, this);
		m_txtPetHeight = new LTextMeshProUGUIBinderWrap<string>("txt_petHeight", bind);
		m_txtPetRace = new LTextMeshProUGUIBinderWrap<string>("txt_petRace", bind);
		m_txtPetStage = new LTextMeshProUGUIBinderWrap<string>("txt_petStage", bind);
		m_txtPetDesc = new LTextMeshProUGUIBinderWrap<string>("txt_petDesc", bind);
		m_activePetCrown = new GameObjectBinderWrapBool("active_petCrown", bind);
		m_imgPetCrown = new LImageBinderWrap<string>("img_petCrown", bind);
		m_activeBigPetCrown = new GameObjectBinderWrapBool("active_bigPetCrown", bind);
		m_imgBigPetCrown = new LImageBinderWrap<string>("img_bigPetCrown", bind);
	}

	private void InitPetInfo()
	{
		m_activeItem.Value = false;
		m_activePetInfo.Value = true;
		m_activeTxtNum.Value = false;
		int num = m_itemId;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		if (m_itemType == 30)
		{
			num = TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(m_itemId).petId;
			(num2, num3, num4) = TDPetCustomizedTable.ResolvePetCustomizedVariant(m_itemId);
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(num);
		if (data.rowOffset != 0)
		{
			ModulePetPixelIcon value = m_modulePetPixelIcon.Value;
			if (value != null)
			{
				value.scriptObject.DoAction("setConfigId", num, true, num2, num3 > 0, num4 > 0, LuaCallMode.Self);
			}
			SetPetCrown(num);
			SetPetBasicInfo(num, data, num2, num3, num4);
			SetPetSimpleTags(num);
		}
	}

	private void SetPetSimpleTags(int petConfigId)
	{
		ModulePetNewSimpleTags value = m_modulePetSimpleTags.Value;
		if (value != null)
		{
			value.scriptObject.DoAction<int, bool, object, bool, bool>("setConfigId", m_itemId, t2: true, null, t4: true, t5: true);
			value.scriptObject.DoAction("setPetSizeTag", petConfigId);
		}
	}

	private void SetPetCrown(int petConfigId)
	{
		if (m_itemType != 30)
		{
			m_activePetCrown.Value = false;
			return;
		}
		int bodyType = TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId).bodyType;
		string value = LuaShitManager.L_PetStore.DoFunc<int, string>("getPetCustomizedCrownPixelIcon", m_itemId);
		m_activePetCrown.Value = false;
		m_activeBigPetCrown.Value = false;
		if (!string.IsNullOrEmpty(value))
		{
			if (bodyType > 2)
			{
				m_activePetCrown.Value = false;
				m_activeBigPetCrown.Value = true;
				m_imgBigPetCrown.Value = value;
			}
			else
			{
				m_activeBigPetCrown.Value = false;
				m_activePetCrown.Value = true;
				m_imgPetCrown.Value = value;
			}
		}
	}

	private void SetPetBasicInfo(int petConfigId, TDPet petCfg, int isSpecial, int isStarColor, int isFlash)
	{
		if (isSpecial > 0)
		{
			if (petCfg.GetPetNameSp(isSpecial - 1) != null)
			{
				m_txtFirstName.Value = petCfg.GetPetNameSp(isSpecial - 1).ToString();
			}
			else
			{
				m_txtFirstName.Value = "";
				MJLog.LogError("ModuleMallBuyTip isSpecial = {0} nameSp is null", isSpecial);
			}
		}
		else if (isStarColor > 0)
		{
			m_txtFirstName.Value = petCfg.GetPetNameColorful().ToString();
		}
		else
		{
			m_txtFirstName.Value = petCfg.name.ToString();
		}
		TDPetHomeTalent data = TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetData(petConfigId);
		if (data.rowOffset != 0)
		{
			TDBaseTable<TDPetHomeSizeTable, TDPetHomeSize, int>.GetData(data.sizeType);
		}
		float num = (float)petCfg.size / 10000f;
		m_txtPetHeight.Value = ((num == Mathf.Floor(num)) ? $"{(int)num}cm" : $"{num:F1}cm");
		List<int> race = petCfg.race;
		if (race != null && race.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < race.Count; i++)
			{
				TDPetRace data2 = TDBaseTable<TDPetRaceTable, TDPetRace, int>.GetData(race.get_Item(i));
				if (i > 0)
				{
					stringBuilder.Append("·");
				}
				stringBuilder.Append(data2.raceType.value);
			}
			m_txtPetRace.Value = stringBuilder.ToString();
		}
		m_txtPetStage.Value = TDWordsTable.GetValue($"ui_pet_stage{petCfg.petStage}");
		m_txtPetDesc.Value = petCfg.desc.value;
	}
}
