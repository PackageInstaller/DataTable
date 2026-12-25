namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorOnHeal : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public HealInfo HealInfo => m_params[1] as HealInfo;

	public BattleEventOnActorOnHeal(BattleActorChar p1, HealInfo p2)
	{
		m_type = BattleEventType.BattleEventType_OnActorOnHeal;
		m_params[0] = p1;
		m_params[1] = p2._0024EYA();
	}
}
