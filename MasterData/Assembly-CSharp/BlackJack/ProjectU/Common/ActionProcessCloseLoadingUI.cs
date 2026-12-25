using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCloseLoadingUI : ActionProcess
{
	public ActionProcessCloseLoadingUI(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_CloseLoadingUI;
	}
}
