using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.Utils;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapHappenStateBase : EasyState
{
	protected E_WorldMap_STATE m_state;

	protected WorldMapTaskBase m_mapTask;

	protected WorldMapStateMachine m_stateMachine;

	protected WayPointInfo m_wayPointInfo;

	protected WayPointInfo m_preWayPointInfo;

	protected TinyCorutineHelper m_corutineHelper = new TinyCorutineHelper();

	public E_WorldMap_STATE State => m_state;

	protected WorldMapStageController m_stageCtrl => m_mapTask.MapStageController;

	protected WorldMapPlayerController MapPlayerController => m_mapTask.PlayerController;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected int CurWayPointEventId
	{
		get
		{
			if (m_wayPointInfo == null)
			{
				return 0;
			}
			ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(m_wayPointInfo.m_id);
			int happeningEventIdOnWayPoint = WorldMapUtil.GetHappeningEventIdOnWayPoint(m_wayPointInfo.m_id);
			if (configDataWayPointInfo == null || happeningEventIdOnWayPoint <= 0)
			{
				return 0;
			}
			return happeningEventIdOnWayPoint;
		}
	}

	protected ConfigDataWayPointEventInfo CurWayPointEventConf
	{
		get
		{
			if (m_wayPointInfo == null)
			{
				return null;
			}
			ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(m_wayPointInfo.m_id);
			int happeningEventIdOnWayPoint = WorldMapUtil.GetHappeningEventIdOnWayPoint(m_wayPointInfo.m_id);
			if (configDataWayPointInfo == null || happeningEventIdOnWayPoint <= 0)
			{
				return null;
			}
			return ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(happeningEventIdOnWayPoint);
		}
	}

	public WorldMapHappenStateBase()
	{
		m_state = E_WorldMap_STATE.E_PLAYER_None;
	}

	public virtual void Initlize(WorldMapStateMachine _1, WorldMapTaskBase _1)
	{
		m_stateMachine = _1;
		m_mapTask = _1;
	}

	public void SetWayPointInfo(WayPointInfo _1, WayPointInfo _1)
	{
		m_wayPointInfo = _1;
		m_preWayPointInfo = _1;
	}

	public override void OnUpdate()
	{
		m_corutineHelper.Tick();
		base.OnUpdate();
	}
}
