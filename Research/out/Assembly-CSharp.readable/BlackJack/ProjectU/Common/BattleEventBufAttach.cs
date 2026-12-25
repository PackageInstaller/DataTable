namespace BlackJack.ProjectU.Common;

public class BattleEventBufAttach : BattleEvent
{
	public int ActorId => (int)m_params[0];

	public int BufId => (int)m_params[1];

	public int NewLevel => (int)m_params[2];

	public int AddLevel => (int)m_params[3];

	public BattleEventBufAttach(int p1, int p2, int p3, int p4)
	{
		m_type = BattleEventType.BattleEventType_BufAttach;
		m_params[0] = p1;
		m_params[1] = p2;
		m_params[2] = p3;
		m_params[3] = p4;
	}
}
