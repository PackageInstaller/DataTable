namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorOnHit : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public DamageInfo DamageInfo => m_params[1] as DamageInfo;

	public int Turn => (int)m_params[2];

	public BattleEventOnActorOnHit(BattleActorChar p1, DamageInfo p2, int p3)
	{
		m_type = BattleEventType.BattleEventType_OnActorOnHit;
		m_params[0] = p1;
		m_params[1] = p2?._0024DYA();
		m_params[2] = p3;
	}
}
