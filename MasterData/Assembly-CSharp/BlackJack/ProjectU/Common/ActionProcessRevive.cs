using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessRevive : ActionProcess
{
	public ActionProcessRevive(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_Revive;
	}
}
