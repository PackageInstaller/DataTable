using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessShowTipWindow : ActionProcess
{
	public int m_battleStringId;

	public ActionProcessShowTipWindow(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ShowTipWindow;
	}
}
