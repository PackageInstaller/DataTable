namespace BlackJack.ProjectU.Common;

public class BattleEventChangeMoralePoint : BattleEvent
{
	public int DeltaValue => (int)m_params[0];

	public int NewValue => (int)m_params[1];

	public BattleEventChangeMoralePoint(int p1, int p2)
	{
		m_type = BattleEventType.BattleEventType_ChangeMoralePoint;
		m_params[0] = p1;
		m_params[1] = p2;
	}
}
