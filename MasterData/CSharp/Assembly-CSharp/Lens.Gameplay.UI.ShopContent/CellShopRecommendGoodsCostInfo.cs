using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;

namespace Lens.Gameplay.UI.ShopContent;

public class CellShopRecommendGoodsCostInfo : UIModule
{
	private const string TXT_PRICE = "txt_price";

	private const string TXT_COST = "txt_cost";

	private const string ACTIVE_OR = "active_or";

	private const string IMT_COST_ICON = "imt_cost_icon";

	private const string ACTVIE_COST_ICON = "actvie_cost_icon";

	private const string ACTIVE_COST_TXT = "active_cost_txt";

	private LTextMeshProUGUIBinderWrap<string> m_txtPrice;

	private LTextMeshProUGUIBinderWrap<string> m_txtCost;

	private GameObjectBinderWrapBool m_activeOr;

	private LImageBinderWrap<string> m_imtCostIcon;

	private GameObjectBinderWrapBool m_actvieCostIcon;

	private GameObjectBinderWrapBool m_activeCostTxt;

	private int m_goodsId;

	private ShopStore m_ShopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtPrice = new LTextMeshProUGUIBinderWrap<string>("txt_price", bind);
		m_txtCost = new LTextMeshProUGUIBinderWrap<string>("txt_cost", bind);
		m_activeOr = new GameObjectBinderWrapBool("active_or", bind);
		m_imtCostIcon = new LImageBinderWrap<string>("imt_cost_icon", bind);
		m_actvieCostIcon = new GameObjectBinderWrapBool("actvie_cost_icon", bind);
		m_activeCostTxt = new GameObjectBinderWrapBool("active_cost_txt", bind);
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
			m_txtPrice.Value = m_ShopStore.GetGoodsDisplayPrice(m_goodsId);
		}
	}

	public override void Created()
	{
		RefreshCell();
	}

	public void SetCellData(int goodsId)
	{
		m_goodsId = goodsId;
		RefreshCell();
	}

	private void RefreshCell()
	{
		if (bind != null)
		{
			TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId);
			bool flag = data.costPurchaseDiamondNum > 0;
			m_activeCostTxt.Value = flag;
			m_actvieCostIcon.Value = flag;
			m_activeOr.Value = flag;
			if (flag)
			{
				m_txtCost.Value = GetDiamondPriceText(data.costPurchaseDiamondNum);
				m_imtCostIcon.Value = GetDiamondIconPath();
			}
			m_txtPrice.Value = m_ShopStore.GetGoodsDisplayPrice(m_goodsId);
		}
	}

	private string GetDiamondIconPath()
	{
		return (AzurWorld.ItemMgr?.getCurrencyItem(901))?.icon ?? string.Empty;
	}

	private string GetDiamondPriceText(int purchaseDiamondNum, int discount = 0)
	{
		double num = (double)(100 + discount) / 100.0;
		return $"{(double)purchaseDiamondNum * num}";
	}
}
