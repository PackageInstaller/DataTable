namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorOnHeal : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public HealInfo HealInfo => m_params[1] as HealInfo;

	public BattleEventOnActorOnHeal(BattleActorChar _1, HealInfo _1)
	{
		m_type = BattleEventType.BattleEventType_OnActorOnHeal;
		m_params[0] = _1;
		m_params[1] = _1._0024KyA();
	}
}
