using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellRouletteSwitcherOption : UIModule
{
	protected const string TXT_UNSELECT = "txt_unselect";

	protected const string TXT_SELECT = "txt_select";

	protected const string ALPHA_SELF = "alpha_self";

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnselect;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelect;

	protected CanvasGroupBinderWrapFloat m_alphaSelf;

	private const float LOCKED_ALPHA = 0.3f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtUnselect = new LTextMeshProUGUIBinderWrap<string>("txt_unselect", bind);
		m_txtSelect = new LTextMeshProUGUIBinderWrap<string>("txt_select", bind);
		m_alphaSelf = new CanvasGroupBinderWrapFloat("alpha_self", bind);
	}

	public override void Created()
	{
	}

	public void SetOptionName(string optName)
	{
		m_txtUnselect.Value = optName;
		m_txtSelect.Value = optName;
	}

	public void SetIsUnlocked(bool isUnlocked)
	{
		m_alphaSelf.Value = (isUnlocked ? 1f : 0.3f);
	}
}
