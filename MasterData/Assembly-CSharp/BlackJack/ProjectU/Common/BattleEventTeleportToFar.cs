namespace BlackJack.ProjectU.Common;

public class BattleEventTeleportToFar : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public TeleportToFarPassThroughInfo TeleportToFarInfo => m_params[1] as TeleportToFarPassThroughInfo;

	public BattleEventTeleportToFar(BattleActorChar _1, TeleportToFarPassThroughInfo _1)
	{
		m_type = BattleEventType.BattleEventType_TeleportToFar;
		m_params[0] = _1;
		m_params[1] = _1;
	}
}
