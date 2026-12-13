using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessTeamActive : ActionProcess
{
	public BattleTeamBase m_team;

	public ActionProcessTeamActive(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_TeamActive;
	}
}
