namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorChangeCamp : BattleEvent
{
	public BattleActorBase Actor => (BattleActorBase)m_params[0];

	public BattleCamp NewCamp => (BattleCamp)m_params[1];

	public BattleCamp OldCamp => (BattleCamp)m_params[2];

	public BattleEventOnActorChangeCamp(BattleActorBase p1, BattleCamp p2, BattleCamp p3)
	{
		m_type = BattleEventType.BattleEventType_OnActorChangeCamp;
		m_params[0] = p1;
		m_params[1] = (int)p2;
		m_params[2] = (int)p3;
	}
}
