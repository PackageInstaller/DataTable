namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorOnHit : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public DamageInfo DamageInfo => m_params[1] as DamageInfo;

	public int Turn => (int)m_params[2];

	public BattleEventOnActorOnHit(BattleActorChar _1, DamageInfo _1, int _1)
	{
		m_type = BattleEventType.BattleEventType_OnActorOnHit;
		m_params[0] = _1;
		m_params[1] = _1?._0024iyA();
		m_params[2] = _1;
	}
}
