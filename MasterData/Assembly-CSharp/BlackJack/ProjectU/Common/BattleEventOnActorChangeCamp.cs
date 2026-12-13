namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorChangeCamp : BattleEvent
{
	public BattleActorBase Actor => (BattleActorBase)m_params[0];

	public BattleCamp NewCamp => (BattleCamp)m_params[1];

	public BattleCamp OldCamp => (BattleCamp)m_params[2];

	public BattleEventOnActorChangeCamp(BattleActorBase _1, BattleCamp _1, BattleCamp _1)
	{
		m_type = BattleEventType.BattleEventType_OnActorChangeCamp;
		m_params[0] = _1;
		m_params[1] = (int)_1;
		m_params[2] = (int)_1;
	}
}
