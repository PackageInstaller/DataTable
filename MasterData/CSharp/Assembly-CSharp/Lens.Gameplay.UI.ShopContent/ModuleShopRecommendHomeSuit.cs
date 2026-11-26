using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommendHomeSuit : MoudleShopRecommendBase
{
	protected const string IMG_BG = "img_bg";

	protected const string TXT_NAME = "txt_name";

	protected const string ACTIVE_SOLD_OUT = "active_sold_out";

	protected const string ACTIVE_BTN_GOTO = "active_btn_goto";

	protected const string BTN_GOTO = "btn_goto";

	protected const string TXT_TIME = "txt_time";

	protected const string CELL_SHOP_TAG = "cell_shop_tag";

	protected const string CELL_COST_INFO = "cell_cost_info";

	protected const string ACTIVE_LIMIT_TIME = "active_limit_time";

	protected LImageBinderWrap<string> m_imgBg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_activeSoldOut;

	protected GameObjectBinderWrapBool m_activeBtnGoto;

	protected LButtonBinderWrap<UnityAction> m_btnGoto;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected UIBindingBinderWrap<ShopTagItem> m_cellShopTag;

	protected UIBindingBinderWrap<CellShopRecommendGoodsCostInfo> m_cellCostInfo;

	protected GameObjectBinderWrapBool m_activeLimitTime;

	private int m_shopId;

	private int m_goodsId;

	private bool m_isSoldOut;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_activeSoldOut = new GameObjectBinderWrapBool("active_sold_out", bind);
		m_activeBtnGoto = new GameObjectBinderWrapBool("active_btn_goto", bind);
		m_btnGoto = new LButtonBinderWrap<UnityAction>("btn_goto", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_cellShopTag = new UIBindingBinderWrap<ShopTagItem>("cell_shop_tag", bind, this);
		m_cellCostInfo = new UIBindingBinderWrap<CellShopRecommendGoodsCostInfo>("cell_cost_info", bind, this);
		m_activeLimitTime = new GameObjectBinderWrapBool("active_limit_time", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellShopTag.Dispose();
		m_cellCostInfo.Dispose();
	}

	public override void Created()
	{
		m_btnGoto.Add = OnBtnClickGoto;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnGoto.Remove = OnBtnClickGoto;
	}

	public override void RefreshModule()
	{
		List<List<int>> goodsParam = m_tdShopRecommend.goodsParam;
		if (goodsParam != null && goodsParam.Count > 0)
		{
			List<int> list = goodsParam.get_Item(0);
			if (list.Count > 2)
			{
				m_goodsId = list.get_Item(1);
				m_shopId = list.get_Item(2);
			}
		}
		string value = ((m_tdShopRecommend.pic != null && m_tdShopRecommend.pic.Length != 0) ? m_tdShopRecommend.pic[0] : string.Empty);
		m_imgBg.Value = value;
		m_txtName.Value = m_tdShopRecommend.name.ToString();
		m_cellCostInfo.Value.SetCellData(m_goodsId);
		RefreshSpecialTips(m_cellShopTag, m_tdShopRecommend.specialTips);
		RefreshSoldOutStatus();
	}

	private void RefreshSoldOutStatus()
	{
		bool flag = (m_isSoldOut = m_shopStore.GetGoodsStatus(m_shopId, m_goodsId) == 2);
		if (bind != null)
		{
			m_activeSoldOut.Value = flag;
			m_activeBtnGoto.Value = !flag;
			if (flag)
			{
				m_activeLimitTime.Value = false;
			}
		}
	}

	protected override void OnEventBuyGoodsSuccess(int shopId, int goodsId)
	{
		if (shopId == m_shopId && goodsId == m_goodsId)
		{
			m_timer?.AddTimerOnce("RefreshSoldOutStatusTimer", (float deltaTime) =>
			{
				RefreshSoldOutStatus();
			}, 0.1f);
		}
	}

	private void OnBtnClickGoto()
	{
		JumpToHomeSuitShop();
	}

	private void JumpToHomeSuitShop()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(4411) && m_goodsId > 0)
		{
			StoreManager.GetStore<ShopStore>().ReqGetPurchaseShopGoodsList(m_shopId, () =>
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.Set("shopID", m_shopId);
				luaOptions.Set("goodsId", m_goodsId);
				UIManager.Open<PageHomeFurnitureShop>(luaOptions);
			});
			TriggerJumpClickStaticPoint();
		}
	}

	public override void SetTimeTxt(string txt)
	{
		if (bind != null)
		{
			m_txtTime.Value = txt;
		}
	}

	protected override void OnHideDateTime()
	{
		base.OnHideDateTime();
		m_activeLimitTime.Value = false;
	}

	protected override void OnShowDateTime()
	{
		base.OnShowDateTime();
		m_activeLimitTime.Value = !m_isSoldOut;
	}
}
