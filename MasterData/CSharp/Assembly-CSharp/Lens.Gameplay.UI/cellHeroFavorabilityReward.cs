using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class cellHeroFavorabilityReward : UIModule
{
	protected const string TXT_DESC = "txt_desc";

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
	}

	public override void Created()
	{
	}

	public void RefreshUI(string desc)
	{
		m_txtDesc.Value = desc ?? string.Empty;
	}
}
