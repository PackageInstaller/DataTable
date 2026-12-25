using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessRevive : ActionProcess
{
	public ActionProcessRevive(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_Revive;
	}
}
