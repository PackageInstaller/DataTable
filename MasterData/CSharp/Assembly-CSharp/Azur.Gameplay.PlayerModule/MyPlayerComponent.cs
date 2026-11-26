namespace Azur.Gameplay.PlayerModule;

public class MyPlayerComponent : PlayerUnitComponent
{
	protected MyPlayerUnit m_PlayerUnit;

	protected MyPlayerData m_PlayerData => m_PlayerUnit.playerData as MyPlayerData;

	protected override void OnCreate()
	{
		m_PlayerUnit = m_Unit as MyPlayerUnit;
	}

	protected override void OnDispose()
	{
		OnWorldDispose();
		m_PlayerUnit = null;
	}
}
