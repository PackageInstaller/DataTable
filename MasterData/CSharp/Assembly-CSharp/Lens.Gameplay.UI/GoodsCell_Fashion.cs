using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class GoodsCell_Fashion : GoodsCellBase
{
	public int m_shopId;

	public bool m_isSold;

	private const string FASHION_PIC_ICON = "itemIcon";

	private const string TAG_BINDING = "shopTag";

	private const string ROOT_ACTIVE = "active_root";

	private const string EMPTY_ACTIVE = "active_empty";

	private const string NEWTAG_ACTIVE = "active_newTag";

	private const string TXT_ITEMPRICE = "txt_itemPrice";

	private const string ITEMPRICE_ACTIVE = "active_itemPrice";

	private const string LINE_ACTIVE = "active_line";

	private const string IMG_ITEM = "img_item";

	private const string TXT_HERO_NAME = "txt_heroName";

	private const string LOCK_BG_ACTIVE = "active_lockBg";

	private const string COLOR_BG = "color_bg";

	private const string TXT_UNLOCK = "txt_unLock";

	private const string ACTIVE_CELL_SHOP_TAG = "active_cellShopTag";

	private LImageBinderWrap<string> m_fashionPicIcon;

	private UIBindingBinderWrap<ShopTagItem> m_shopTag;

	private GameObjectBinderWrapBool m_rootActive;

	private GameObjectBinderWrapBool m_emptyActive;

	private GameObjectBinderWrapBool m_newTagActive;

	private LRichTextBinderWrap<string> m_txtItemPrice;

	private GameObjectBinderWrapBool m_itemPriceActive;

	private GameObjectBinderWrapBool m_lineActive;

	private LImageBinderWrap<string> m_imgItem;

	private LTextMeshProUGUIBinderWrap<string> m_txtHeroName;

	private GameObjectBinderWrapBool m_lockBg;

	private LImageBinderWrapColor m_colorBg;

	private LRichTextBinderWrap<string> m_txtUnlock;

	private GameObjectBinderWrapBool m_activeCellShopTag;

	private ShopTagItem shopTagModule;

	protected TDMallPayGoods m_data;

	private double m_deadTime;

	private int m_countdownTimerId = -1;

	public int m_goodsId { get; private set; }

	private ShopStore mShopStore => StoreManager.GetStore<ShopStore>();

	public override void Created()
	{
		shopTagModule = m_shopTag.Value;
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_fashionPicIcon = new LImageBinderWrap<string>("itemIcon", bind);
		m_shopTag = new UIBindingBinderWrap<ShopTagItem>("shopTag", bind, this);
		m_rootActive = new GameObjectBinderWrapBool("active_root", bind);
		m_emptyActive = new GameObjectBinderWrapBool("active_empty", bind);
		m_newTagActive = new GameObjectBinderWrapBool("active_newTag", bind);
		m_txtItemPrice = new LRichTextBinderWrap<string>("txt_itemPrice", bind);
		m_itemPriceActive = new GameObjectBinderWrapBool("active_itemPrice", bind);
		m_lineActive = new GameObjectBinderWrapBool("active_line", bind);
		m_imgItem = new LImageBinderWrap<string>("img_item", bind);
		m_txtHeroName = new LTextMeshProUGUIBinderWrap<string>("txt_heroName", bind);
		m_lockBg = new GameObjectBinderWrapBool("active_lockBg", bind);
		m_colorBg = new LImageBinderWrapColor("color_bg", bind);
		m_txtUnlock = new LRichTextBinderWrap<string>("txt_unLock", bind);
		m_activeCellShopTag = new GameObjectBinderWrapBool("active_cellShopTag", bind);
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc("refreshAttr", OnEnvetRefreshCurrency);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.GetMallSDKInfo, OnGetMallSDKInfo);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.ScMallReddotSet, OnEventMallReddotSet);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc("refreshAttr", OnEnvetRefreshCurrency);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.GetMallSDKInfo, OnGetMallSDKInfo);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.ScMallReddotSet, OnEventMallReddotSet);
		m_shopTag.Dispose();
		StopCountdown();
	}

	private void OnEventMallReddotSet(EShopEvent id, VarList args)
	{
		if (bind != null && m_newTagActive.Value && !mShopStore.GetReddotStatus(m_goodsId))
		{
			m_newTagActive.Value = false;
		}
	}

	private void OnEnvetRefreshCurrency()
	{
		ItemManager.ItemConfigData itemConfigData = AzurWorld.ItemMgr?.getCurrencyItem(901);
		long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(901);
		if (itemConfigData != null)
		{
			m_imgItem.Value = itemConfigData.icon;
			string value = m_data.costPurchaseDiamondNum.ToString();
			if (m_data.costPurchaseDiamondNum > currencyNum)
			{
				value = $"<color=#FF5E63>{m_data.costPurchaseDiamondNum}</color>";
			}
			m_txtItemPrice.Value = value;
		}
	}

	public void SetData(int goodsPurchaseId, int shopId)
	{
		m_goodsId = goodsPurchaseId;
		m_shopId = shopId;
		m_rootActive.Value = goodsPurchaseId != -1;
		m_emptyActive.Value = goodsPurchaseId == -1;
		m_activeCellShopTag.Value = false;
		if (goodsPurchaseId != -1)
		{
			m_data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsPurchaseId, showErrorTips: false);
			m_isSold = !mShopStore.GetGoodsHaveAnyStockNum(m_shopId, m_goodsId);
			int goodsId = ((m_data.originalPriceGoodsId > 0) ? m_data.originalPriceGoodsId : m_goodsId);
			m_deadTime = mShopStore.GetGoodsEndtime(goodsId);
			RefreshDisplayStatus();
			RefreshInfo();
			SetPetTag();
			SetHeroName();
			SetWideStatus();
		}
	}

	public void RefreshDisplayStatus()
	{
		string name = m_data.goodsName?.value ?? string.Empty;
		string goodsDisplayPrice = mShopStore.GetGoodsDisplayPrice(m_goodsId);
		bool flag = !m_isSold && m_deadTime > 0.0;
		string refreshTime = (flag ? GetCountdownText(m_deadTime) : string.Empty);
		bool showSpecialPrice = false;
		string empty = string.Empty;
		bool goodsUnLock = mShopStore.GetGoodsUnLock(m_shopId, m_goodsId);
		m_lockBg.Value = m_isSold || !goodsUnLock;
		if (!goodsUnLock)
		{
			string goodsUnLockWords = mShopStore.GetGoodsUnLockWords(m_goodsId);
			if (!string.IsNullOrEmpty(goodsUnLockWords))
			{
				m_txtUnlock.Value = goodsUnLockWords;
			}
		}
		SetDisplay(string.Empty, name, goodsDisplayPrice, null, flag, refreshTime, m_isSold, !m_isSold && !goodsUnLock, null, heroStarMask: false, currencyActive: true, showSpecialPrice, empty);
		if (!m_isSold && m_deadTime > 0.0 && m_deadTime >= TimeUtility.NowServer)
		{
			StartCountdown();
		}
	}

	public void RefreshInfo()
	{
		string illustrationPic = GetIllustrationPic(m_data);
		if (!string.IsNullOrEmpty(illustrationPic))
		{
			m_fashionPicIcon.Value = illustrationPic;
		}
		m_colorBg.Value = mShopStore.GetFashionQualityColor(m_data.item);
		if (m_data.originalPriceGoodsId > 0)
		{
			ulong goodsEndtime = mShopStore.GetGoodsEndtime(m_goodsId);
			if (goodsEndtime == 0L)
			{
				shopTagModule.SetTagType(m_data.specialTips.get_Item(0), (m_data.specialTips.Count > 1) ? m_data.specialTips.get_Item(1) : null);
			}
			else
			{
				shopTagModule.SetTagType(m_data.specialTips.get_Item(0), (m_data.specialTips.Count > 1) ? m_data.specialTips.get_Item(1) : null, TimeUtility.LeftCountdownShow(goodsEndtime, TimeUtility.LeftCountdownShowType.LEFT_DAYS_CEIL));
			}
			if (!m_isSold)
			{
				m_activeCellShopTag.Value = true;
			}
		}
		else if (m_data.specialTips.Count > 0)
		{
			shopTagModule.SetTagType(m_data.specialTips.get_Item(0), (m_data.specialTips.Count > 1) ? m_data.specialTips.get_Item(1) : null);
			if (!m_isSold)
			{
				m_activeCellShopTag.Value = true;
			}
		}
		bool goodsUnLock = mShopStore.GetGoodsUnLock(m_shopId, m_goodsId);
		m_newTagActive.Value = ((m_data.redDots > 0) & goodsUnLock) && !m_isSold && mShopStore.GetReddotStatus(m_goodsId);
		if (m_data.redDots > 0 && m_isSold)
		{
			mShopStore.TryCleanReddotByClick(m_goodsId);
		}
		m_itemPriceActive.Value = m_data.costPurchaseDiamondNum > 0;
		m_lineActive.Value = m_data.costPurchaseDiamondNum > 0;
		OnEnvetRefreshCurrency();
	}

	protected virtual string GetIllustrationPic(TDMallPayGoods data)
	{
		if (data.illustrationPic == null || data.illustrationPic.Count <= 0 || data.illustrationPic.get_Item(0).Count <= 0)
		{
			return string.Empty;
		}
		return data.illustrationPic.get_Item(0).get_Item(0);
	}

	public void SetHeroName()
	{
		SetHeroNameText(GetHeroNameText());
	}

	protected void SetHeroNameText(string value)
	{
		m_txtHeroName.Value = value;
	}

	protected virtual string GetHeroNameText()
	{
		if (m_data.item == null)
		{
			return string.Empty;
		}
		foreach (RewardData rewardData in RewardUtil.GetRewardDataList(m_data.item))
		{
			if (rewardData.itemType == 39)
			{
				return TDBaseTable<TDHeroTable, TDHero, int>.GetData(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(rewardData.itemId).hero).name.value;
			}
		}
		return string.Empty;
	}

	protected virtual void SetWideStatus()
	{
	}

	public virtual void SetPetTag()
	{
	}

	protected override void OnItemClicked()
	{
		mShopStore.OpenFashionBuyPreviewPage(m_goodsId);
		mShopStore.ClickMallGiftStaticPoint(m_goodsId);
		SetLocalKey();
	}

	protected void SetLocalKey()
	{
		if (m_newTagActive.Value)
		{
			m_newTagActive.Value = false;
			mShopStore.TryCleanReddotByClick(m_goodsId);
		}
	}

	protected override void BuyGoodsSuccess(int shopId, int goodsId)
	{
		if (shopId == m_shopId && m_goodsId == goodsId)
		{
			m_isSold = true;
			SetDisplayState(m_isSold);
			StopCountdown();
			SetCountdownDisplay(show: false, string.Empty);
			m_activeCellShopTag.Value = false;
		}
	}

	private void StopCountdown()
	{
		if (m_countdownTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_countdownTimerId);
			m_countdownTimerId = -1;
		}
	}

	private void StartCountdown()
	{
		if (m_countdownTimerId < 0)
		{
			m_countdownTimerId = TimerMgr.instance.Repeat(OnCountdownTick, 1f);
		}
	}

	private void OnCountdownTick(float _)
	{
		if (m_deadTime <= 0.0)
		{
			StopCountdown();
			return;
		}
		double nowServer = TimeUtility.NowServer;
		if (m_deadTime <= nowServer || m_isSold)
		{
			StopCountdown();
			SetCountdownDisplay(show: false, string.Empty);
		}
		else
		{
			SetCountdownDisplay(show: true, GetCountdownText(m_deadTime));
		}
	}

	private static string GetCountdownText(double deadTime)
	{
		return TimeUtility.LeftCountdownShow(deadTime, TimeUtility.LeftCountdownShowType.MALL_WORD);
	}

	public void OnGetMallSDKInfo(EShopEvent id, VarList args)
	{
		int num = args.GetInt(0);
		if (m_goodsId == num)
		{
			string goodsDisplayPrice = mShopStore.GetGoodsDisplayPrice(m_goodsId);
			RefreshCostDisplayFromPurchaseSDK(goodsDisplayPrice);
		}
	}
}
