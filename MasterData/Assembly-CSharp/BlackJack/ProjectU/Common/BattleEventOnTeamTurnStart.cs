namespace BlackJack.ProjectU.Common;

public class BattleEventOnTeamTurnStart : BattleEvent
{
	public int Turn => (int)m_params[0];

	public BattleTeamType Camp => (BattleTeamType)m_params[1];

	public BattleEventOnTeamTurnStart(int p1, BattleTeamType p2)
	{
		m_type = BattleEventType.BattleEventType_OnTeamTurnStart;
		m_params[0] = p1;
		m_params[1] = p2;
	}
}
