using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapMovePathState : WorldMapHappenStateBase
{
	private List<int> m_showStayPoint = new List<int>();

	private int m_wayointCount;

	public WorldMapMovePathState()
	{
		m_state = E_WorldMap_STATE.E_PLAYER_MOVE_PATH;
	}

	public void SetShowStayPoint(List<int> _1, int _1)
	{
		m_showStayPoint = _1;
		m_wayointCount = _1;
	}

	public override void OnEnter()
	{
		bool flag = CanTele();
		StartPlayerMove(m_wayPointInfo, m_preWayPointInfo, flag);
		base.OnEnter();
	}

	private void StartPlayerMove(WayPointInfo _1, WayPointInfo _1, bool _1)
	{
		if (_1.m_id != m_playerContext.GamePlayer._0024bWD())
		{
			m_mapTask.StartWayPointMoveNetTask(_1.m_id, delegate
			{
				OnPlayerMove(_1, _1, _1);
			}, delegate
			{
				m_stateMachine.UpdateToDefault();
			});
		}
		else
		{
			PlayerArriveRoadPointCb(_1, _1);
		}
	}

	private void OnPlayerMove(WayPointInfo _1, WayPointInfo _1, bool _1)
	{
		m_stageCtrl.OnPlayerState_Move(m_wayPointInfo.m_id);
		m_mapTask.EnableUIInput(_1: false);
		MonoSingleton<WorldMapCameraManager>.Instance.LockCamera(_1: true);
		MonoSingleton<WorldMapCameraManager>.Instance.SetFollowActor(m_mapTask.PlayerController.transform);
		if (_1)
		{
			MapPlayerController.TelePath(_1.m_id, () =>
			{
				PlayerArriveRoadPointCb(_1, _1);
			});
		}
		else
		{
			MapPlayerController.MovePath(m_showStayPoint, () =>
			{
				PlayerArriveRoadPointCb(_1, _1);
			});
		}
	}

	private void PlayerArriveRoadPointCb(WayPointInfo _1, WayPointInfo _1)
	{
		MonoSingleton<WorldMapCameraManager>.Instance.SetFollowActor(null);
		m_stateMachine.PlayerArrivedDescPath(_1, _1);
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
		m_mapTask.EnableUIInput(_1: true);
		base.OnExit();
	}
}
