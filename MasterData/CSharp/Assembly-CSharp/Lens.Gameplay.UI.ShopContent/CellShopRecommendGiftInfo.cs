using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class CellShopRecommendGiftInfo : UIModule
{
	protected const string TXT_COST = "txt_cost";

	protected const string TXT_CONTENT = "txt_content";

	protected const string BTN_CLICK = "btn_click";

	protected const string ACTIVE_SOLD_OUT = "active_soldOut";

	protected LTextMeshProUGUIBinderWrap<string> m_txtCost;

	protected LTextMeshProUGUIBinderWrap<string> m_txtContent;

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected GameObjectBinderWrapBool m_activeSoldOut;

	private int m_shopId;

	private int m_goodsId;

	private ShopStore m_ShopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtCost = new LTextMeshProUGUIBinderWrap<string>("txt_cost", bind);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_activeSoldOut = new GameObjectBinderWrapBool("active_soldOut", bind);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.GetMallSDKInfo, OnGetMallSDKInfo);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.GetMallSDKInfo, OnGetMallSDKInfo);
	}

	public void OnGetMallSDKInfo(EShopEvent id, VarList args)
	{
		int num = args.GetInt(0);
		if (m_goodsId == num)
		{
			m_txtCost.Value = m_ShopStore.GetGoodsDisplayPrice(m_goodsId);
		}
	}

	public override void Created()
	{
		m_btnClick.Add = OnButtonClick;
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.GetSingleGoodsInfo, OnBuyGoodsRefresh);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.ScGetGoodsList, OnScGetGoodsList);
	}

	public override void OnClose()
	{
		base.OnClose();
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.GetSingleGoodsInfo, OnBuyGoodsRefresh);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.ScGetGoodsList, OnScGetGoodsList);
	}

	private void OnBuyGoodsRefresh(EShopEvent id, VarList args)
	{
		if (args.GetInt(0) == m_goodsId)
		{
			RefreshGoodsSoldOut();
		}
	}

	private void OnScGetGoodsList(EShopEvent id, VarList args)
	{
		if (args != null && args.GetInt(0) == m_shopId)
		{
			RefreshGoodsSoldOut();
		}
	}

	private void OnButtonClick()
	{
		if (m_shopId > 0 && m_goodsId > 0 && m_ShopStore.IsShopRecommendSystemOpen())
		{
			m_ShopStore.OpenBuyTipModel(m_goodsId);
			m_ShopStore.ClickMallGiftStaticPoint(m_goodsId);
			ClearNewTagReddot();
		}
	}

	public void SetCellData(int goodsId, int shopId)
	{
		m_goodsId = goodsId;
		m_shopId = shopId;
		RefreshCell();
	}

	private void RefreshCell()
	{
		if (bind != null)
		{
			TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId);
			m_txtContent.Value = data.goodsName.value;
			m_txtCost.Value = m_ShopStore.GetGoodsDisplayPrice(m_goodsId);
			RefreshGoodsSoldOut();
		}
	}

	public void BuyGoodsSuccess(int shopId, int goodsId)
	{
		if (shopId == m_shopId && goodsId == m_goodsId)
		{
			RefreshGoodsSoldOut();
			CheckJumToLogingiftShop(shopId, goodsId);
			ClearReddotIfFreeExhausted();
		}
	}

	private void RefreshGoodsSoldOut()
	{
		if (bind != null)
		{
			bool value = m_ShopStore.GetGoodsStatus(m_shopId, m_goodsId) == 2;
			m_activeSoldOut.Value = value;
		}
	}

	private void CheckJumToLogingiftShop(int shopId, int goodsId)
	{
		TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(shopId);
		if (!(data == null) && data.serverMallType == 2)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_buySuccess"));
			m_ShopStore.JumpToMallStore(shopId);
		}
	}

	private void ClearNewTagReddot()
	{
		if (m_ShopStore.IsGoodsNeedShowReddot(m_goodsId) && m_ShopStore.IsMallGoodsReddotEligible(m_shopId, m_goodsId) && m_ShopStore.GetReddotStatus(m_goodsId) && !IsFreeWithRemaining())
		{
			m_ShopStore.TryCleanReddotByClick(m_goodsId);
		}
	}

	private bool IsFreeWithRemaining()
	{
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId, showErrorTips: false);
		if (data.redDots <= 0 || data.costPurchaseDiamondNum > 0 || data.purchaseSdkID > 0)
		{
			return false;
		}
		PlayerMallGoods singleGoodsInfoByParams = m_ShopStore.GetSingleGoodsInfoByParams(m_shopId, m_goodsId);
		return Mathf.Max(0, data.goodsNum - (int)(singleGoodsInfoByParams?.currPurchaseNum ?? 0)) > 0;
	}

	private void ClearReddotIfFreeExhausted()
	{
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId, showErrorTips: false);
		if (data.redDots > 0 && data.costPurchaseDiamondNum <= 0 && data.purchaseSdkID <= 0)
		{
			PlayerMallGoods singleGoodsInfoByParams = m_ShopStore.GetSingleGoodsInfoByParams(m_shopId, m_goodsId);
			if (Mathf.Max(0, data.goodsNum - (int)(singleGoodsInfoByParams?.currPurchaseNum ?? 0)) == 0)
			{
				m_ShopStore.TryCleanReddotByClick(m_goodsId);
			}
		}
	}
}
