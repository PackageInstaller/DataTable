using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellPetEggInfoTxtItem : UIModule
{
	protected const string INFO_TXT = "infoTxt";

	protected LTextMeshProUGUIBinderWrap<string> m_infoTxt;

	public override void BindComponent()
	{
		base.BindComponent();
		m_infoTxt = new LTextMeshProUGUIBinderWrap<string>("infoTxt", bind);
	}

	public override void Created()
	{
		m_infoTxt.Value = "";
	}

	public void SetData(string txt)
	{
		m_infoTxt.Value = txt;
	}
}
