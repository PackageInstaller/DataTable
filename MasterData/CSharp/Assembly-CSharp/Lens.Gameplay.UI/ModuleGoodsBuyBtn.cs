using System;
using System.Collections.Generic;
using System.Globalization;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleGoodsBuyBtn : UIModule
{
	private const string ACTIVE_COST_ICON = "active_cost_icon";

	private const string IMG_COST_ICON = "img_cost_icon";

	private const string TXT_COST = "txt_cost";

	private const string ACTIVE_DEL_COST = "active_delCost";

	private const string TXT_DEL_COST = "txt_delCost";

	private const string BTN_BUY = "btn_buy";

	private const string ACTIVE_SPECIAL_TIPS = "active_specialTips";

	private const string MODULE_SHOP_TAG = "module_shop_tag";

	private GameObjectBinderWrapBool m_activeCostIcon;

	private LImageBinderWrap<string> m_imgCostIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtCost;

	private GameObjectBinderWrapBool m_activeDelCost;

	private LTextMeshProUGUIBinderWrap<string> m_txtDelCost;

	private LButtonBinderWrap<UnityAction> m_btnBuy;

	private GameObjectBinderWrapBool m_activeSpecialTips;

	private UIBindingBinderWrap<ShopTagItem> m_moduleShopTag;

	public Action<FurnitureShopCostData> OnClickCallback;

	private FurnitureShopCostData m_data;

	private int m_goodsId;

	private bool m_isMallPayGoods;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeCostIcon = new GameObjectBinderWrapBool("active_cost_icon", bind);
		m_imgCostIcon = new LImageBinderWrap<string>("img_cost_icon", bind);
		m_txtCost = new LTextMeshProUGUIBinderWrap<string>("txt_cost", bind);
		m_activeDelCost = new GameObjectBinderWrapBool("active_delCost", bind);
		m_txtDelCost = new LTextMeshProUGUIBinderWrap<string>("txt_delCost", bind);
		m_btnBuy = new LButtonBinderWrap<UnityAction>("btn_buy", bind);
		m_activeSpecialTips = new GameObjectBinderWrapBool("active_specialTips", bind);
		m_moduleShopTag = new UIBindingBinderWrap<ShopTagItem>("module_shop_tag", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleShopTag.Dispose();
	}

	public override void Created()
	{
		m_btnBuy.Add = OnBtnClickBuy;
	}

	private void OnBtnClickBuy()
	{
		if (OnClickCallback != null && m_data != null)
		{
			OnClickCallback(m_data);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		OnClickCallback = null;
	}

	public void SetModuleData(int goodsId, FurnitureShopCostData data)
	{
		m_data = data;
		m_goodsId = goodsId;
		m_isMallPayGoods = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(goodsId, showErrorTips: false) != null;
		RefreshBtnBuyInfoUI();
	}

	private void RefreshBtnBuyInfoUI()
	{
		if (m_data != null && bind != null)
		{
			RefreshBtnBuyInfoUI(m_data.costNum, m_data.type == DataConst.PurchaseType.money, m_data.costId);
		}
	}

	private int GetSpecialPrice()
	{
		TDMallGoods data = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(m_goodsId, showErrorTips: false);
		if (data != null)
		{
			return data.specialPrice;
		}
		TDMallPayGoods data2 = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId, showErrorTips: false);
		if (data2 != null)
		{
			return data2.specialPrice;
		}
		TDGoods data3 = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(m_goodsId, showErrorTips: false);
		if (data3.rowOffset != 0)
		{
			return data3.specialPrice;
		}
		return 0;
	}

	private void RefreshBtnBuyInfoUI(int cost, bool isMoney = false, int costId = 0)
	{
		bool flag = false;
		m_activeCostIcon.Value = false;
		if (costId > 0)
		{
			long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(costId);
			string value = string.Empty;
			string[] icon = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(costId).icon;
			if (icon != null && icon.Length != 0)
			{
				value = icon[0];
				m_activeCostIcon.Value = true;
			}
			m_imgCostIcon.Value = value;
			flag = currencyNum >= cost;
		}
		if (cost > 0)
		{
			string arg = (flag ? "#32CF38" : "#ff878f");
			string arg2 = (isMoney ? $"¥ {cost}" : cost.ToString());
			m_txtCost.Value = $"<color={arg}>{arg2}</color>";
		}
		else
		{
			m_txtCost.Value = TDWordsTable.GetValue("npc_shop_free");
			m_activeCostIcon.Value = false;
		}
		int specialPrice = GetSpecialPrice();
		if (specialPrice > 0)
		{
			string text = ((double)cost * 10000.0 / (double)(10000 - specialPrice)).ToString(CultureInfo.InvariantCulture);
			m_txtDelCost.Value = (isMoney ? ("¥ " + text) : text);
			m_activeDelCost.Value = true;
		}
		else
		{
			m_activeDelCost.Value = false;
		}
		List<string> specialTips;
		if (m_isMallPayGoods)
		{
			specialTips = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId).specialTips;
		}
		else
		{
			TDMallGoods data = TDBaseTable<TDMallGoodsTable, TDMallGoods, int>.GetData(m_goodsId, showErrorTips: false);
			specialTips = ((!(data != null)) ? TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(m_goodsId, showErrorTips: false).specialTips : data.specialTips);
		}
		RefreshSpecialTips(specialTips);
	}

	private void RefreshSpecialTips(List<string> specialTips)
	{
		if (specialTips != null && specialTips.Count > 0)
		{
			m_activeSpecialTips.Value = true;
			m_moduleShopTag.Value.SetTagType(specialTips.get_Item(0), (specialTips.Count > 1) ? specialTips.get_Item(1) : null);
		}
		else
		{
			m_activeSpecialTips.Value = false;
		}
	}
}
