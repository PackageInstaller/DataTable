namespace BlackJack.ProjectU.Common;

public class BattleEventBufDetach : BattleEvent
{
	public int ActorId => (int)m_params[0];

	public int BufId => (int)m_params[1];

	public BattleEventBufDetach(int p1, int p2)
	{
		m_type = BattleEventType.BattleEventType_BufDetach;
		m_params[0] = p1;
		m_params[1] = p2;
	}
}
