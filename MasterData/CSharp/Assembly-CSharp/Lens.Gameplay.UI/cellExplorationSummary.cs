using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class cellExplorationSummary : UIModule
{
	protected const string M_ICON = "m_icon";

	protected const string M_NAME = "m_name";

	protected const string M_PROCESS_TEXT = "m_processText";

	protected const string M_LINE = "m_line";

	protected LImageBinderWrap<string> m_mIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_mName;

	protected LTextMeshProUGUIBinderWrap<string> m_mProcessText;

	protected GameObjectBinderWrapBool m_mLine;

	private MapExplorationSummaryCellData m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_mIcon = new LImageBinderWrap<string>("m_icon", bind);
		m_mName = new LTextMeshProUGUIBinderWrap<string>("m_name", bind);
		m_mProcessText = new LTextMeshProUGUIBinderWrap<string>("m_processText", bind);
		m_mLine = new GameObjectBinderWrapBool("m_line", bind);
	}

	public override void Created()
	{
	}

	public void SetDataContent(MapExplorationSummaryCellData data, int index = -1)
	{
		m_data = data;
		if (m_data == null)
		{
			m_mIcon.Value = string.Empty;
			m_mName.Value = string.Empty;
			m_mProcessText.Value = string.Empty;
		}
		else
		{
			m_mIcon.Value = m_data.IconPath ?? string.Empty;
			m_mName.Value = m_data.Name ?? string.Empty;
			m_mProcessText.Value = m_data.ProgressText ?? string.Empty;
		}
	}

	public void HasShowLine(bool isShow)
	{
		m_mLine.Value = isShow;
	}
}
