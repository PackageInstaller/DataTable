using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Scenario;

namespace Lens.Gameplay.UI;

public class CellScenarioCurrencyCost : UIModule
{
	protected const string TXT_DESC = "txt_desc";

	protected const string TXT_ITEMS = "txt_items";

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtItems;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_txtItems = new LTextMeshProUGUIBinderWrap<string>("txt_items", bind);
	}

	public override void Created()
	{
	}

	public void SetData(CreditCardBillInfo billInfo)
	{
		TDGameEventsCulCredit data = TDBaseTable<TDGameEventsCulCreditTable, TDGameEventsCulCredit, int>.GetData(billInfo.type);
		if (data == null)
		{
			m_txtDesc.Value = string.Empty;
			m_txtItems.Value = string.Empty;
			MJLog.LogError("未获取到信用卡配置，type:{0}", billInfo.type);
		}
		ref LTextMeshProUGUIBinderWrap<string> txtItems = ref m_txtItems;
		int money = billInfo.money;
		txtItems.Value = money.ToString();
		if (!string.IsNullOrEmpty(data.desc?.value))
		{
			m_txtDesc.Value = data.desc.value;
		}
	}

	public void SetValue(int value)
	{
		m_txtItems.Value = string.Empty;
		m_txtDesc.Value = value.ToString();
	}
}
