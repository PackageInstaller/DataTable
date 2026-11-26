using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI.Scenario;

public class CellTravelContent : UIModule
{
	protected const string TOGGLE_DIALOG = "toggle_dialog";

	protected const string TXT_NARRATAGE = "txt_narratage";

	protected const string TXT_DIALOG = "txt_dialog";

	protected LToggleBinderWrapBool m_toggleDialog;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNarratage;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDialog;

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleDialog = new LToggleBinderWrapBool("toggle_dialog", bind);
		m_txtNarratage = new LTextMeshProUGUIBinderWrap<string>("txt_narratage", bind);
		m_txtDialog = new LTextMeshProUGUIBinderWrap<string>("txt_dialog", bind);
	}

	public override void Created()
	{
	}

	public void SetContent(string content, bool isDialog)
	{
		m_toggleDialog.Value = isDialog;
		if (isDialog)
		{
			m_txtDialog.Value = content;
		}
		else
		{
			m_txtNarratage.Value = content;
		}
	}
}
