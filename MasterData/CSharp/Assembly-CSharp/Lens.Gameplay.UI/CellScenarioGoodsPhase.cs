using Azur.Gameplay.Table;
using Lens.Gameplay.Scenario;

namespace Lens.Gameplay.UI;

public class CellScenarioGoodsPhase : CellScenarioGoodsCommon
{
	protected new const string TXT_COST_DEBT = "txt_costDebt";

	protected new const string ICON_COST_DEBT = "icon_costDebt";

	protected new const string TXT_COST_DEB_COUNT = "txt_costDebCount";

	protected new LTextMeshProUGUIBinderWrap<string> m_txtCostDebt;

	protected new LImageBinderWrap<string> m_iconCostDebt;

	protected new LTextMeshProUGUIBinderWrap<string> m_txtCostDebCount;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtCostDebt = new LTextMeshProUGUIBinderWrap<string>("txt_costDebt", bind);
		m_iconCostDebt = new LImageBinderWrap<string>("icon_costDebt", bind);
		m_txtCostDebCount = new LTextMeshProUGUIBinderWrap<string>("txt_costDebCount", bind);
	}

	public override void SetData(GrowUpGoodInfo goodInfo, string currencyIcon)
	{
		base.SetData(goodInfo, currencyIcon);
		if (goodInfo == null)
		{
			return;
		}
		TDGameEventsCulShop data = TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetData(goodInfo.id);
		if (!(data == null))
		{
			m_txtCostDebt.Value = data.debt.ToString();
			m_txtCostDebCount.Value = string.Format(TDWordsTable.GetValue("Cul_Scenario_pageScenarioShop_DebCount"), 1);
			if (!string.IsNullOrEmpty(currencyIcon))
			{
				m_iconCostDebt.Value = currencyIcon;
			}
		}
	}
}
