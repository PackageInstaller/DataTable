namespace BlackJack.ProjectU.Common;

public class BattleEventChangeMoralePoint : BattleEvent
{
	public int DeltaValue => (int)m_params[0];

	public int NewValue => (int)m_params[1];

	public BattleEventChangeMoralePoint(int _1, int _1)
	{
		m_type = BattleEventType.BattleEventType_ChangeMoralePoint;
		m_params[0] = _1;
		m_params[1] = _1;
	}
}
