using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessTeamActive : ActionProcess
{
	public BattleTeamBase m_team;

	public ActionProcessTeamActive(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_TeamActive;
	}
}
