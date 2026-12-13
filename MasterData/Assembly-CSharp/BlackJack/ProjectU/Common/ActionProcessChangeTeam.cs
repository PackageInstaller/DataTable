using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessChangeTeam : ActionProcess
{
	public ActionProcessChangeTeam(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ChangeTeam;
	}
}
