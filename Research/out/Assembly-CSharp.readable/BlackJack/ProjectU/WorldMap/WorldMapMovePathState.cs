using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapMovePathState : WorldMapHappenStateBase
{
	private List<int> m_showStayPoint = new List<int>();

	private int m_wayointCount;

	public WorldMapMovePathState()
	{
		m_state = E_WorldMap_STATE.E_PLAYER_MOVE_PATH;
	}

	public void SetShowStayPoint(List<int> p1, int p2)
	{
		m_showStayPoint = p1;
		m_wayointCount = p2;
	}

	public override void OnEnter()
	{
		bool p = CanTele();
		StartPlayerMove(m_wayPointInfo, m_preWayPointInfo, p);
		base.OnEnter();
	}

	private void StartPlayerMove(WayPointInfo p1, WayPointInfo p2, bool p3)
	{
		if (p1.m_id != m_playerContext.GamePlayer._0024dXD())
		{
			m_mapTask.StartWayPointMoveNetTask(p1.m_id, (WorldMapPlayerChangeCurrentWayPointReq worldMapPlayerChangeCurrentWayPointReq) =>
			{
				OnPlayerMove(p1, p2, p3);
			}, (WorldMapPlayerChangeCurrentWayPointReq worldMapPlayerChangeCurrentWayPointReq) =>
			{
				m_stateMachine.UpdateToDefault();
			});
		}
		else
		{
			PlayerArriveRoadPointCb(p1, p2);
		}
	}

	private void OnPlayerMove(WayPointInfo p1, WayPointInfo p2, bool p3)
	{
		m_stageCtrl.OnPlayerState_Move(m_wayPointInfo.m_id);
		m_mapTask.EnableUIInput(p1: false);
		MonoSingleton<WorldMapCameraManager>.Instance.LockCamera(p1: true);
		MonoSingleton<WorldMapCameraManager>.Instance.SetFollowActor(m_mapTask.PlayerController.transform);
		if (p3)
		{
			MapPlayerController.TelePath(p1.m_id, () =>
			{
				PlayerArriveRoadPointCb(p1, p2);
			});
		}
		else
		{
			MapPlayerController.MovePath(m_showStayPoint, () =>
			{
				PlayerArriveRoadPointCb(p1, p2);
			});
		}
	}

	private void PlayerArriveRoadPointCb(WayPointInfo p1, WayPointInfo p2)
	{
		MonoSingleton<WorldMapCameraManager>.Instance.SetFollowActor(null);
		m_stateMachine.PlayerArrivedDescPath(p1, p2);
	}

	private bool CanTele()
	{
		if (m_wayointCount > 4 && m_mapTask.CurMapInfo.Type != WorldMapType.WorldMapType_Maze)
		{
			return true;
		}
		if (IsStayPointTele())
		{
			return true;
		}
		return false;
	}

	private bool IsStayPointTele()
	{
		foreach (int item in m_showStayPoint)
		{
			if (ConfigDataLoader.Instance.GetConfigDataWayPointInfo(item).IsTele)
			{
				return true;
			}
		}
		return false;
	}

	public override void OnExit()
	{
		m_mapTask.EnableUIInput(p1: true);
		base.OnExit();
	}
}
