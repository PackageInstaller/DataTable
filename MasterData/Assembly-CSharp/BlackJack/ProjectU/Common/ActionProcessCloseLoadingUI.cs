using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCloseLoadingUI : ActionProcess
{
	public ActionProcessCloseLoadingUI(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_CloseLoadingUI;
	}
}
