namespace BlackJack.ProjectU.Common;

public class BattleEventOnBossLoseHpPoint : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public BattleEventOnBossLoseHpPoint(BattleActorChar p1)
	{
		m_type = BattleEventType.BattleEventType_OnBossLoseHpPoint;
		m_params[0] = p1;
	}
}
