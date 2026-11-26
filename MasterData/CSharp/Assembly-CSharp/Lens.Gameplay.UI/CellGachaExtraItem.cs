using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellGachaExtraItem : UIModule
{
	protected const string IMG_CURRENCY = "img_currency";

	protected const string TXT_NUM = "txt_num";

	protected LImageBinderWrap<string> m_imgCurrency;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgCurrency = new LImageBinderWrap<string>("img_currency", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
	}

	public override void Created()
	{
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public override void OnClose()
	{
	}

	public void SetData(string icon, string num)
	{
		m_imgCurrency.Value = icon;
		m_txtNum.Value = num;
	}
}
