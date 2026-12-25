using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessActionEnd : ActionProcess
{
	public ActionProcessActionEnd(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ActionEnd;
	}
}
