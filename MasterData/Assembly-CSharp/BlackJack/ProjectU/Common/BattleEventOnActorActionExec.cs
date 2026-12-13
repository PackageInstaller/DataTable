namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorActionExec : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public BattleEventOnActorActionExec(BattleActorChar _1)
	{
		m_type = BattleEventType.BattleEventType_OnActorActionExec;
		m_params[0] = _1;
	}
}
