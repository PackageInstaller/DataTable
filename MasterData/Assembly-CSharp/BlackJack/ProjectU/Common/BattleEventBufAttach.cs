namespace BlackJack.ProjectU.Common;

public class BattleEventBufAttach : BattleEvent
{
	public int ActorId => (int)m_params[0];

	public int BufId => (int)m_params[1];

	public int NewLevel => (int)m_params[2];

	public int AddLevel => (int)m_params[3];

	public BattleEventBufAttach(int _1, int _1, int _1, int _1)
	{
		m_type = BattleEventType.BattleEventType_BufAttach;
		m_params[0] = _1;
		m_params[1] = _1;
		m_params[2] = _1;
		m_params[3] = _1;
	}
}
