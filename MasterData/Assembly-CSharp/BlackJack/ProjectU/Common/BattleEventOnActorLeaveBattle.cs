namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorLeaveBattle : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public BattleEventOnActorLeaveBattle(BattleActorChar _1)
	{
		m_type = BattleEventType.BattleEventType_OnActorOnLeaveBattle;
		m_params[0] = _1;
	}
}
