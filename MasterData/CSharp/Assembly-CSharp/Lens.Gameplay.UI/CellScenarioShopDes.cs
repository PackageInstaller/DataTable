using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellScenarioShopDes : UIModule
{
	protected const string TXT_DES = "txt_Des";

	protected LTextMeshProUGUIBinderWrap<string> m_txtDes;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDes = new LTextMeshProUGUIBinderWrap<string>("txt_Des", bind);
	}

	public override void Created()
	{
	}

	public void SetData(string desc)
	{
		m_txtDes.Value = desc;
	}
}
