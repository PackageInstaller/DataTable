namespace BlackJack.ProjectU.WorldMap;

public class WorldMapPlayerStandState : WorldMapHappenStateBase
{
	public WorldMapPlayerStandState()
	{
		m_state = E_WorldMap_STATE.E_PLAYER_STAND;
	}

	public override void OnEnter()
	{
		MonoSingleton<WorldMapCameraManager>.Instance.LockCamera(_1: false);
		m_stageCtrl.SetPlayerStandState();
		base.OnEnter();
	}

	public override void OnExit()
	{
		base.OnExit();
	}
}
