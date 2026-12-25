using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessChangeTeam : ActionProcess
{
	public ActionProcessChangeTeam(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ChangeTeam;
	}
}
