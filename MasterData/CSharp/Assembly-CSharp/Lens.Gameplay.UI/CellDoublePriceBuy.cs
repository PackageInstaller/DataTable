using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using MJUnionSDK;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellDoublePriceBuy : UIModule
{
	protected const string ACTIVE_TIME = "active_time";

	protected const string TXT_COUNT_DOWN = "txt_countDown";

	protected const string ONCLICK_PRICE_CHANGE = "onclick_PriceChange";

	protected const string TXT_PRICE = "txt_price";

	protected const string TXT_LINE_PRICE = "txt_linePrice";

	protected const string TXT_CURRENCY = "txt_currency";

	protected const string TXT_DIAMOND = "txt_diamond";

	protected const string COLOR_DIAMOND = "status_color_diamond";

	protected const string COLOR_CURRENCY = "status_color_currency";

	protected const string ACTIVE_PRICE_CHANGE = "active_priceChange";

	protected const string ACTIVE_LINE_PRICE = "active_linePrice";

	protected const string ONCLICK_BUY = "onclick_buy";

	protected const string STATUS_LEFT = "status_left";

	protected const string STATUS_RIGHT = "status_right";

	protected const string IMG_ICON = "img_icon";

	protected const string IMG_ICON_BUY = "img_iconBuy";

	protected const string ACTIVE_ICON_BUY = "active_iconBuy";

	protected const string ACTIVE_CELL_SHOP_TAG = "active_cellShopTag";

	protected const string SHOP_TAG = "shopTag";

	protected const string ACTIVE_PRICE = "active_price";

	protected const string ACTIVE_SOLD = "active_sold";

	protected GameObjectBinderWrapBool m_activeTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCountDown;

	protected LButtonBinderWrap<UnityAction> m_onclickPriceChange;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPrice;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLinePrice;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurrency;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDiamond;

	protected LTextMeshProUGUIBinderWrap<string> m_colorDiamond;

	protected LTextMeshProUGUIBinderWrap<string> m_colorCurrency;

	protected GameObjectBinderWrapBool m_activePriceChange;

	protected GameObjectBinderWrapBool m_activeLinePrice;

	protected LButtonBinderWrap<UnityAction> m_onclickBuy;

	protected GameObjectBinderWrapBool m_statusLeft;

	protected GameObjectBinderWrapBool m_statusRight;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LImageBinderWrap<string> m_imgIconBuy;

	protected GameObjectBinderWrapBool m_activeIconBuy;

	protected GameObjectBinderWrapBool m_activeCellShopTag;

	protected UIBindingBinderWrap<ShopTagItem> m_shopTag;

	protected GameObjectBinderWrapBool m_activePrice;

	protected GameObjectBinderWrapBool m_activeSold;

	protected const string CTRL_PRICE_CHANGE = "ctrl_priceChange";

	protected LStatusCtrl m_ctrlPriceChange;

	private int m_goodsId = -1;

	private TDMallPayGoods m_goodsCfg;

	private MJSDKProductInfo m_productInfo;

	private int m_countdownTimerId = -1;

	private double m_deadTime;

	private double m_refreshTime;

	private int m_refreshCountdownTimerId = -1;

	private Action m_buyClickCallback;

	private ShopTagItem m_shopTagModule;

	private ShopStore m_ShopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_ctrlPriceChange = bind.GetComponent<LStatusCtrl>("ctrl_priceChange");
		m_activeTime = new GameObjectBinderWrapBool("active_time", bind);
		m_txtCountDown = new LTextMeshProUGUIBinderWrap<string>("txt_countDown", bind);
		m_onclickPriceChange = new LButtonBinderWrap<UnityAction>("onclick_PriceChange", bind);
		m_txtPrice = new LTextMeshProUGUIBinderWrap<string>("txt_price", bind);
		m_txtLinePrice = new LTextMeshProUGUIBinderWrap<string>("txt_linePrice", bind);
		m_txtCurrency = new LTextMeshProUGUIBinderWrap<string>("txt_currency", bind);
		m_txtDiamond = new LTextMeshProUGUIBinderWrap<string>("txt_diamond", bind);
		m_colorDiamond = new LTextMeshProUGUIBinderWrap<string>("status_color_currency", bind);
		m_colorCurrency = new LTextMeshProUGUIBinderWrap<string>("status_color_diamond", bind);
		m_activePriceChange = new GameObjectBinderWrapBool("active_priceChange", bind);
		m_activeLinePrice = new GameObjectBinderWrapBool("active_linePrice", bind);
		m_onclickBuy = new LButtonBinderWrap<UnityAction>("onclick_buy", bind);
		m_statusLeft = new GameObjectBinderWrapBool("status_left", bind);
		m_statusRight = new GameObjectBinderWrapBool("status_right", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_imgIconBuy = new LImageBinderWrap<string>("img_iconBuy", bind);
		m_activeIconBuy = new GameObjectBinderWrapBool("active_iconBuy", bind);
		m_activeCellShopTag = new GameObjectBinderWrapBool("active_cellShopTag", bind);
		m_shopTag = new UIBindingBinderWrap<ShopTagItem>("shopTag", bind, this);
		m_activePrice = new GameObjectBinderWrapBool("active_price", bind);
		m_activeSold = new GameObjectBinderWrapBool("active_sold", bind);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyPurchaseGoods, OnBuyGoods);
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc("refreshAttr", OnEnvetRefreshCurrency);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_shopTag.Dispose();
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyPurchaseGoods, OnBuyGoods);
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc("refreshAttr", OnEnvetRefreshCurrency);
	}

	public override void Created()
	{
		m_shopTagModule = m_shopTag.Value;
		m_onclickPriceChange.Add = OnClickPriceChange;
		m_onclickBuy.Add = OnClickBuy;
		if (m_ctrlPriceChange != null)
		{
			m_ctrlPriceChange.Bind(bind);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_buyClickCallback = null;
		StopCountdown();
		StopRefreshCountdown();
	}

	private void OnEnvetRefreshCurrency()
	{
		ChangeTextColor();
	}

	protected void OnBuyGoods(EShopEvent id, VarList args)
	{
		if (args.GetInt(1) == m_goodsId)
		{
			m_activePrice.Value = false;
			m_activeSold.Value = true;
		}
	}

	public void SetData(int goodsId, Action buyCallback = null)
	{
		if (buyCallback != null)
		{
			m_buyClickCallback = (Action)Delegate.Combine(m_buyClickCallback, buyCallback);
		}
		m_goodsId = goodsId;
		m_goodsCfg = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId);
		m_productInfo = m_ShopStore.GetGoodsSDKProductInfo(m_goodsId);
		InitInfo();
	}

	public void InitInfo()
	{
		RefreshSoldStatus();
		InitStatus();
		InitDescData();
		RefreshPriceStatus();
	}

	public void InitDescData()
	{
		int goodsId = ((m_goodsCfg.originalPriceGoodsId > 0) ? m_goodsCfg.originalPriceGoodsId : m_goodsId);
		m_deadTime = m_ShopStore.GetGoodsEndtime(goodsId);
		if (m_deadTime > 0.0 && m_deadTime > TimeUtility.NowServer)
		{
			SetCountdownDisplay(show: true, GetCountdownText(m_deadTime));
			StartCountdown();
		}
		else
		{
			SetCountdownDisplay(show: false, string.Empty);
		}
		m_refreshTime = m_ShopStore.GetGoodsEndtime(m_goodsId);
		if (m_refreshTime > 0.0 && m_refreshTime > TimeUtility.NowServer && ((m_refreshTime < m_deadTime && m_deadTime > 0.0) || m_deadTime <= 0.0))
		{
			m_refreshCountdownTimerId = TimerMgr.instance.Repeat(OnRefreshCountdownTick, 1f);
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
		if (m_deadTime <= nowServer)
		{
			StopCountdown();
			SetCountdownDisplay(show: false, string.Empty);
			Emit(EEvent.GoodsUpdate, m_goodsId);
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

	protected void SetCountdownDisplay(bool show, string text)
	{
		m_activeTime.Value = show;
		m_txtCountDown.Value = text;
	}

	private void OnRefreshCountdownTick(float _)
	{
		if (m_refreshTime <= 0.0)
		{
			StopRefreshCountdown();
			return;
		}
		double nowServer = TimeUtility.NowServer;
		if (m_refreshTime <= nowServer)
		{
			Emit(EEvent.DiscountGoodsToOriginalGoods, m_goodsId);
			StopRefreshCountdown();
		}
	}

	private void StopRefreshCountdown()
	{
		if (m_refreshCountdownTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_refreshCountdownTimerId);
			m_refreshCountdownTimerId = -1;
		}
	}

	public void InitStatus()
	{
		m_activePriceChange.Value = m_goodsCfg.costPurchaseDiamondNum > 0;
		m_txtCurrency.Value = m_ShopStore.GetGoodsDisplayPrice(m_goodsId);
		m_activeLinePrice.Value = m_goodsCfg.specialPrice > 0;
		m_txtDiamond.Value = m_goodsCfg.costPurchaseDiamondNum.ToString();
		string diamondIconPath = GetDiamondIconPath();
		if (m_goodsCfg.costPurchaseDiamondNum > 0 && !string.IsNullOrEmpty(diamondIconPath))
		{
			m_imgIcon.Value = diamondIconPath;
			m_imgIconBuy.Value = diamondIconPath;
		}
		else
		{
			m_imgIcon.Value = string.Empty;
			m_imgIconBuy.Value = string.Empty;
		}
		RefreshShopTagStatus();
	}

	public void RefreshSoldStatus()
	{
		int shopIdByGoodsId = TDMallShopTable.GetShopIdByGoodsId(m_goodsId);
		bool goodsHaveAnyStockNum = m_ShopStore.GetGoodsHaveAnyStockNum(shopIdByGoodsId, m_goodsId);
		m_activePrice.Value = goodsHaveAnyStockNum;
		m_activeSold.Value = !goodsHaveAnyStockNum;
	}

	private void RefreshShopTagStatus()
	{
		List<string> specialTips = m_goodsCfg.specialTips;
		if (specialTips != null && specialTips.Count > 0)
		{
			m_activeCellShopTag.Value = true;
			if (m_goodsCfg.originalPriceGoodsId > 0)
			{
				ulong goodsEndtime = m_ShopStore.GetGoodsEndtime(m_goodsId);
				if (goodsEndtime == 0L)
				{
					m_shopTagModule.SetTagType(specialTips.get_Item(0), (specialTips.Count > 1) ? specialTips.get_Item(1) : null);
				}
				else
				{
					m_shopTagModule.SetTagType(specialTips.get_Item(0), (specialTips.Count > 1) ? specialTips.get_Item(1) : null, TimeUtility.LeftCountdownShow(goodsEndtime, TimeUtility.LeftCountdownShowType.LEFT_DAYS_CEIL));
				}
			}
			else
			{
				m_shopTagModule.SetTagType(specialTips.get_Item(0), (specialTips.Count > 1) ? specialTips.get_Item(1) : null);
			}
		}
		else
		{
			m_activeCellShopTag.Value = false;
		}
	}

	public void OnClickPriceChange()
	{
		m_ctrlPriceChange.ChangeStatus((m_ctrlPriceChange.CurSelected == 0) ? 1 : 0);
		RefreshPriceStatus();
	}

	public void RefreshPriceStatus()
	{
		if (m_ctrlPriceChange.CurSelected == 0)
		{
			m_txtPrice.Value = m_txtCurrency.Value;
			string linePriceByGoodsId = m_ShopStore.GetLinePriceByGoodsId(m_goodsId);
			m_txtLinePrice.Value = ((linePriceByGoodsId == "0") ? "" : linePriceByGoodsId);
			m_activeIconBuy.Value = false;
		}
		else
		{
			m_txtPrice.Value = m_txtDiamond.Value;
			ChangeTextColor();
			m_txtLinePrice.Value = ((m_goodsCfg.costDiamondOriginal == 0) ? "" : m_goodsCfg.costDiamondOriginal.ToString());
			m_activeIconBuy.Value = true;
		}
	}

	public void ChangeTextColor()
	{
		if (m_ctrlPriceChange.CurSelected != 0)
		{
			if (AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(901) < m_goodsCfg.costPurchaseDiamondNum)
			{
				m_txtPrice.Value = "<color=#FF5E63>" + m_txtDiamond.Value + "</color>";
			}
			else
			{
				m_txtPrice.Value = "<color=#6B562C>" + m_txtDiamond.Value + "</color>";
			}
		}
	}

	private static string GetDiamondIconPath()
	{
		return (AzurWorld.ItemMgr?.getCurrencyItem(901))?.icon ?? string.Empty;
	}

	public void OnClickBuy()
	{
		if (m_buyClickCallback != null)
		{
			m_buyClickCallback?.Invoke();
		}
		else if (m_ctrlPriceChange.CurSelected == 1)
		{
			m_ShopStore.OpenBuyTipModel(m_goodsId, purchaseByDiamond: true);
		}
		else
		{
			m_ShopStore.OpenBuyTipModel(m_goodsId);
		}
	}
}
