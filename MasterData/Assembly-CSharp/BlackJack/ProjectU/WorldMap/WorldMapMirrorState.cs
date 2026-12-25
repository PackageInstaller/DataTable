using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapMirrorState : WorldMapHappenStateBase
{
	private WorldMirrorUITask m_mirrorUITask;

	public WorldMapMirrorState()
	{
		m_state = E_WorldMap_STATE.E_WORLD_MIRROR;
	}

	public override void OnEnter()
	{
		WorldMapUITask instance = WorldMapUITask.Instance;
		if (instance == null)
		{
			Debug.LogError("in WorldMapMirrorState, error !");
			return;
		}
		MonoSingleton<WorldMapCameraManager>.Instance.LockCamera(p1: false);
		IPointNode p = m_playerContext.GamePlayer._0024lXD(m_wayPointInfo.m_id);
		m_playerContext.GamePlayer._0024lXD(m_preWayPointInfo.m_id);
		instance.Pause();
		m_mirrorUITask = WorldMirrorUITask.StartTask(instance.CurrentIntent, p, MirrorEnd);
		base.OnEnter();
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
	}

	public override void OnExit()
	{
		base.OnExit();
	}

	private void MirrorEnd()
	{
		m_stateMachine.StageEventEnd();
	}
}
