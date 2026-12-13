namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorEnterBattle : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public BattleEventOnActorEnterBattle(BattleActorChar _1)
	{
		m_type = BattleEventType.BattleEventType_OnActorOnEnterBattle;
		m_params[0] = _1;
	}
}
