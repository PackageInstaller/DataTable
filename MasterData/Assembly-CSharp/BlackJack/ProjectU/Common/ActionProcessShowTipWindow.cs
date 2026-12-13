using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessShowTipWindow : ActionProcess
{
	public int m_battleStringId;

	public ActionProcessShowTipWindow(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ShowTipWindow;
	}
}
