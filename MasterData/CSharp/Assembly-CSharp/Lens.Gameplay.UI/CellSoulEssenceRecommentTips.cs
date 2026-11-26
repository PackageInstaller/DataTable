using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellSoulEssenceRecommentTips : UIModule
{
	protected const string TXT_RECOMEND = "txt_recomend";

	protected LTextMeshProUGUIBinderWrap<string> m_txtRecomend;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtRecomend = new LTextMeshProUGUIBinderWrap<string>("txt_recomend", bind);
	}

	public override void Created()
	{
	}

	public void SetText(string text)
	{
		m_txtRecomend.Value = text;
	}
}
