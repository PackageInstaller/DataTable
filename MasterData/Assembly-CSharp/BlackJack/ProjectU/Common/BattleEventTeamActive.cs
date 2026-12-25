namespace BlackJack.ProjectU.Common;

public class BattleEventTeamActive : BattleEvent
{
	public BattleTeamBase Team => m_params[0] as BattleTeamBase;

	public BattleEventTeamActive(BattleTeamBase p1)
	{
		m_type = BattleEventType.BattleEventType_TeamActive;
		m_params[0] = p1;
	}
}
