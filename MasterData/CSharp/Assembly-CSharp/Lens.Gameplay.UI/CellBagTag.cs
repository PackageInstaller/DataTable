using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellBagTag : UIModule
{
	private const string TXT_TAG = "txt_tag";

	private LTextMeshProUGUIBinderWrap<string> m_txtTag;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTag = new LTextMeshProUGUIBinderWrap<string>("txt_tag", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(string txt)
	{
		m_txtTag.Value = txt;
	}
}
