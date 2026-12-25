namespace BlackJack.ProjectU.Common;

public class BattleEventDefaultActorActive : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public BattleEventDefaultActorActive(BattleActorChar p1)
	{
		m_type = BattleEventType.BattleEventType_DefaultActorActive;
		m_params[0] = p1;
	}
}
