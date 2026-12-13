namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorMove : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public BattleEventOnActorMove(BattleActorChar _1)
	{
		m_type = BattleEventType.BattleEventType_OnActorMove;
		m_params[0] = _1;
	}
}
