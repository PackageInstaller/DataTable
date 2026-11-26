namespace Azur.Gameplay.PlayerModule;

public class OtherPlayerComponent : PlayerUnitComponent
{
	protected OtherPlayerUnit m_PlayerUnit;

	protected OtherPlayerData m_PlayerData => m_PlayerUnit.playerData as OtherPlayerData;

	protected override void OnCreate()
	{
		m_PlayerUnit = m_Unit as OtherPlayerUnit;
	}

	protected override void OnDispose()
	{
		m_PlayerUnit = null;
	}
}
