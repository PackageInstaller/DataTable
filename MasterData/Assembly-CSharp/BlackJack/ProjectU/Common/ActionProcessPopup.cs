using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessPopup : ActionProcess
{
	public int m_popupType;

	public int m_popupId;

	public ActionProcessPopup(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_Popup;
	}
}
