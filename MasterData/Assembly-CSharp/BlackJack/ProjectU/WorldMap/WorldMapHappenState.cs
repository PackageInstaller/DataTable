namespace BlackJack.ProjectU.WorldMap;

public class WorldMapHappenState : WorldMapHappenStateBase
{
	public WorldMapHappenState()
	{
		m_state = E_WorldMap_STATE.E_WORLD_HAPPENED;
	}

	public override void OnEnter()
	{
		m_stageCtrl.SetPlayerStandState();
		m_mapTask.OnPlayerArriveEventCb(m_wayPointInfo, m_preWayPointInfo);
		base.OnEnter();
	}
}
