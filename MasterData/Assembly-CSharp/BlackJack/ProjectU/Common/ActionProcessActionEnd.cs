using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessActionEnd : ActionProcess
{
	public ActionProcessActionEnd(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ActionEnd;
	}
}
